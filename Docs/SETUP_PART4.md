# PART 4 — Kurulum (basit adımlar)

> Kod Unity dışında gerçek derleyiciyle derlendi ve 43 test geçti (bkz. `TEST_REPORT.md`). Yine de Unity'de ilk açılışta Console'a bak. Kırmızı hata varsa ekran görüntüsünü gönder.

## 1. Dosyaları değiştir
1. Unity'yi kapat.
2. ZIP'i çıkar. İçindeki `BelowTheCity\Assets\_BelowTheCity` klasörünü kopyala.
3. `C:\projeler\EG6-Istanbul\Assets\` içine yapıştır ve **"Hedefteki dosyaları değiştir"** de.
   - Yeni klasörler: `Art\Textures` (dokular) ve `Audio\Music`, `Audio\Ambience`, `Audio\SFX` (sesler).
4. `Docs`, `tools`, `README.md` ve `PROGRESS.md` dosyalarını `C:\projeler\EG6-Istanbul\` köküne kopyala. Teslim için gerekli.

## 2. Projeyi aç
Unity Hub'dan projeyi aç. İlk açılışta 22 doku ve 43 ses dosyası içe aktarılır. Bu birkaç dakika sürebilir.

## 3. Kurulumu çalıştır
**Below The City → Run Full Setup (All Parts)** → **Build**
- Dokular malzemelere bağlanır. Normal map'ler otomatik "Normal map" olarak işaretlenir.
- Ses kütüphanesi `Resources/BTC_AudioLibrary` oluşur. Müzikler akış (streaming), efektler mono olarak ayarlanır.
- URP ayarları yapılır: SRP Batcher, gölge 110 m.
- 4 sahne yeniden kurulur: müzik, ambiyans, kamera sarsıntısı ve su animasyonu eklenir.

Bitince Console'da `Full setup (PART 1-4) complete` yazmalı.

## 4. Projeyi doğrula
**Below The City → Build → Validate Project**
- `0 errors` görmelisin.
- `warn` satırları build'i durdurmaz. Örnek: NavMesh bake edilmediyse uyarı verir.

## 5. Işık (önerilir)
Her oyun sahnesi için `Window → Rendering → Lighting → Generate Lighting`. İstanbul birkaç dakika sürebilir.

## 6. Oyna ve dene
`BTC_MainMenu` → Play → **Yeni Oyun**. Oyun penceresine bir kez tıkla.

| Tuş | Yeni |
|---|---|
| **F2** | FPS / draw call göstergesi |
| **F10** | 30 saniyelik performans ölçümü. Sonuç ekranda görünür, CSV dosyası kaydedilir. |
| Ayarlar | Grafik kalitesi (Düşük/Orta/Yüksek), Kamera Sarsıntısı, FPS göstergesi |

CSV dosyasının tam yolu Console'a yazılır (build'de `Player.log` dosyasına). Genellikle `C:\Users\<adın>\AppData\LocalLow\BelowTheCity Team\...` altındadır.

## 7. Build al
Ayrıntılı anlatım: `Docs/BUILD.md`. Kısaca:
1. **Below The City → Build → Windows (64-bit)**
2. Bitince `Builds\Windows\` klasörü açılır. `BelowTheCity.exe` dosyasını çalıştır.
3. Aynı klasördeki `build_report.txt` dosyası teslim kanıtın olur.
