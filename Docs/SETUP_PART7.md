# PART 7 — Gerçek İstanbul haritası (OpenStreetMap)

## Ne değişti?
`BTC_Istanbul` artık istenirse **gerçek İstanbul haritasından** kuruluyor. Veri, OpenStreetMap'ten indirdiğin `.osm` dosyasından geliyor.

| Ne | Nasıl |
|---|---|
| **Gerçek sokaklar** | Her sokak gerçek yerinde ve gerçek genişlikte. Ana caddelerde şerit çizgisi var. İstiklal gibi yaya yolları Arnavut kaldırımı. Tramvay rayları da gerçek hatta. |
| **Gerçek binalar** | Her bina gerçek tabanı ve OSM'deki kat sayısıyla yükseliyor. Galata çevresinde tarihi cepheler, uzakta apartman cepheleri, yüksek binalarda cam kule kullanılıyor. Sokağa bakan zemin katlarda ışıklı vitrinler var. Yüksek binaların bir kısmında neon taç ve neon tabelalar bulunuyor. |
| **Gerçek kıyı ve Boğaz** | Deniz, OSM kıyı çizgisinden hesaplanıyor: Haliç, Boğaz ve Marmara. Kıyılarda taş rıhtım duvarları var. |
| **Tepeler** | İstanbul kıyıdan yukarı tırmanıyor: Karaköy deniz seviyesinde, Galata ~35 m, Taksim ~60–75 m. Sokaklar ve binalar bu yamaca oturuyor. |
| **Köprüler** | Denizi geçen her köprü yükseltilmiş, sürülebilir bir yol olarak çiziliyor. Galata Köprüsü suyun ~7 m üstünde. 15 Temmuz Şehitler Köprüsü dosyadaysa kuleleri, LED halatları ve askılarıyla kuruluyor. Halatların rengi sürekli değişiyor. |
| **Camiler** | Haritadaki camiler gerçek yerlerinde. Büyükleri kubbe ve minareleriyle model olarak kuruluyor (yakındaki 30 cami); küçüklerin üstüne kubbe ekleniyor. |
| **Kız Kulesi** | Gerçek yerinde, ışıklı. |
| **Parklar ve ağaçlar** | Parklar çimenli; OSM'deki ağaçlar ve park içleri ağaçlandırılıyor. |
| **Sokak lambaları** | Ana caddeler boyunca diziliyor; yakındakiler gerçekten ışık veriyor. |
| **Tramvay ve vapur** | Nostaljik tramvay haritadaki en uzun tramvay hattında gidip geliyor (T1: Kabataş–Karaköy–Galata Köprüsü–Eminönü). Vapur Karaköy ile Üsküdar arasında. |
| **Görevler** | Garaj, Karaköy İskelesi, Galata meydanı + kulesi ve Taksim meydanı + metro **gerçek yerlerine** taşınıyor, denize doğru döndürülüyor. Görev noktaları, kontrol noktaları, doğma noktaları, Kemal Usta ve sinyaller de onlarla birlikte gidiyor, yani 5 bölümün hepsi gerçek haritada oynanıyor. |

Dosya yoksa ya da **Gerçek haritayı kullan** kapalıysa eski el yapımı harita (PART 1–6) aynen kuruluyor.

