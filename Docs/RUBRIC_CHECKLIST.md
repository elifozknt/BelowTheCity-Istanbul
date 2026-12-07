# RUBRIC_CHECKLIST — 3D Track (100 puan)

Kaynak: *CSE 4213 Game Programming — Final Project Rubric* (PDF, 30 Kasım 2026). Çelişki olursa PDF geçerlidir.
Puanlama: Excellent %100 · Good %75 · Basic %40 · Missing %0. Demoda açıklanamayan özellik **Missing** sayılır. Videoda ya da demoda gösterilmeyen özellik puanlanmaz.

**Durum anahtarı:** ✅ Unity'de doğrulandı · 🟢 Kod derlendi + testli, Unity'de oynanarak doğrulanmadı · 🟡 Kod hazır, Unity'de doğrulanmadı · 🧑‍🎓 Öğrenci TODO · ⏳ Sonraki part · ❌ Yok

> PART 5 itibarıyla tüm kod gerçek C# derleyicisiyle derlendi; 55 test geçti ve kullanılan 1.100 Unity API sembolü Unity kaynağıyla doğrulandı (`TEST_REPORT.md`). Yine de hiçbir satır ✅ değil, çünkü Unity'de oynanarak test edilmedi. PART 1–5 Unity Editor olmadan hazırlandı. PART 1'in kurulumu Unity'de çalıştı (ekran görüntüleri), oynanış testi henüz yapılmadı. Her satır ancak Unity'de test edilince ✅ olur; "Doğrulama" sütunu bu testin nasıl yapılacağını söyler.

