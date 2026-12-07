# Teknik Mimari

## Klasörler (`Assets/_BelowTheCity`)
```
Scenes/            BTC_MainMenu, BTC_Istanbul (üretilir), BTC_DistrictZero (PART 3)
Scripts/
  Core/            GameManager, GameStateMachine, WorldStateManager, SceneTransitionManager, GameBootstrap, GameSettings
  Events/          EventChannelSO<T> + Void/Float/Int/Bool/String kanalları
  Interfaces/      IInteractable, IDamageable, IDrivable
  Input/           PlayerInputReader (tek Input System erişim noktası)
  Camera/          CameraLookController, CameraModeSwitcher
  Player/          PlayerController*, PlayerMotorSettings, PlayerAnimatorBridge, PlayerSpawner
  Vehicles/        VehicleController*, Vehicle, VehicleEnterExit*, DriverModeSwitcher, WheelVisual, VehicleEngineAudio, VehicleSettings
  UI/              MainMenu, Pause, Settings, Credits, EndScreen, SpeedometerHUD
  Audio/           AudioManager, AudioMath
  Save/            SaveManager, SaveData, SaveSerializer
  World/           WaypointLoopMover, NeonFlicker, SurfacePowerReactor
  Debug/           DevQuickSave (namespace DevTools)
Editor/            Tek tık kurulum (BTCSetupMenu → AssetFactory → Scene builders)
Settings/          Input actions, Volume profile, Lighting settings
Tests/EditMode/    15 birim testi
Resources/         BTC_Bootstrap.prefab (üretilir)
(*) = öğrenci TODO'ları içerir
```
Asmdef'ler: `BelowTheCity.Runtime`, `BelowTheCity.Editor`, `BelowTheCity.Tests.EditMode`.

## Servisler ve yaşam döngüsü
`GameBootstrap` (`RuntimeInitializeOnLoadMethod.BeforeSceneLoad`), `Resources/BTC_Bootstrap` prefab'ini sahne yüklenmeden önce oluşturur ve `DontDestroyOnLoad` yapar. Böylece hangi sahneden Play'e basılırsa basılsın servisler hazır olur:

```mermaid
flowchart LR
  Boot[BTC_Bootstrap] --> GM[GameManager]
  Boot --> WS[WorldStateManager]
  Boot --> SM[SaveManager]
  Boot --> ST[SceneTransitionManager]
  Boot --> AM[AudioManager]
  GM -- StateChanged --> Input[PlayerInputReader]
  GM -- StateChanged --> Pause[PauseMenu] & End[EndScreen]
  GM --> ST
  GM --> SM --> WS
  WS -- SurfacePowerChanged --> Reactor[SurfacePowerReactor]
```

## Oyun durumu
`GameStateMachine` saf C# sınıfıdır ve test edilir. İzinli geçişler:
`Boot→{MainMenu,Loading,Playing}` · `MainMenu→Loading` · `Loading→{Playing,MainMenu}` · `Playing→{Paused,GameOver,Victory,Loading}` · `Paused→{Playing,Loading}` · `GameOver/Victory→Loading`.
`GameManager` her duruma bir yan etki bağlar: `timeScale` (Paused/GameOver/Victory = 0), imleç kilidi (yalnızca Playing) ve sahne akışı.

## Oyuncu ↔ araç
```mermaid
sequenceDiagram
  participant In as PlayerInputReader
  participant EE as VehicleEnterExit (öğrenci)
  participant V as Vehicle (IDrivable)
  participant DM as DriverModeSwitcher
  In->>EE: EnterVehiclePressed (F)
  EE->>V: TryEnter(player)
  V->>V: VehicleController.SetDriven(true)
  EE->>DM: EnterDrivingMode(vehicle)
  DM->>In: SetMode(Driving)  (Player map off, Vehicle map on)
  DM->>DM: CameraModeSwitcher.SetVehicle, EVT_PlayerDriving=true
```
HUD yalnızca event kanallarını dinler (`EVT_VehicleSpeedKmh` 0.5 km/s eşikle yayınlanır). Araç koduna referans tutmaz.