## Kurulum (adım adım)
1. Unity'yi kapat. ZIP'teki `Assets\_BelowTheCity` klasörünü `C:\projeler\EG6-Istanbul\Assets\` içine kopyala ve **"Hedefteki dosyaları değiştir"** de.
   > Başka bir sohbetten aldığın "PART 7 / OsmMapSettings" dosyaları projende varsa önce onları sil. Aynı işi yapan iki kod derleme hatası verir. Bu ZIP onların yerine geçer.
2. Unity'yi aç ve derlemenin bitmesini bekle.
3. **Below The City → Gerçek Harita (PART 7) → 1 - Harita klasörünü ve ayarları oluştur**
4. **Below The City → Gerçek Harita (PART 7) → 2 - OSM haritasını indir (tarayıcı)**
   - Tarayıcı `map` adlı bir dosya indirir. Bu 1–3 dakika sürer ve dosya 100–250 MB olur.
   - Dosyanın adını **`istanbul.osm`** yap ve `Assets\_BelowTheCity\Map\` klasörüne koy.
   - Hata verirse ya da çok uzun sürerse küçük alanı dene. Bağlantı `Map\HARITA_BURAYA.txt` dosyasında; bu alanda 15 Temmuz Köprüsü ve Sultanahmet yok.
5. **3 - OSM dosyasını kontrol et**: sokak, bina ve köprü sayılarını, denizin yüzdesini gösterir. `Map/Generated/map_preview.png` adında bir **kuşbakışı önizleme** de çizer:
   - mavi = deniz
   - sarı = kıyı
   - beyaz = sokaklar
   - gri = binalar
   - kırmızı nokta = görev yerleri

   **Deniz %0 ya da %90'ın üstündeyse** dur ve bana yaz.
6. **4 - İstanbul sahnesini gerçek haritayla kur** komutunu çalıştır. Büyük alanda 3–10 dakika sürebilir. Bitince Console'da bir özet ve `Map/Generated/import_report.txt` olur.
7. Lighting penceresinden ışığı yeniden hesapla (**Generate Lighting**) ve **Play**'e bas.

Sonraki **Run Full Setup** çalıştırmaları gerçek haritayı otomatik kullanır.

## Ayarlar (`Assets/_BelowTheCity/Map/RealMapSettings.asset`)
| Ayar | Varsayılan | Ne işe yarar |
|---|---|---|
| Scale | 1 | 1 = gerçek mesafeler. 0,6 yaparsan her şey %60'a iner, sürüşler kısalır. |
| Hills / Max Hill Height | açık / 70 m | Tepeleri kapatmak ya da yumuşatmak için. |
| Max Buildings / Building Radius | 30000 / 5 km | **Oyun yavaşsa ilk bunları düşür** (örneğin 12000 / 2500 m). |
| Max Trees, Max Street Lamps, Real Lamp Lights | 5000, 2500, 24 | Detay ve ışık sayısı |
| Neon Signs, Full Mosque Models | 70, 30 | Neon tabela ve tam modelli cami sayısı |
| Origin Lat/Lon | Karaköy İskelesi | Dünyanın (0,0,0) noktası |
| Water Seeds | boş | Deniz eksik çıkarsa denizde olduğunu bildiğin bir noktanın enlem/boylamını ekle |

## Sorun olursa
| Belirti | Çözüm |
|---|---|
| Menüde "Gerçek Harita (PART 7)" yok | Console'da kırmızı derleme hatası vardır; ilk satırı bana gönder. |
| Deniz yok, her yer kara | Dosyada kıyı çizgisi yok. Alan çok küçük ya da indirme yarım kalmış olabilir; tekrar indir. |
| Deniz karaya taşmış | `import_report.txt` dosyasını ve `map_preview.png` önizlemesini bana gönder. Gerekirse Water Seeds ayarıyla düzeltiriz. |
| Oyun yavaş | Max Buildings → 12000, Building Radius → 2500, Max Trees → 2000. Sonra adım 6'yı tekrarla. |
| Eski haritaya dönmek | **Gerçek haritayı kullan (açık - kapalı)** → adım 6 |

## Teknik notlar
- **Okuma:** `OsmData` dosyayı satır satır okur (`XmlReader`), bu yüzden 250 MB'lık dosya da sorun olmaz.
- **Projeksiyon:** WGS84 yerel teğet düzlem. Karaköy→Galata Kulesi 460 m ve Karaköy→Taksim 1,83 km mesafeleri testle doğrulandı.
- **Deniz:**
  - Kıyı çizgileri 2 m'lik ızgaraya, çapraz sızıntı yapmayacak şekilde çizilir.
  - Deniz, bilinen deniz noktalarından doldurulur: vapur hatlarının ara noktaları ve Boğaz/Haliç/Marmara noktaları.
  - Bina bulunan bir alana taşan dolgu reddedilir.
- **Tepeler:** kıyıya uzaklıktan `h = 70·(1−e^(−d/450))` ile hesaplanır, ardından yumuşatılır. En dik yer %17 (Yüksek Kaldırım gibi).
- **Köprü yüksekliği:** her kara ucundan %6,5 eğimle tırmanır, açıklık yüksekliğinde (64 m / 6 m) düzleşir.
- **Performans:**
  - Geometri 256 m'lik karolarda malzeme başına tek mesh'te birleştirilir.
  - Her karonun bir LODGroup'u var; uzaktaki karolar gizlenir.
  - Mesh'ler `Map/Generated/RealMapMeshes.asset` dosyasında tutulur, sahne dosyası şişmez.
  - NavMesh sadece görev çekirdeğinde (yaklaşık 2,5 × 2,5 km) pişirilir.
- **Lisans:** OpenStreetMap verisi ODbL lisanslı. Credits ekranında "Harita verisi © OpenStreetMap katkıcıları" yazıyor. `.osm` dosyası ZIP'e konmaz, kullanıcı indirir.