| # | Kriter (Excellent şartı) | Puan | Dosya / sahne | Durum | Doğrulama |
|---|---|---|---|---|---|
| **1** | **NPC & AI** | **25** | | | |
| 1a | En az 2 farklı NPC türü, NavMesh agent | | `CivilianBrain` (İstanbul, 17 kişi), `SentinelBrain` (Metro 3 + District Zero 4 robot), **`MenderBrain`** (müttefik robot), `NPCMotor` (NavMeshAgent) | 🟡 | 3 tür, hepsi NavMeshAgent |
| 1b | Her türde ≥4 durumlu FSM | | `StateMachine` + Civilian 6 durum (`CivilianStates.cs`), Sentinel 8 durum (`SentinelStates.cs`, Offline dahil), Mender 5 durum (`MenderStates.cs`) | 🟡 | F3 ile durum etiketleri, seçili NPC'de Gizmo |
| 1c | Görüş konisi + LOS Raycast + duyma/alarm | | `NPCPerception` (koni + raycast), `NoiseSystem` (adım, iniş, kutu, korna, tarayıcı), `AlertNetwork` (Sentinel'ler birbirini çağırır), şüphe ölçeri | 🟡 | Kolon arkasında saklan; kutu fırlat; koş → duyar |
| 1d | Animasyon agent hızını takip eder | | `NPCMotor.SyncAnimation`: Animator "Speed" = agent.velocity + placeholder gövde sallanması | 🟡 (rigged model PART 4) | Kayma yok |
| 1e | NPC asla takılmaz | | `NPCMotor.DetectStuck` (1.5 sn hareketsizse kurtarma + yeniden yol), güvenlik zaman aşımları | 🟡 | 5 dk soak testi, `UnstuckCount` |
| **2** | **Player control & camera** | **15** | | | |
| 2a | CharacterController + Input System | | `PlayerController.cs`, `PlayerInputReader.cs`, `BTC_Controls.inputactions` | 🟡 | Klavye, fare, touchpad, ok tuşları, gamepad |
| 2b | Akıcı hareket, zıplama, yokuş | | Galata rampaları (14°), basamaklar (0.25 m), coyote/buffer, kamera zoom + otomatik takip | 🟡 | STUDENT_GUIDE §1 kabul testleri |
| 2c | Cinemachine, duvardan geçmeyen kamera | | `CM_OnFoot` (ThirdPersonFollow + Avoid Obstacles), `CM_Vehicle` (Deoccluder), `CameraLookController` | 🟡 | Garaj içinde duvara sırtını ver, kamera kırpılmamalı |
| **3** | **Core loop & game state** | **10** | | | |
| 3a | Merkezi game-state manager | | `GameManager` + saf `GameStateMachine` (unit test) | 🟡 | EditMode testleri |
| 3b | Ana menü, pause, game over, restart | | `BTC_MainMenu`, `PauseMenuController`, `EndScreenController` | 🟡 | Her yolu elle dene |
| 3c | Net hedef, win/lose | | 5 görev (`MissionManager`). Lose: Sentinel yakalarsa, denize ya da uçuruma düşersen Game Over → checkpoint'ten devam. Win: çekirdek → yüzey → `CampaignEnding` → Victory | 🟡 | Yakalan → Game Over → Tekrar dene |
| **4** | **Level & environment** | **10** | | | |
| 4a | Farklı bölgeleri olan tam seviye | | Karaköy, Galata, Taksim, garaj, metro, sarnıç, District Zero (varış, meydan, 2 ada, üst kat) | 🟡 placeholder | Sahne turu |
| 4b | ProBuilder / Terrain / modüler | | Kodla üretilen modüler greybox → PART 2'de ProBuilder detay | 🟡 | — |
| 4c | Işık oyuncuyu yönlendirir | | Neon tabelalar, Galata uplight, metro "M", District Zero: düğüm ışıkları + çekirdeğe giden güç hatları, hedef tabelaları | 🟡 | Video: oyuncu ışıkları takip ediyor |
| 4d | NavMesh tüm seviyede doğru bake | | `NavMeshBaker` (İstanbul + Metro + District Zero, asset olarak), `NavMeshBakeGuard` | 🟡 | AI Navigation overlay |
| **5** | **3D physics & interaction** | **8** | | | |
| 5a | Rigidbody, collider, trigger, layer, raycast | | Araç Rigidbody + WheelCollider, fırlatılan `EnergyCell` (Rigidbody) + `EnergySocket` trigger'ı, kinematik `MovingPlatform`, katmanlar, trigger'lar, etkileşim raycast'i, görüş raycast'i, güvenli çıkış CheckCapsule/Raycast | 🟡 | — |
| 5b | ≥2 etkileşimli obje türü | | Araçlar, `Throwable` (fırlat → ses), `SlidingDoor`, `Lever` + `FlagMover` köprü, `EnergyCell`/`EnergySocket`, `MovingPlatform`, `EnergyNode` konsolu, `Checkpoint`, `ScanTarget` | 🟡 | — |
| **6** | **UI & HUD** | **7** | | | |
| 6a | HUD event ile güncellenir | | Hız göstergesi, `MissionHUD`, `PlayerStatusHUD` (sağlık + ses), `NotificationToast`, `PhoneUI` — hepsi event ile; minimap, GPS, hedef işaretçisi | 🟡 | Profiler: HUD her kare güncellenmiyor |
| 6b | World-space UI | | `WorldPrompt` (E/F istemi), `SentinelAlertIcon` (?/!), `SpeechBubble`, `NPCDebugLabel` | 🟡 | — |
| 6c | Okunur menüler (klavye + gamepad) | | TMP menüler, `SetSelectedGameObject` | 🟡 | Gamepad ile tüm menüler |
| **7** | **Animation & visual feedback** | **8** | | | |
| 7a | Rigged karakter, blend tree (idle/walk/run) + action | | **Rocketbox kurye** (rig'li, MIT) + `AC_Courier`: 1D blend tree (durma 0, yürüme 1.0, hızlı yürüme 1.5, koşu 2.2, hızlı koşu 5.5 m/s) + Airborne, Driving, Phone, Cheer | 🟢 animasyon bağlama testi | Video: yürü, koş, araca bin |
| 7b | VFX + hit feedback | | Partiküller: arıza/onarım kıvılcımı, çekirdek patlaması, havai fişek (`VFXFactory`). Ayrıca `CityLightWave`, `NeonFlicker`. **Hit feedback:** Cinemachine Impulse sarsıntısı (çekirdek, hat, yakalanma, sert iniş, araç çarpması), kırmızı hasar flaşı + hasar sesi, Sentinel ?/! sesleri | 🟡 | Video 0:25, 2:20 |
| 7c | Ölçülü post-processing | | `VP_IstanbulSunset`, `VP_Metro`, `VP_DistrictZero` (bloom, ACES, renk ayarı, vinyet); Düşük kalitede kapalı. Ayrıca prosedürel PBR dokular + normal map'ler | 🟡 | — |
| **8** | **Audio** | **5** | | | |
| 8a | Müzik + spatial 3D ses (NPC ve ortam) | | 4 müzik + 4 ambiyans döngüsü (sahneye ve Dual World durumuna göre, `SceneAudio`), 35 efekt. 3D: motor, korna, adımlar, Sentinel alarmları, kıvılcım ve asansör döngüleri, havai fişek (`Sfx` havuzu) | 🟢 | Video boyunca |
| 8b | Menüde ses ayarı | | `SettingsMenuController` 4 kanal; BTC_Mixer olmadan da her kanal çalışıyor (`AudioManager.ChannelGain`) | 🟢 | Kaydırıcıyı oynat → ses değişir |
| **9** | **Code architecture** | **7** | | | |
| 9a | Küçük, tek amaçlı component'ler, god class yok | | 117 runtime dosyası; en büyüğü `VehicleController` (278 satır), Mender/Sentinel mantığı durum sınıflarına bölünmüş | 🟡 | — |
| 9b | ScriptableObject veri | | `SO_PlayerMotor`, `SO_Vehicle_*`, AI profilleri (`SO_Civilian`, `SO_Sentinel`, `SO_Mender`), 5 görev SO'su, event kanalları | 🟡 | — |
| 9c | Event / interface | | `IDrivable`, `IInteractable`, `IDamageable`, event kanalları, C# event'leri | 🟡 | — |
| 9d | Anlamlı commit'lerle temiz Git geçmişi | | Her part için anlamlı commit'ler (ZIP içindeki `.git`). Kendi değişikliklerini de commit'le | 🟡 | `git log --oneline` |
| **10** | **Build & performance** | **5** | | | |
| 10a | Standalone build, crash/Console hatası yok | | `BuildTools`: Validate Project + Windows/macOS/Linux build + komut satırı + `build_report.txt` | ❌ **build bu ortamda alınamadı** (Unity yok) — kullanıcı tek tıkla alır | `Docs/BUILD.md` A |
| 10b | Profiler ile kontrol edilmiş stabil FPS | | Static batching, SRP Batcher, instancing, gölge bütçesi, culling mesafeleri, kalite ön ayarları, kare başına bellek ayırmayan kod (otomatik lint), F2 göstergesi + F10 CSV benchmark | ⏳ ölçüm kullanıcıda | `Docs/BUILD.md` C |

## Teslim maddeleri (PDF "Submission and rules")
| Madde | Durum |
|---|---|
| Unity 6.3 LTS projesi + Unity `.gitignore` + commit geçmişi | 🟡 `.gitignore` + commit geçmişi hazır; projeyi kendi GitHub repo'na gönder |
| Windows/macOS standalone build (yoksa Build kriteri 0) | ⏳ menü hazır, **kullanıcı build alacak** (`Docs/BUILD.md`) |
| 2–3 dk oynanış videosu (puanlanacak her özellik videoda görünmeli) | ⏳ çekim planı hazır: `Docs/VIDEO_PLAN.md` |
| README: kontroller, track, rubrik eşlemesi, asset kredileri | ✅ `README.md` |
| Canlı demo + kod soruları | 🧑‍🎓 `Docs/DEMO_QA.md` (17 soru + dosya yolları) |
| Asset Store'dan hazır oyun şablonu/kit yok | ✅ hiçbiri kullanılmadı |

## PART 3 şartname doğrulaması (7 Aralık 2026)
| Şart | Karşılayan | Not |
|---|---|---|
| ≥2 NPC türü, her biri ≥4 durum | Civilian 6, Sentinel 8, Mender 5 | Fazlası var |
| Görüş + LOS + duyma | `NPCPerception`, `NoiseSystem`, `AlertNetwork` | Sentinel Offline iken kapalı |
| Win/lose | Victory: `CampaignEnding`; Game Over: yakalanma, düşme | Her ikisi de sahnede ulaşılabilir |
| ≥2 etkileşimli obje | 9 tür | — |
| Fizik objesi | `EnergyCell` (Rigidbody, fırlat), yuva trigger'ı, kinematik platform | — |
| VFX | 4 partikül türü + ışık dalgası | Rubrik "Excellent": kamera sarsıntısı PART 4 |
| Özgün mekanik | Dual World: yer altındaki onarım yüzeyi değiştirir, kayıtla saklanır | 6 birim testi |
| Hazır şablon yok | Tümü projeye özel kod | ✅ |
| Eksikler (PART 4) | Ses klipleri, rigged modeller, standalone build, Profiler, video | Build kriteri build olmadan 0 puan alır |

## PART 4 final denetim (7 Aralık 2026)
| Kriter | Tahmini seviye (Unity testleri geçerse) | Excellent için eksik |
|---|---|---|
| 1 NPC & AI (25) | Excellent | 1d: rigged NPC modeli (şu an gövde sallanması + Speed parametresi) |
| 2 Player & camera (15) | Excellent | — |
| 3 Core loop (10) | Excellent | — |
| 4 Level (10) | Good–Excellent | Placeholder geometri. Dokular eklendi; ProBuilder/model detayı yok |
| 5 Physics (8) | Excellent | — |
| 6 UI (7) | Excellent | — |
| 7 Animation & VFX (8) | Excellent | — (PART 5: gerçek rig'li karakter) |
| 8 Audio (5) | Excellent | — |
| 9 Code (7) | Excellent | Kendi commit'lerin |
| 10 Build (5) | **Build alınırsa** Good–Excellent, alınmazsa 0 | Build + Profiler kanıtı (`BUILD.md`) |

**En yüksek puan getirecek 3 iş:**
1. Build al ve Profiler ekran görüntüsünü kaydet.
2. ~~Mixamo klipleri~~ PART 5'te Rocketbox ile çözüldü. Kalan iyileştirme: NPC'leri de Rocketbox karakterleriyle değiştirmek.
3. Videoyu `VIDEO_PLAN.md` planına göre çek.
