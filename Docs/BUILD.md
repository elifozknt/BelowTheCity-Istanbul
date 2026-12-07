# Standalone build ve performans kanıtı

Rubrikte build olmadan "Build & performance" kriteri **0 puan** alır. Bu belge build'i ve Profiler kanıtını adım adım anlatır.

## A. Menüden build (en kolay yol)
1. `Below The City → Build → Validate Project` → **0 errors** olmalı.
2. `Below The City → Build → Windows (64-bit)` (Mac'te `macOS`).
   - Önce doğrulama tekrar çalışır. Hata varsa build başlamaz ve hangi kontrolün başarısız olduğu yazılır.
   - Build yeri: `Builds/Windows/BelowTheCity.exe`. `Builds/` git'e girmez (`.gitignore`).
   - Rapor: `Builds/Windows/build_report.txt`. İçinde sonuç, hata/uyarı sayısı, boyut, süre, adımlar ve doğrulama listesi var.
3. Build'i çalıştır ve kontrol et:
   - Ana menü açılıyor mu?
   - Yeni Oyun → garaj → kamyonet çalışıyor mu?
   - Esc menüsü açılıyor mu?
   - Ayarlar → Grafik Kalitesi değişince görüntü değişiyor mu?
   - F2 FPS göstergesini gösteriyor mu?

> Windows build için Unity Hub'da **Windows Build Support (Mono)** modülü kurulu olmalı. Varsayılan olarak kuruludur. Yoksa: Unity Hub → Installs → 6.3 → ⚙ → Add modules.

## B. Komut satırından build
Proje klasöründe PowerShell aç ve Unity sürüm yolunu kendine göre düzelt:
```powershell
& "C:\Program Files\Unity\Hub\Editor\6000.3.26f1\Editor\Unity.exe" -batchmode -quit -projectPath . `
  -executeMethod BelowTheCity.EditorTools.BuildTools.BuildWindowsBatch -logFile Builds\unity_build.log
echo $LASTEXITCODE   # 0 = başarılı
```
Sadece doğrulama: `-executeMethod BelowTheCity.EditorTools.BuildTools.ValidateBatch`

> Bu komutu çalıştırmadan önce Unity Editor'ü kapat. Aynı proje iki kez açılamaz.

## C. Profiler kanıtı (rubrik 10b)
1. Build Settings'te **Development Build** ve **Autoconnect Profiler** seçeneklerini işaretle. Menüdeki build bunları kapalı tutar; ölçüm için Unity'nin `File → Build Profiles` penceresini kullan.
2. Build'i aç. `Window → Analysis → Profiler` sekmesinde oyuncu otomatik bağlanır.
3. Şu üç sahnede 30'ar saniye oyna ve her birinde **F10** ile ölçüm al:
   - İstanbul'da araçla Karaköy
   - Metroda Sentinel kovalamacası
   - District Zero meydanı
4. Kanıt olarak şunları sakla:
   - Profiler CPU zaman çizelgesinin ekran görüntüsü
   - F10 ile oluşan `benchmark_*.csv` dosyaları. Tam yol `Player.log` içinde `[BTC] Benchmark` satırında yazar; klasör genelde `AppData\LocalLow\BelowTheCity Team\...`.
   - Ölçüm sonuçlarını `Docs/TEST_REPORT.md` içindeki "Performans ölçümleri" tablosuna yaz.

### Hedefler
| Ölçüt | Hedef (Yüksek, 1080p) | Düşerse |
|---|---|---|
| Ortalama FPS | ≥ 60 | Kaliteyi Orta'ya al. Sorun devam ederse `ScenePolish.LightBudget` ve gölge mesafesini kontrol et. |
| %1 düşük FPS | ≥ 40 | Profiler'da GC Alloc sütununa bak. Kodda kare başına bellek ayırma olmamalı (`tools/compilecheck/audit/PerfLint.cs` kontrol ediyor). |
| Batches | < 1.500 | Static batching açık olmalı (Player Settings). SRP Batcher kurulumda açılıyor. |

## D. Sık sorunlar
| Belirti | Çözüm |
|---|---|
| "URP asset assigned" hatası | `Project Settings → Graphics → Default Render Pipeline` alanına `PC_RPAsset` sürükle. |
| "TextMeshPro essentials" hatası | `Window → TextMeshPro → Import TMP Essential Resources` |
| Build'de ses yok | `Validate Project` "Audio library" kontrolünü geçmeli. Geçmiyorsa Full Setup'ı tekrar çalıştır. |
| Pembe malzemeler | URP aktif değil. Graphics ayarına bak. |
| Build'de NPC'ler yürümüyor | Validate'te NavMesh uyarısı varsa ilgili sahneyi `Part 2 → Rebuild ...` ile yeniden kur. |
