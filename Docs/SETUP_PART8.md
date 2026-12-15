# PART 8 — Bütün araçlar, gerçek insanlar, yan işler ve silahlı çatışma

## Neler yeni?
1. **Bütün park hâlindeki arabalara binilebiliyor.** Arabanın yanına git, **F**'ye bas, sür.
   - El yapımı haritada 11 araba var.
   - Gerçek haritada (PART 7) sokak kenarlarına en fazla 32 araba park ediliyor.
   - Park hâlindeki arabaların farları sadece sürerken yanıyor (performans için).
   - Tramvay ve vapur sürülemiyor; bunlar şehrin hareketli dekoru.
2. **Çubuk figürler gitti, yerlerine gerçek insanlar geldi.** 8 farklı Rocketbox karakteri var: kadın, erkek, takım elbiseli. Kadınlar kadın, erkekler erkek animasyonlarıyla yürüyor. Kemal Usta yaşlı bir adam modeli.
3. **6 yan iş (Yan İşler).** Şehirde sarı ışık sütunları var. Yanına gidip **E**'ye bas:

| # | İş | Yer | Ne yapıyorsun |
|---|---|---|---|
| 1 | **Galata Baskını** 🔫 | Galata | 5 silahlı kaçakçıyı etkisiz hale getir, çalınan çantayı al, iskeleye götür |
| 2 | **İskele Savunması** 🔫 | Karaköy İskelesi | Kemal Usta'yı iki saldırı dalgasına karşı koru (4 + 5 düşman) |
| 3 | **Kaçak Kamyonet** 🚗🔫 | Taksim | Kaçan kamyonete araçla 4 kez çarp; durunca inen 3 kişilik ekiple çatış |
| 4 | **Boğaz Yarışı** 🏁 | Garaj | Araçla 4 neon kapıdan süre bitmeden geç (süre mesafeye göre hesaplanıyor) |
| 5 | **Kayıp Kargolar** 📦 | Garaj | Şehre dağılan 8 paketi 15 dakikada topla, garaja getir |
| 6 | **Taksi Ustası** 🚕 | Garaj | Sarı taksiyle iki müşteriyi süre bitmeden yerine bırak |

   - Her iş **itibar** (★) kazandırıyor. Toplam itibar sağ altta görünüyor ve kaydediliyor.
   - Süre biterse ya da kamyonet kaçarsa iş başarısız oluyor. Sütuna dönüp yeniden başlayabilirsin.
   - Yan iş çalışırken GPS, işaretçi ve harita okları o işi gösteriyor. İş bitince ana göreve dönüyorlar.
   - Yan işler ana hikâyeden bağımsız; hikâyeyi bozmuyor.
4. **Silahlı çatışma (hocanın isteği).**
   - **Sağ tık:** nişan al (kamera omuza yaklaşır, karakter iki elle hedefe döner).
   - **Sol tık:** ateş.
   - **R:** şarjör değiştir.
   - Gamepad: LT nişan, RT ateş, B şarjör.
   - Kafaya isabet 2,5 kat hasar veriyor. Uzaktan atışın hasarı azalıyor.
   - Düşmanlar seni görünce ya da silah sesini duyunca saldırıyor.
     - 8–16 m mesafede kalıp yana kayıyorlar.
     - Kısa seriler hâlinde ateş ediyorlar. Koşarsan ya da uzaktaysan daha az isabet ediyorlar. Her serinin ilk mermisi uyarı amaçlı.
     - Biri vurulunca 25 m içindeki arkadaşları da çatışmaya katılıyor.
   - Araçtayken düşman mermisi arabaya hasar veriyor, sana ise çok daha az işliyor.
   - Ölen düşmanlar bazen mermi bırakıyor. İşlerin içinde mermi ve ilk yardım kutuları da var.
   - Siviller vurulamaz; silah sesini duyunca kaçarlar. Metro robotları da silah sesini duyar.

## Kurulum (adım adım)
1. Bu ZIP'teki `Assets/_BelowTheCity` klasörünü projendeki aynı klasörün **üstüne kopyala**. "Değiştir" de.
   - Yeni klasörler gelecek: `Art/Characters/People` (11 karakter), `Scripts/Combat`, `Scripts/SideJobs`.
   - Yeni ses dosyaları: `Audio/SFX/gunshot_*` vb.
2. Unity'ye dön. Dosyalar içe aktarılırken birkaç dakika bekle (yaklaşık 20 MB yeni karakter verisi).
3. Menüden **Below The City → Run Full Setup (All Parts)** çalıştır.
   - Karakterler, düşmanlar, silahlar, park hâlindeki arabalar ve yan işler otomatik kuruluyor.
   - Gerçek harita (`Map/istanbul.osm`) varsa her şey gerçek İstanbul'a yerleştiriliyor.
4. `BTC_MainMenu` sahnesini aç → **Play**.

> **Not:** Kontroller yeni eklendi (Fire/Aim/Reload). Unity "Input Actions" dosyasının değiştiğini söylerse **Yes / Reimport** de.

## Hızlı test listesi
| # | Ne yap | Ne görmelisin | ☐ |
|---|---|---|---|
| 1 | Garajdan çık, yürü | Sokaklarda farklı kıyafetlerde kadın ve erkekler yürüyor; ayakları kaymıyor | ☐ |
| 2 | Park hâlindeki bir arabanın yanında **F** | Arabaya biniyorsun, farlar yanıyor, sürebiliyorsun | ☐ |
| 3 | **Sağ tık** basılı tut | Kamera omuza yaklaşıyor, karakter tabancayı iki elle kaldırıyor, ortada nişangâh var | ☐ |
| 4 | **Sol tık** | Ses, namlu ışığı, mermi izi, duvarda kıvılcım; sağ altta mermi sayısı azalıyor | ☐ |
| 5 | **R** | Şarjör sesi; sayı 12'ye dönüyor | ☐ |
| 6 | Galata'daki sarı sütunda **E** | "YAN İŞ · Galata Baskını" paneli; düşmanlar ateş ediyor; vurunca X işareti | ☐ |
| 7 | 5 düşmanı yen → çantayı al → iskeleye götür | "İŞ TAMAM +250 ★"; sağ altta itibar artıyor | ☐ |
| 8 | Taksim'deki iş: Kaçak Kamyonet | Kamyonet kaçıyor; 4 çarpmadan sonra duruyor, 3 kişi iniyor | ☐ |
| 9 | Garajda Boğaz Yarışı | Sadece sıradaki neon kapı görünüyor; süre sayıyor | ☐ |
| 10 | Taksi Ustası'nı taksi olmayan bir arabayla dene | "Bu iş için doğru araçla gel." uyarısı | ☐ |

## Sorun olursa
- **Karakterler pembe görünüyor:** `Art/Characters/People/<isim>/Textures` klasörü eksik kopyalanmış. Klasörü yeniden kopyala → Run Full Setup.
- **Karakterler T-pozunda duruyor:** `Art/Animations/Rocketbox` içindeki `RB_f_*.fbx` dosyaları eksik. Yeniden kopyala → Run Full Setup.
- **Düşmanlar kımıldamıyor:** NavMesh oluşmamış. Run Full Setup'ı yeniden çalıştır. Konsolda "NavMesh" uyarısı var mı bak.
- **Sol tık hem fırlatıyor hem ateş ediyor:** olmamalı. Elinde kutu varken ilk tık fırlatır, silah 0,25 sn bekler.

## Lisans
Yeni karakterler: Microsoft Rocketbox Avatar Library (MIT, © 2020 Microsoft). Silahlar, kutular, kapılar, sesler ve kodlar bu projede üretildi (CC0).
