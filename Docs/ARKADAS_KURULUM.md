# Projeyi başka bilgisayarda açma ve şartnameyi bitirme

Bu belge, projeyi GitHub'dan kendi bilgisayarına alıp kalan teslim adımlarını yapacak kişi içindir.
Yapay zekâ yardımcısı kullanacaksan hazır metin: `Docs/ELIF_PROMPT.md`.
Proje deposu: https://github.com/elifozknt/BelowTheCity-Istanbul (dal: **main**)

## 1. Gerekenler (bir kez)
1. **Unity Hub**'ı kur: https://unity.com/download
2. Unity Hub → **Installs → Install Editor** → **Unity 6000.3.31f1** (6.3 LTS).
   Windows'ta ek modül seçmen gerekmez; exe almak için gereken destek Unity ile birlikte gelir. Sürüm tam olarak bu olmalı; başka sürüm projeyi "yükseltmek" ister.
3. **GitHub Desktop**'ı kur: https://desktop.github.com ve GitHub hesabınla giriş yap.

## 2. Projeyi indir
1. GitHub Desktop → **File → Clone repository → URL** sekmesi.
2. URL: `https://github.com/elifozknt/BelowTheCity-Istanbul`
3. Yer olarak kısa bir yol seç, örneğin `C:\Projeler`. (Türkçe karakter ve çok uzun yol Unity'de sorun çıkarabilir.)
4. **Clone**'a bas. İndirme birkaç dakika sürer (yaklaşık 200 MB).

## 3. Unity'de aç
1. Unity Hub → **Projects → Add → Add project from disk** → indirdiğin `BelowTheCity-Istanbul` klasörünü seç.
2. Projeye tıkla. **İlk açılış 10–20 dakika sürebilir** (Unity `Library` klasörünü yeniden oluşturur). Bu normal.
3. Açılınca: **Project** penceresinde `Assets/_BelowTheCity/Scenes/BTC_MainMenu` sahnesine çift tıkla → üstteki **▶ Play**.
4. Oyun çalışıyorsa her şey tamam. **Run Full Setup'a gerek yok**, sahneler depoda hazır.
   - Bir şey eksik görünürse (pembe malzeme, boş sahne): üst menü **Below The City → Run Full Setup (All Parts)**, bitince tekrar Play.

## 4. Build al (şartname: Build, stability and performance — 5 puan)
1. **Below The City → Build → Validate Project**. Console'da kırmızı hata olmamalı.
2. **Below The City → Build → Windows (64-bit)**. Çıktı: `Builds/Windows/BelowTheCity.exe`.
3. Exe'yi aç: ana menü → Yeni Oyun → Esc → Ana menü. Kapanmadan çalışmalı.

## 5. FPS ve Profiler kanıtı (şartname: "Stable frame rate, checked with the Profiler")
1. Exe'de oyun içinde **F2** = FPS göstergesi, **F10** = 30 saniyelik ölçüm.
2. İstanbul'da F10'a bas, 30 sn normal oyna. Çıkan sonucun ekran görüntüsünü al (Win+Shift+S). Metro'da da tekrarla.
3. Profiler:
   - **File → Build Profiles** → **Development Build** ve **Autoconnect Profiler** işaretle → **Build**.
   - Unity'de **Window → Analysis → Profiler** açık dursun, exe'yi çalıştır; Profiler kendiliğinden bağlanır.
   - 20–30 sn oyna, CPU grafiğinin ekran görüntüsünü al.
   - Bitince Development Build işaretini kaldır ve normal build'i (adım 4) tekrar al; teslim edilecek exe o olsun.
4. Ekran görüntülerini `Docs/images/` klasörüne koy (`fps_istanbul.png`, `fps_metro.png`, `profiler.png`).
5. Sonuçları `Docs/TEST_REPORT.md` içindeki **Performans ölçümleri** tablosuna yaz (ortalama FPS, %1 düşük, bilgisayarın ekran kartı).

## 6. Oynanış videosu (2–3 dakika)
- Şartname: videoda veya demoda gösterilmeyen özellik **puanlanmaz**.
- Sırayı `Docs/VIDEO_YONERGESI.pdf` belgesinden takip et (kısa hali: `Docs/VIDEO_PLAN.md`). Kaydı **exe** üzerinden yap (Editor'den değil).
- Kayıt programı: oCam, OBS veya Windows Game Bar (Win+G).
- Ek özellikleri de kısa göster: yumruk (B), silah değiştirme (1–5 / T), silah dükkânı (K), görünüm (L), gözlük butonu (STİL paneli).

## 7. Değişiklikleri GitHub'a gönder
1. GitHub Desktop sol tarafta değişen dosyaları gösterir (ekran görüntüleri, TEST_REPORT).
2. Alta kısa bir açıklama yaz (ör. "FPS ve Profiler kanıtı eklendi") → **Commit to main** → **Push origin**.
3. `Builds/` klasörü bilerek GitHub'a gitmez (.gitignore). Exe'yi teslim için klasörüyle birlikte **zip**'le:
   `Builds/Windows` klasörünün tamamı gerekir (sadece .exe yetmez).

## Teslim listesi (şartname son sayfa)
- [ ] Git deposu (hazır)
- [ ] Windows build: `Builds/Windows` zip
- [ ] 2–3 dk oynanış videosu
- [ ] README: kontroller, 3D track, şartname eşlemesi, kaynakça (hazır)
- [ ] FPS + Profiler ekran görüntüleri ve TEST_REPORT tablosu
- [ ] Canlı demo: `Docs/DEMO_QA.md` sorularına göz at
