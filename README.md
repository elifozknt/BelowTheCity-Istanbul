# Below The City: İstanbul
*Every city has another city beneath it.*

![Lüks araçlar](Docs/images/cars_preview.jpg)

CSE 4213 Game Programming final projesi. Track: **3D**. Motor: Unity **6.3 LTS**; paketler: URP, Input System, Cinemachine 3, AI Navigation.

İstanbul'da teslimat yapan bir kurye, gizemli bir sinyalin peşine düşer. Sinyal onu haritalarda olmayan bir metro istasyonuna, oradan da şehrin altındaki teknolojik şehre, District Zero'ya götürür. **Dual World Energy System:** yer altında onarılan enerji hatları yüzeydeki İstanbul'u değiştirir.
- Teslimattan sonra şehir karanlığa gömülür.
- Enerji hatları onarılınca ışıklar geri gelir.
- Çekirdek uyanınca Boğaz'da havai fişekler patlar.

## Durum: PART 10
Oyun baştan sona oynanabilir: 5 görev, 3 NPC türü, 4 sahne, kazanma ve kaybetme. Ses, VFX, kalite ayarları ve build araçları dahil.
- Kod Unity dışında gerçek C# derleyicisiyle derlendi. **104/104 test geçti.** Kullanılan 1.313 Unity API sembolü Unity kaynağıyla doğrulandı (`Docs/TEST_REPORT.md`).
- **Henüz Unity'de oynanarak test edilmedi ve standalone build alınmadı.** Build tek menü komutuyla alınır: `Docs/BUILD.md`.
- **PART 10.2:** Bölüm 2 = dron kovalamacası + Galata kuşatması (tarama turu kaldırıldı). PART 10.1: Bölüm 1 takılma hatası düzeltildi, isabet kolaylaştı.
- **PART 10** (`Docs/SETUP_PART10.md`):
  - Yetenekler: kaçış (C), odak / ağır çekim (V), el bombası (G), silah değiştirme (1/2), adrenalin, zırh.
  - **Erzak sandıkları:** ödül şeridi dönen kutu açılımı (sıradan / nadir / efsanevi).
  - Sahneden çizilen **okunaklı mini harita**.
  - Büyük yazılı **görev paneli**.
- **PART 9** (`Docs/SETUP_PART9.md`): **1. bölüm artık aksiyonlu.**
  - SUV kovalamacası; araçtan ateş edebiliyorsun.
  - İskelede pusu ve takviye dalgası.
  - Zincirleme patlayan kırmızı variller.
  - Ağır çekim, hasar yönü göstergesi.
- **PART 8** (`Docs/SETUP_PART8.md`):
  - **Bütün park hâlindeki arabalara binilebiliyor.**
  - Kapsül figürler yerine **8 gerçek insan modeli** var (Rocketbox, MIT); kadın ve erkek animasyonları ayrı.
  - **6 yan iş**: Galata Baskını, İskele Savunması, Kaçak Kamyonet kovalamacası, Boğaz Yarışı, Kayıp Kargolar, Taksi Ustası. Her iş itibar (★) kazandırıyor.
  - **Silahlı çatışma**: nişan (sağ tık), ateş (sol tık), şarjör (R). Kafaya isabet, siper alan ve seri atan düşmanlar (güvenlik görevlileri, paralı asker).
- **PART 7** (`Docs/SETUP_PART7.md`): **gerçek İstanbul haritası** (OpenStreetMap). Gerçek sokaklar, bina tabanları, kıyı, tepeler, Galata ve 15 Temmuz köprüleri, camiler, Kız Kulesi. Görev mekânları gerçek yerlerine taşınıyor.
- **PART 6** (`Docs/SETUP_PART6.md`):
  - Özgün **lüks araçlar**: vernikli boya, LED şeritler, neon alt ışık.
  - **Kaza hasarı**: göçük, kıvılcım, kırık far, duman ve kaza sesleri.
  - **Devrilen araç** kendi kendine ya da **R** tuşuyla düzelir.
  - **Sürülebilir Boğaz köprüsü** ve karşıda **Üsküdar**.
  - Kat hizalı, gece pencereleri yanan **gerçekçi bina cepheleri**; neon havası korundu.
- **Hocanın karakteri:** MetaPerson Creator + Mixamo dosyalarını `Art/Characters/Teacher` ve `Art/Animations/Mixamo` klasörlerine koyunca kurulum hocayı otomatik olarak oyuncu ve sürücü yapar. Dosyalar yoksa Rocketbox kuryesi (MIT) kullanılır.

## Kurulum
1. Unity 6.3 LTS ile **Universal 3D** projesi oluştur. Paketler: Cinemachine 3.x, Input System, AI Navigation (ProBuilder isteğe bağlı).
2. Bu repodaki `Assets/_BelowTheCity` klasörünü projenin `Assets/` klasörüne kopyala. `Window → TextMeshPro → Import TMP Essential Resources`.
3. **Below The City → Run Full Setup (All Parts)**, sonra **Below The City → Build → Validate Project**.
4. `BTC_MainMenu` → Play. Build için: **Below The City → Build → Windows (64-bit)**.

