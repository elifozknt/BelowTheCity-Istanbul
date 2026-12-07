# RUBRIC_CHECKLIST — 3D Track (100 puan)

Kaynak: *CSE 4213 Game Programming — Final Project Rubric* (PDF, 30 Kasım 2026). Çelişki olursa PDF geçerlidir.
Puanlama: Excellent %100 · Good %75 · Basic %40 · Missing %0. Demoda açıklanamayan özellik **Missing** sayılır. Videoda ya da demoda gösterilmeyen özellik puanlanmaz.

**Durum anahtarı:** ✅ Unity'de doğrulandı · 🟡 Kod hazır, Unity'de doğrulanmadı · 🧑‍🎓 Öğrenci TODO · ⏳ Sonraki part · ❌ Yok

> Bu tablodaki hiçbir satır henüz ✅ değil: PART 1 Unity Editor olmadan hazırlandı. Her satır ancak Unity'de test edilince ✅ olur; "Doğrulama" sütunu bu testin nasıl yapılacağını söyler.

| # | Kriter (Excellent şartı) | Puan | Dosya / sahne | Durum | Doğrulama |
|---|---|---|---|---|---|
| **1** | **NPC & AI** | **25** | | | |
| 1a | En az 2 farklı NPC türü, NavMesh agent | | PART 2: Civilian, Sentinel · PART 3: Mender | ⏳ | Sahnede 3 tür, NavMeshAgent |
| 1b | Her türde ≥4 durumlu FSM | | Civilian 6, Sentinel 7, Mender 5 durum (plan) | ⏳🧑‍🎓 | Debug Gizmo ile durum etiketi |
| 1c | Görüş konisi + LOS Raycast + duyma/alarm | | `NPCPerception` (PART 2) | ⏳🧑‍🎓 | Gizmo koni, duvar arkası test |
| 1d | Animasyon agent hızını takip eder | | `PlayerAnimatorBridge` deseni NPC'ye uyarlanacak | ⏳🧑‍🎓 | Kayma yok |
| 1e | NPC asla takılmaz | | Stuck detection (PART 2) | ⏳🧑‍🎓 | 5 dk soak testi |
| **2** | **Player control & camera** | **15** | | | |
| 2a | CharacterController + Input System | | `PlayerController.cs`, `PlayerInputReader.cs`, `BTC_Controls.inputactions` | 🟡 + 🧑‍🎓 (TODO 1–5) | Klavye ve gamepad |
| 2b | Akıcı hareket, zıplama, yokuş | | Galata rampaları (14°), basamaklar (0.25 m), coyote/buffer | 🧑‍🎓 | STUDENT_GUIDE §1 kabul testleri |
| 2c | Cinemachine, duvardan geçmeyen kamera | | `CM_OnFoot` (ThirdPersonFollow + Avoid Obstacles), `CM_Vehicle` (Deoccluder), `CameraLookController` | 🟡 | Garaj içinde duvara sırtını ver, kamera kırpılmamalı |
| **3** | **Core loop & game state** | **10** | | | |
| 3a | Merkezi game-state manager | | `GameManager` + saf `GameStateMachine` (unit test) | 🟡 | EditMode testleri |
| 3b | Ana menü, pause, game over, restart | | `BTC_MainMenu`, `PauseMenuController`, `EndScreenController` | 🟡 | Her yolu elle dene |
| 3c | Net hedef, win/lose | | Victory/GameOver state + event kanalları hazır; tetikleyiciler PART 3 | ⏳ | Görev 5 sonunda Victory |
| **4** | **Level & environment** | **10** | | | |
| 4a | Farklı bölgeleri olan tam seviye | | Karaköy, Galata, Taksim, garaj, metro girişi · PART 3: District Zero | 🟡 placeholder | Sahne turu |
| 4b | ProBuilder / Terrain / modüler | | Kodla üretilen modüler greybox → PART 2'de ProBuilder detay | 🟡 | — |
| 4c | Işık oyuncuyu yönlendirir | | Neon tabelalar, Galata uplight, iskele kemeri, metro "M" | 🟡 | Video: oyuncu ışıkları takip ediyor |
| 4d | NavMesh tüm seviyede doğru bake | | PART 2 (`NavMeshSurface`) | ⏳ | NavMesh görünümü |
| **5** | **3D physics & interaction** | **8** | | | |
| 5a | Rigidbody, collider, trigger, layer, raycast | | Araç Rigidbody + WheelCollider, katmanlar, metro trigger, çıkış CheckCapsule/Raycast | 🟡 + 🧑‍🎓 | — |
| 5b | ≥2 etkileşimli obje türü | | Araçlar (binilebilir) · PART 2–3: kapılar, şalterler, fırlatılabilir kutular | ⏳ | — |
| **6** | **UI & HUD** | **7** | | | |
| 6a | HUD event ile güncellenir | | `SpeedometerHUD` ← `EVT_VehicleSpeedKmh`, `EVT_PlayerDriving` | 🟡 | Profiler: HUD her kare güncellenmiyor |
| 6b | World-space UI | | PART 2: etkileşim istemleri, NPC alarm ikonları | ⏳ | — |
| 6c | Okunur menüler (klavye + gamepad) | | TMP menüler, `SetSelectedGameObject` | 🟡 | Gamepad ile tüm menüler |
| **7** | **Animation & visual feedback** | **8** | | | |
| 7a | Rigged karakter, blend tree (idle/walk/run) + action | | `AC_Player` + Mixamo atama aracı · Jump state | 🟡 (klipler öğrencide) | STUDENT_GUIDE §4 |
| 7b | VFX + hit feedback | | `NeonFlicker` · PART 4: partiküller, kamera sarsıntısı | ⏳ | — |
| 7c | Ölçülü post-processing | | `VP_IstanbulSunset` | 🟡 | — |
| **8** | **Audio** | **5** | | | |
| 8a | Müzik + spatial 3D ses (NPC ve ortam) | | `AudioManager` (müzik geçişi), `VehicleEngineAudio` (3D) · klipler PART 4 | 🟡 (klip yok) | — |
| 8b | Menüde ses ayarı | | `SettingsMenuController` (4 kanal) + BTC_Mixer (manuel) | 🟡 | Kaydırıcı → mixer dB |
| **9** | **Code architecture** | **7** | | | |
| 9a | Küçük, tek amaçlı component'ler, god class yok | | 52 dosya, en büyük runtime dosyası ~170 satır | 🟡 | — |
| 9b | ScriptableObject veri | | `SO_PlayerMotor`, `SO_Vehicle_*`, event kanalları | 🟡 | — |
| 9c | Event / interface | | `IDrivable`, `IInteractable`, `IDamageable`, event kanalları, C# event'leri | 🟡 | — |
| 9d | Anlamlı commit'lerle temiz Git geçmişi | | Başlangıç commit'leri hazır; öğrenci commit'leri gerekli | 🟡 | `git log --oneline` |
| **10** | **Build & performance** | **5** | | | |
| 10a | Standalone build, crash/Console hatası yok | | Build Settings hazır | ❌ build alınmadı | PART 4 |
| 10b | Profiler ile kontrol edilmiş stabil FPS | | Static batching, instanced materyaller, ışık bütçesi | ⏳ | PART 4 profiler raporu |

## Teslim maddeleri (PDF "Submission and rules")
| Madde | Durum |
|---|---|
| Unity 6.3 LTS projesi + Unity `.gitignore` + commit geçmişi | 🟡 `.gitignore` hazır, repo başlatıldı |
| Windows/macOS standalone build (yoksa Build kriteri 0) | ❌ PART 4 |
| 2–3 dk oynanış videosu (puanlanacak her özellik videoda görünmeli) | ⏳ PART 4 çekim planı |
| README: kontroller, track, rubrik eşlemesi, asset kredileri | 🟡 `README.md` |
| Canlı demo + kod soruları | 🧑‍🎓 STUDENT_GUIDE demo soruları |
| Asset Store'dan hazır oyun şablonu/kit yok | ✅ hiçbiri kullanılmadı |
