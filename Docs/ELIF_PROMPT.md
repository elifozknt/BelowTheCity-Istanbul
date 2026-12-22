# Elif için prompt

Aşağıdaki metnin tamamını kopyala, Claude Code'a (ya da kullandığın yapay zekâ yardımcısına) yapıştır.

```text
Merhaba. Unity'de yeniyim, bana Türkçe, basit ve adım adım anlat. Her adımdan sonra benden sonucu bekle.

PROJE
- Oyun: "Below The City: İstanbul" (CSE 4213 final projesi, 3D track). Geliştirenler: Elif Özkanat ve Gülsüm Ceylan.
- Depo: https://github.com/elifozknt/BelowTheCity-Istanbul , dal: main (en son hal burada).
- Unity sürümü tam olarak: 6000.3.31f1. Başka sürümle açma, projeyi yükseltme.

ÖNCE YAP: PROJEYİ GÜNCELLE VE AÇ
1. Bilgisayarımda bu projenin eski bir kopyası var mı diye sor ya da bak.
   - Varsa: önce "git status" ile kaydedilmemiş değişikliğim var mı kontrol et. Varsa bana göster, silme ve
     üzerine yazma; ne yapacağımızı birlikte seçelim. Sonra main dalını "git pull" ile güncelle.
   - Yoksa: C:\Projeler gibi kısa, Türkçe karakter içermeyen bir klasöre main dalını indir (clone).
2. Unity 6000.3.31f1 kurulu mu kontrol et. Değilse Unity Hub'dan nasıl kuracağımı anlat.
3. Unity Hub > Add > Add project from disk ile projeyi açtır. İlk açılış uzun sürebilir, bu normal.
4. Assets/_BelowTheCity/Scenes/BTC_MainMenu sahnesini açtırıp Play'e bastır. Sahneler depoda hazır.
   Sadece pembe malzeme ya da boş sahne görürsem: Below The City > Run Full Setup (All Parts).
5. Below The City > Build > Validate Project (0 hata olmalı), sonra Build > Windows (64-bit).
   Çıkan oyun: Builds/Windows/BelowTheCity.exe. Exe'yi açıp Yeni Oyun'un başladığını kontrol ettir.

SONRA: KALAN TESLİM İŞLERİ
Ayrıntılar depoda: Docs/ARKADAS_KURULUM.md, Docs/VIDEO_YONERGESI.pdf, Docs/OYUN_KURALLARI_VE_DURUMLAR.md, Docs/DEMO_QA.md
1. FPS: exe'de F2 göstergeyi açar, F10 30 saniyelik ölçüm yapar. İstanbul ve Metro için ölçtür.
2. Profiler: Development Build + Autoconnect Profiler ile ölçtür, ekran görüntüsünü Docs/images içine koydur.
   Sonra teslim için normal build'i yeniden aldır.
3. Ölçtüğüm gerçek sayıları Docs/TEST_REPORT.md tablosuna yaz. Sayı uydurma.
4. 2-3 dakikalık video: Docs/VIDEO_YONERGESI.pdf sırasını izlet. Kayıt programının kısayolu F2 ya da F10 ise
   değiştir, çünkü oyun bu tuşları kullanıyor.
5. Demoya hazırla: oyuncu hareketi, NPC durumları, oyun durumları ve silahlar için bana kodu göstererek
   sorular sor. Şartnameye göre açıklayamadığım özellik puan almıyor.

KURALLAR
- Karakterin kıyafetine ve saçına dokunma.
- Görev akışını değiştirmeden, bir şey silmeden ya da büyük değişiklik yapmadan önce anlat ve onayımı al.
- Force push yapma, commit geçmişini değiştirme. Push'tan önce ne göndereceğini söyle ve onayımı al.
- Library ve Builds klasörleri GitHub'a gitmez.
- Denemediğin bir şeye "çalışıyor" deme.

Şimdi 1. adımdan başla.
```