## Dual World Energy System (temel PART 1'de hazır)
- Durum: `WorldStateData` (bayraklar, onarılan düğümler, `surfacePowerRestored`), sahne geçişlerinde korunur ve kayda yazılır.
- Yazan: District Zero'daki enerji düğümleri → `WorldStateManager.RepairEnergyNode(id)` (PART 3).
- Okuyan: Yüzeydeki `SurfacePowerReactor` bileşenleri (ışıklar, metro kapıları, tramvay), PART 2–3'te NPC rutinleri ve görev koşulları.

## Kayıt
`persistentDataPath/btc_save_0.json`, atomik yazma (önce `.tmp`, sonra taşıma). Sürüm alanı uyumsuz kayıtları reddeder. Yükleme akışı: `ContinueGame → WorldState.Restore → SetPendingLoad → sahne yüklenir → PlayerSpawner.TryConsumePendingLoad`.

## Kurallar
- Gameplay kodunda `Find*`/`GetComponent` yalnızca `Awake`/`OnEnable` içinde çağrılır; `Update` içinde asla.
- Ayarlanabilir değerler ScriptableObject veya `[SerializeField]` alanlarda durur.
- Sistemler arası bağlantı event veya interface üzerinden kurulur; UI oyun nesnelerine doğrudan referans tutmaz.
- Namespace `BelowTheCity.*`. `Debug`, `Input`, `Camera` gibi Unity adlarıyla çakışan namespace kullanılmaz.

## PART 2 — Yapay zekâ
```
NPC = NPCMotor (NavMeshAgent, takılma kurtarma, hız→animasyon)
    + NPCPerception (görüş konisi, LOS raycast, NoiseSystem dinleme)
    + Brain (CivilianBrain / SentinelBrain) → StateMachine → küçük durum sınıfları
```
```mermaid
stateDiagram-v2
  [*] --> Patrol
  Patrol --> Idle: noktaya vardı
  Idle --> Patrol: bekleme bitti
  Patrol --> Investigate: ses / kısa görüş / ekip alarmı
  Investigate --> Return: alan temiz
  Return --> Patrol
  Patrol --> Chase: şüphe %100
  Investigate --> Chase: görüldü (şüphe ≥ %50)
  Chase --> Capture: menzilde
  Capture --> Chase: kaçtı
  Chase --> Search: görüş kayboldu (2 sn)
  Search --> Return: süre doldu
  Search --> Chase: görüldü
```
Civilian: `Idle ⇄ Wander → Return`, `Observe` (oyuncuyu izler), `React` (korna, fırlatılan kutu, hızlı araç → kaçar), `Interact` (E ile konuşma / görev).

## PART 2 — Görevler
`MissionDatabase` (SO) → `MissionDefinition` (SO) → `ObjectiveDefinition` (ReachLocation, Interact, EnterVehicle, Scan, EnterScene).
Oyun nesneleri yalnızca `MissionEvents.Report(tip, id)` çağırır; `MissionManager` (Bootstrap üzerinde, sahneler arası) eşleştirir, ilerlemeyi `WorldStateData`'ya yazar (kayıtla birlikte saklanır). `MissionTarget` adlı konumlar GPS, işaretçi ve ışık sütunu için kullanılır.

## PART 2 — HUD ve harita
Minimap: ortografik kamera → `RT_Minimap` → yuvarlak minimap + tam ekran harita (M). Simgeler ve GPS çizgisi `MinimapIcon` katmanındadır; ana kamera bunları görmez. Tavanlar `MapHidden` katmanındadır; minimap onların altını görür. GPS: `NavMesh.CalculatePath`, saniyede 2 kez.