Ayrıntılı adımlar: `Docs/SETUP_PART1.md` … `Docs/SETUP_PART10.md`

## Kontroller
| Eylem | Klavye/Fare | Gamepad |
|---|---|---|
| Hareket / kamera | WASD / fare, touchpad veya ok tuşları | Sol / sağ çubuk |
| Kamera yakınlaştır | Tekerlek / iki parmak kaydırma | — |
| Koş / zıpla | Shift / Space | Sol çubuk bas / A |
| Araca bin–in | F | Y |
| Nişan al / ateş et / şarjör | Sağ tık / Sol tık / R | LT / RT / B |
| Araçtan ateş | Sol tık | RB |
| Kaçış / Odak / El bombası | C / V / G | R3 / D-pad sol / LB |
| Silah 1-2 | 1 / 2 | D-pad sağ |
| Kontrol yardımı | F1 | — |
| Gaz / fren–geri / direksiyon | W / S / A–D | RT / LT / sol çubuk |
| El freni / korna | Space / H | B / sol çubuk bas |
| Devrilen aracı düzelt | R | D-pad ↓ |
| Etkileşim, al-bırak / fırlat | E / Sol tık | X / RT |
| Tarayıcı / telefon / harita | Q / Tab / M | RB / D-pad ↑ / Select |
| Duraklat | Esc / P | Start |
| FPS göstergesi / 30 sn benchmark | F2 / F10 | — |
| Geliştirici: hızlı kayıt / yükle / AI etiketleri | F5 / F9 / F3 | — |

## Rubrik eşlemesi
Tam tablo ve dürüst durum: `Docs/RUBRIC_CHECKLIST.md`

| Kriter | Puan | Ana sistemler |
|---|---|---|
| NPC & AI | 25 | Civilian (6 durum), Sentinel (8 durum: görüş konisi + LOS + duyma + ekip alarmı), Mender (5 durum, müttefik), NavMesh, takılma kurtarma |
| Player & camera | 15 | `PlayerController` (CharacterController), Input System (klavye, fare, touchpad, gamepad), Cinemachine ThirdPersonFollow + Deoccluder |
| Core loop | 10 | `GameManager` + `GameStateMachine`, 5 bölüm (kilit açma), süreli hedefler, kontrol noktaları, Game Over (sebepli) / Victory, menüler |
| Level design | 10 | Karaköy, Galata, Taksim, garaj, metro, sarnıç, District Zero (4 ada + üst kat); prosedürel PBR dokular |
| Physics | 8 | WheelCollider araçlar, fırlatılabilir enerji hücresi ve yuvası, kol/köprü, hareketli platform, trigger'lar, raycast'ler |
| UI | 7 | Olayla güncellenen HUD, adım listesi, yön tarifi, geri sayım, bölüm kartı, minimap + GPS, telefon, world-space istemler, ?/! simgeleri, ayarlar |
| Animation/VFX | 8 | Rocketbox kurye: hız karışımlı blend tree, havada, sürüş, telefon, sevinç; kıvılcım, patlama, havai fişek, ışık dalgası, kamera sarsıntısı, hasar flaşı, post-processing |
| Audio | 5 | 4 müzik + 4 ambiyans (Dual World durumuna göre), 35 efekt, 3D kaynaklar, 4 kanallı ses ayarı |
| Code | 7 | Küçük component'ler, ScriptableObject veri ve event kanalları, interface'ler, asmdef'ler, 43 birim testi |
| Build | 5 | `BuildTools` (doğrulama + build + rapor), kalite ön ayarları, F2/F10 ölçüm, SRP Batcher, gölge bütçesi |

## Belgeler
- Kurulum: `Docs/SETUP_PART1.md` · `SETUP_PART2.md` · `SETUP_PART3.md` · `SETUP_PART4.md` · `SETUP_PART5.md`
- Build ve test: `Docs/BUILD.md` · `Docs/TEST_REPORT.md` · `Docs/RUBRIC_CHECKLIST.md`
- Tasarım: `Docs/ARCHITECTURE.md` · `Docs/GDD.md`
- Teslim: `Docs/VIDEO_PLAN.md` · `Docs/DEMO_QA.md` · `Docs/ASSET_CREDITS.md` · `Docs/STUDENT_GUIDE_PART1.md` · `PROGRESS.md`
- Araçlar: `tools/gen_textures.py`, `tools/gen_audio.py`, `tools/gen_inputactions.py`, `tools/compilecheck/`

## Krediler
Ana karakter: Microsoft Rocketbox Avatar Library (MIT, © 2020 Microsoft). Başka üçüncü taraf asset yoktur. Geometri, dokular, müzik ve ses efektleri bu projede kodla üretildi (CC0). Font: LiberationSans (SIL OFL). Hazır oyun şablonu veya kit kullanılmamıştır. Ayrıntı: `Docs/ASSET_CREDITS.md`.
