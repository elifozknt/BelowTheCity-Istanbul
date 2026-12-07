# Below The City: İstanbul
*Every city has another city beneath it.*

CSE 4213 Game Programming final projesi. Track: **3D**, Unity **6.3 LTS**, URP, Input System, Cinemachine 3.

İstanbul'da teslimat yapan bir kurye, gizemli bir sinyalin peşinden haritalarda olmayan bir metro istasyonuna ve şehrin altındaki teknolojik şehre, District Zero'ya iner. Yer altında onarılan enerji hatları yüzeydeki İstanbul'u değiştirir (Dual World Energy System).

## Durum
**PART 3 — District Zero & Final** (baştan sona oynanabilir: 5 görev, 3 NPC türü, Dual World Energy System, Victory). Grafikler placeholder. Ayrıntılar için `PROGRESS.md`'ye bak.
> Proje Unity'de henüz derlenmedi ve çalıştırılmadı. Kurulum: `Docs/SETUP_PART1.md` → `SETUP_PART2.md` → `SETUP_PART3.md`.

## Hızlı kurulum
1. Unity 6.3 LTS ile **Universal 3D** şablonundan proje oluştur, bu klasörün içeriğini köke kopyala.
2. Paketler: Cinemachine 3.x, Input System, AI Navigation, ProBuilder.
3. Window → TextMeshPro → Import TMP Essential Resources.
4. **Below The City → Run Full Setup (Part 1 + 2 + 3)**.
5. `BTC_MainMenu` veya `BTC_Istanbul` → Play.

## Kontroller
| Eylem | Klavye/Fare | Gamepad |
|---|---|---|
| Hareket / kamera | WASD / fare, touchpad veya ok tuşları | Sol / sağ çubuk |
| Kamera yakınlaştır | Tekerlek / iki parmak kaydırma | — |
| Koş / zıpla | Shift / Space | Sol çubuk bas / A |
| Araca bin–in | F | Y |
| Gaz / fren–geri / direksiyon | W / S / A–D | RT / LT / sol çubuk |
| El freni / korna | Space / H | B / sol çubuk bas |
| Etkileşim / al-bırak · fırlat | E · Sol tık | X · RT |
| Tarayıcı · telefon · harita | Q · Tab · M | RB · D-pad ↑ · Select |
| Duraklat | Esc / P | Start |
| Geliştirici: hızlı kayıt / yükle / AI etiketleri | F5 / F9 / F3 | — |

## Rubrik eşlemesi
Tam tablo: `Docs/RUBRIC_CHECKLIST.md`.
| Kriter | Puan | Ana sistemler |
|---|---|---|
| NPC & AI | 25 | Civilian (6 durum), Sentinel (8 durum), görüş konisi + LOS + duyma + alarm, Mender (5 durum, müttefik), NavMesh |
| Player & camera | 15 | `PlayerController` (CharacterController), `PlayerInputReader`, Cinemachine ThirdPersonFollow + Deoccluder |
| Core loop | 10 | `GameManager` + `GameStateMachine`, menüler, pause, game over/victory, restart |
| Level design | 10 | Karaköy, Galata (rampa/merdiven), Taksim, garaj, metro, District Zero (4 ada + üst kat) |
| Physics | 8 | WheelCollider araçlar, fırlatılabilir enerji hücresi + yuva, kol/köprü, hareketli platform, trigger'lar, raycast'ler |
| UI | 7 | Event tabanlı hız göstergesi, TMP menüler, world-space istemler (PART 2) |
| Animation/VFX | 8 | Mixamo humanoid + blend tree, kıvılcım/patlama/havai fişek partikülleri, ışık dalgası, post-processing |
| Audio | 5 | AudioManager + Mixer (4 kanal), 3D motor sesi |
| Code | 7 | Interface'ler, SO event kanalları, asmdef'ler, birim testleri |
| Build | 5 | PART 4 |

## Belgeler
`Docs/SETUP_PART1.md` · `Docs/SETUP_PART2.md` · `Docs/SETUP_PART3.md` · `Docs/STUDENT_GUIDE_PART1.md` · `Docs/RUBRIC_CHECKLIST.md` · `Docs/ARCHITECTURE.md` · `Docs/GDD.md` · `Docs/ASSET_CREDITS.md` · `Docs/TEST_REPORT.md` · `PROGRESS.md`

## Krediler
Üçüncü taraf assetler `Docs/ASSET_CREDITS.md`'de listelenir. PART 1'de üçüncü taraf asset yoktur.
Hazır oyun şablonu veya kit kullanılmamıştır (rubrik kuralı).