## PART 3 — Dual World Energy System
```
EnergyNode (node_A/B/C) --Repair()--> WorldStateManager.RepairEnergyNode --> EnergyChanged / SurfacePowerChanged
        \--> MissionEvents.Report(PowerNode, id)                              |
EnergySocket (fizik)   MenderBrain (AI)   Console (E)                          v
                                                      WorldConditionActivator (yüzey: lamba, neon, tramvay, havai fişek)
                                                      SentinelPowerLink (çekirdek muhafızları)  EnergyCore (bariyer)
```
- `WorldCondition` saf veri + mantıktır (bayrak, yasak bayrak, yüzey gücü, düğüm sayısı) ve birim testlidir. Sahne nesneleri yalnızca olay dinler; her karede sorgu yapmaz.
- Durum `WorldStateData` içinde kayıtla saklanır. Bu yüzden İstanbul'a dönüldüğünde de geçerlidir.
- `MissionManager.AdvanceAndSkipSatisfied`: sırasız onarılan düğümler, sıra kendilerine gelince otomatik geçilir.

## PART 3 — Mender
```mermaid
stateDiagram-v2
  [*] --> Idle: uyuyor
  Idle --> Follow: E ile uyandır
  Follow --> NavigateToFault: yakında arızalı düğüm (Mender modu)
  NavigateToFault --> Repair: onarım noktasına vardı
  Repair --> Follow: düğüm onarıldı
  Follow --> Recharge: pil < %15
  Recharge --> Follow: pil dolu
  Follow --> Idle: E ile "bekle"
```
Sentinel'e `Offline` durumu eklendi: güç yokken görüş/duyma/alarm kapalı, görüş ışığı söner.

## PART 3 — Final
`EnergyCore` → `CoreActivated` bayrağı → halka hızlanması + patlama → `CityLightWave` (uzaklığa göre gecikmeli). Görev 5'in son hedefi `EnterScene Istanbul` → `MissionManager.AllMissionsCompleted` → `CampaignEnding` (6 sn mesaj) → victory kanalı → `GameManager` → Victory ekranı.

## PART 4 — Ses, geri bildirim, kalite, build
```
Oyun olayları ──► GameAudioDirector (Bootstrap) ──► Sfx.Play(id, pos) ──► AudioManager ses havuzu (16, 3D)
  NoiseSystem (adım, iniş, çarpma, tarayıcı)          │                  ▲
  GameNotifications, MissionManager, GameManager      └─ CameraShake ────┘ (Cinemachine Impulse)
  WorldStateManager (hat onarımı, çekirdek, Mender)
SceneAudio (sahne) ── WorldCondition kuralları ──► AudioManager.PlayMusic / PlayAmbience (crossfade)
AudioLibrary (Resources SO) ◄── tools/gen_audio.py çıktıları (setup bağlar)
```
- **Ses kanalları:** BTC_Mixer varsa dB ile çalışır. Yoksa `ChannelGain` doğrudan kaynak sesine uygulanır, böylece 4 kaydırıcı her durumda çalışır.
- **Kalite:** `GraphicsQuality` → `QualityPreset.For(level)` (saf veri, testli) → URP asset (yalnızca build'de) + kamera post-process + LOD bias.
- **Ölçüm:** `PerformanceOverlay` (F2/F10) → `FrameStats` (saf, testli) → CSV.
- **Görsel:**
  - `BoxMeshLibrary`: UV'leri metre cinsinden olan birim küpler; kurulum sırasında oluşan alt asset'lerdir.
  - `BTCAssetFactory.Part4`: dokuları malzemelere bağlar; `SurfaceScroll` suyu MaterialPropertyBlock ile kaydırır.
- **ScenePolish:** her sahne kaydedilmeden önce çalışır. Ses kuralları, impulse dinleyicileri, döngü sesleri, su, ışık gölge bütçesi ve culling mesafelerini ekler.
- **BuildTools:** `Validate` (proje + 4 sahne), menü ve komut satırından build, `build_report.txt`.
- **tools/compilecheck:** Unity'siz derleme, test, API doğrulaması ve lint.
