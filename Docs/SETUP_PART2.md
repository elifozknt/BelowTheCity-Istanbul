# PART 2 — Kurulum (basit adımlar)

> Bu kod Unity'de henüz derlenmedi. Unity dışında sözdizimi kontrolünden geçti (bkz. TEST_REPORT.md). İlk açılışta Console'da kırmızı hata görürsen ekran görüntüsünü gönder.

## 1. Dosyaları değiştir
1. Unity'yi kapat.
2. ZIP'i çıkar. İçindeki `BelowTheCity\Assets\_BelowTheCity` klasörünü kopyala.
3. `C:\Projeler\BelowTheCity\Assets\` içine yapıştır → **"Hedefteki dosyaları değiştir"** de.
4. (İsteğe bağlı) `Docs`, `README.md`, `PROGRESS.md` dosyalarını da proje köküne kopyala.

## 2. Projeyi aç
Unity Hub → projen. Derleme bitene kadar bekle (sağ altta dönen simge).
**AI Navigation** paketi yüklü olmalı (sende yüklü). Değilse: Window → Package Manager → Unity Registry → AI Navigation → Install.

## 3. Kurulumu yeniden çalıştır
Üst menü: **Below The City → Run Full Setup (Part 1 + 2)** → **Build**.
Bu komut şunları yapar:
- Yeni katmanlar: `MinimapIcon`, `MapHidden`
- 3 görev, AI profilleri, NPC prefab'leri
- İstanbul ve Metro için NavMesh bake (otomatik)
- `BTC_MainMenu`, `BTC_Istanbul` ve **`BTC_Metro`** sahnelerini yeniden kurar

Birkaç dakika sürebilir. Bitince Console'da `[BTC Setup] PART 1 + 2 setup complete.` yazmalı.

## 4. Işık (isteğe bağlı ama güzel)
Hem `BTC_Istanbul` hem `BTC_Metro` için: Window → Rendering → Lighting → **Generate Lighting**.

## 5. Oyna
`BTC_MainMenu` → Play → **Yeni Oyun**. Garajda başlarsın; telefon mesajı ilk görevi verir.

## Touchpad ile kamera
- Touchpad'de parmağını kaydırmak fare gibi kamerayı döndürür.
- **Ok tuşları** da kamerayı döndürür. WASD'ye basarken touchpad çalışmıyorsa bunu kullan.
- **İki parmakla kaydırma** kamerayı yaklaştırır/uzaklaştırır.
- **Kamera otomatik takip** (Ayarlar'da açık/kapalı): Yürürken kameraya dokunmazsan kamera yavaşça arkana döner.
- Windows "yazarken touchpad'i kapat" özelliği WASD'ye basarken touchpad'i durduruyor olabilir:
  **Ayarlar → Bluetooth ve cihazlar → Dokunmatik yüzey → Dokunmatik yüzey hassasiyeti → "En hassas"**. Çoğu dizüstünde bu seçenek yazarken gecikmeyi kaldırır.
- Ayarlar menüsündeki **Fare Hassasiyeti** touchpad için de geçerli.
