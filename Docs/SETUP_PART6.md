# PART 6 — Hocanın karakteri, lüks araçlar, kaza hasarı, Boğaz köprüsü, gerçekçi binalar

![Lüks araçlar](images/cars_preview.jpg)
*Lüks sedan (siyah), lüks VIP minibüs (inci beyazı, teslimat aracı) ve sedan taksi. Blender'da Cycles ile render edildi. Modeller FBX'ten geri okunarak çizildi, yani dışa aktarma da bu görüntüyle denetlendi.*

![Köprü yerleşimi](images/bridge_layout.jpg)
*Köprünün yerleşim denetimi: rampa, kuleler, LED halatlar, askılar ve ayaklar oyundaki ölçülerle çizildi. Oyundaki ışık ve malzemeler bundan daha zengin.*

![Cephe dokuları](images/facades_preview.jpg)
*Yeni bina cepheleri. Solda renk dokusu, sağda gece yanan pencereler. Sıralama yukarıdan aşağı: tarihi Beyoğlu, tuğla, apartman, ofis camı.*

## Ne değişti?
| İstek | Yapılan |
|---|---|
| **Hocaya tıpatıp benzeyen karakter** | Hazır ücretsiz paketlerde belirli bir kişinin yüzü yoktur. O yüzden **fotoğraftan avatar** hattı kuruldu: MetaPerson Creator hocanın fotoğrafından yüzü çıkarır. Oyun, `Art/Characters/Teacher` klasörüne koyduğun FBX'i **otomatik** olarak oyuncu ve sürücü yapar. Adımlar aşağıda. |
| **Lüks arabalar** | 3 özgün araç modeli sıfırdan üretildi (`tools/gen_cars_blender.py`). Her birinde parlak vernikli boya (URP Complex Lit), krom, LED far şeridi ve arka stop şeridi, neon alt aydınlatma, 21" jantlar, iç döşeme ve iki LOD var. **Siyah sedan** Karaköy sahil yolunda duruyor ve serbestçe sürülebiliyor. Teslimat aracı ve taksi de lüks modele geçti. Park etmiş 11 lüks araç fiziğe bağlı, çarpınca itiliyor ve eziliyor. |
| **Ters dönünce kalıyor** | `VehicleFlipRecovery`: araç devrilip yaklaşık 2,5 saniye neredeyse durursa kendi kendine tekerleklerinin üstüne döner. İstersen **R** tuşuna (gamepad'de D-pad ↓) basarak hemen düzeltebilirsin. Ekranda ipucu çıkar. Ağırlık merkezi de düşürüldü, araç artık daha zor devriliyor. |
| **Hasar + çarpma sesi** | `VehicleDamage`: çarpma hızına göre gövde temas noktasından **içeri göçer**, kıvılcım saçılır. Sert önden darbede o taraftaki **far kırılır**: ışık söner ve cam sesi duyulur. Hasar arttıkça motordan **duman** çıkar ve araç biraz güç kaybeder. Yeni sesler: 3 ağır kaza, 2 hafif sürtme, cam kırılması. Hafif çarpmada küçük, sertte büyük ses çalar. |
| **Köprüye gidebilelim** | Karaköy promenadının doğu ucundan (**x = 90**) Asya yakasına giden **sürülebilir asma köprü** eklendi. Ölçüler: 14 m yükseklikte yol, 75 m kuleler, renk değiştiren LED halatlar, aydınlatma direkleri, korkuluklar ve görünmez güvenlik duvarları. Karşıda küçük bir **Üsküdar** semti var: seyir terası, aydınlatılmış minareli cami, sokaklar ve binalar. Araç ya da oyuncu suya düşerse en yakın kıyıya geri konur. |
| **İstanbul manzarası** | Boğaz genişledi. Denizde ışıklı bir **ada kulesi** ve ufukta cami siluetleri var. Sis inceltildi, köprü ve karşı kıyı uzaktan görünüyor. Vapur köprünün altından geçiyor. |
| **Binalar daha gerçekçi** | Kutu binalar ve şerit pencereler yerine, kat hizasında **gerçek cephe dokuları** var: pencere, söve, kepenk, korniş, balkon, klima. Geceleri pencerelerin bir kısmı yanar. Ayrıca zemin katta ışıklı **vitrinler**, tarihi binalarda **cumba**, çatılarda su deposu, anten ve çanak var. |
| **Neon havası** | Neon korundu ve artırıldı: modern kulelerde neon LED taç ve köşe şeritleri, çatı tabelaları, köprü LED gösterisi ve araçların altında neon ışık var. Elektrik kesintisinde pencereler ve vitrinler de kararıyor. |

## Kurulum (adım adım)
1. **Unity'yi kapat.**
2. ZIP'teki `Assets\_BelowTheCity` klasörünü `C:\projeler\EG6-Istanbul\Assets\` içine kopyala. **"Hedefteki dosyaları değiştir"** seçeneğini seç.
   - Yeni dosyalar şunlar:
     - `Art\Vehicles` (3 araç modeli)
     - `Art\Textures\T_Facade*` (12 cephe dokusu)
     - `Audio\SFX\car_*.wav` ve `glass_break.wav`
3. Unity'yi aç ve içe aktarmanın bitmesini bekle.
4. **Below The City → Run Full Setup (All Parts)** → **Build**.
5. **Below The City → Build → Validate Project** → 0 error olmalı.
6. `BTC_Istanbul` sahnesini aç ve **Play**'e bas.
   - Garajdan çıkınca sahile in. Siyah sedan sahil yolunda bekliyor (**F** ile bin).
   - Sahil yolunda doğuya git. Köprü rampası **"ÜSKÜDAR • ASYA"** tabelasının altından başlıyor.

## Hocanın karakteri — adım adım
> Hoca fotoğrafının kullanılmasına izin verdi. Avatarı ve fotoğrafları **sadece bu proje için** kullan.

### A) Fotoğraf (2 dk)
- Hocanın **önden**, iyi ışıkta, gözlüksüz, nötr yüz ifadeli, net bir fotoğrafını kullan. Saç ve kulaklar görünür olmalı.

### B) MetaPerson Creator ile avatar (10 dk, ilk avatar ücretsiz)
1. Tarayıcıda **MetaPerson Creator**'ı aç (avatarsdk.com → *Create avatar*) ve e-postayla giriş yap.
2. **Create from selfie / photo** → fotoğrafı yükle. Yaklaşık 1 dakikada tam boy avatar oluşur.
3. Benzerliği artırmak için aşağıdaki ayarları yap:
   - **Face**: yüz, burun ve çene kaydırıcıları;
   - **Hair**: saç modeli ve rengi;
   - **Outfit**: siyah ceket, beyaz tişört, koyu pantolon, beyaz spor ayakkabı (konsept fotoğraftaki gibi).
4. **Export** → biçim **FBX** → varsayılan ayarlar (ücretsiz dışa aktarma bunlarla yapılıyor). İndirdiğin ZIP'i aç.

### C) Unity'ye koy
1. Unity'de **Below The City → Part 6 → 1 - Create Teacher Folders** menüsünü çalıştır. İki klasör açılır:
   - `Assets/_BelowTheCity/Art/Characters/Teacher/`
   - `Assets/_BelowTheCity/Art/Animations/Mixamo/`
2. MetaPerson ZIP'inden çıkan **her şeyi** `Teacher` klasörüne kopyala: `.fbx` ve doku klasörü.

### D) Mixamo animasyonları (10 dk, ücretsiz Adobe hesabı)
1. **mixamo.com** → giriş yap. Varsayılan karakter (Y Bot) yeterli, çünkü animasyonlar Humanoid olarak hocaya aktarılıyor.
2. Aşağıdaki animasyonları ara. **Download** penceresinde şu ayarları seç:
   - Format **FBX for Unity (.fbx)**
   - Skin **Without Skin**
   - Yürüme ve koşmada **In Place** kutusunu işaretle.

   | Ara | Dosya adında geçmesi gereken | Zorunlu mu? |
   |---|---|---|
   | Idle | `idle` | ✔ |
   | Walking | `walk` | ✔ |
   | Running | `run` | ✔ |
   | Jump | `jump` | isteğe bağlı |
   | Driving | `driv` (direksiyon tutan oturma pozu) | isteğe bağlı, önerilir |
   | Texting | `text` | isteğe bağlı |
   | Victory / Cheering | `cheer` veya `victory` | isteğe bağlı |
3. İndirdiğin dosyaları `Art/Animations/Mixamo/` klasörüne koy.
4. **Below The City → Part 6 → 2 - Check Teacher Files**. Pencerede zorunlu üçünün yanında ✔ görmelisin.
5. **Below The City → Run Full Setup (All Parts)**. Kurulum şunları kendisi yapar:
   - Humanoid rig ve avatar;
   - saç ve kirpiklerde alfa kesme;
   - `AC_Teacher` animatörü;
   - oyuncu ve sürücü olarak yerleştirme.

   Console'da `[BTC Setup] Teacher character: ...` satırını görürsün. Dosyalar eksikse oyun Rocketbox kuryesiyle çalışmaya devam eder.

### Hoca için ince ayar
| Belirti | Çözüm |
|---|---|
| Kırmızı kart askısı ve gözlük yanlış yerde | **Below The City → Part 6 → Teacher Accessories** ile kapat (✔ kalkar) ve Full Setup'ı tekrar çalıştır. |
| Araçta havada ya da gömülü | `Player → DriverModeSwitcher → Seated Visual Offset` Y değerini ±0,05 değiştir. |
| Saç saydam ya da kutu gibi | `M_Teacher_<saç>` malzemesinde **Alpha Clipping** açık ve **Render Face = Both** olmalı. Kurulum bunları ayarlar. Ayar tutmadıysa modelin Inspector → **Materials → Extract Materials** ile çıkar. |
| Karakter T-poz duruyor | Mixamo dosyalarında **Rig = Humanoid** olmalı (kurulum yapar). `Check Teacher Files` penceresinde 3 zorunlu klip ✔ olmalı. |
| Boyu çok farklı | Kurulum, boyu 1,3–2,3 m dışında kalan modelleri 1,78 m'ye ölçekler. Farklı bir boy istersen `Player/Visual/Teacher` → Scale değerini değiştir. |

## Kontroller (yeni)
| Tuş | İş |
|---|---|
| **R** / D-pad ↓ | Devrilen ya da sıkışan aracı düzelt |
| **H** | Korna |

## Sorun olursa
| Belirti | Çözüm |
|---|---|
| Araçlar hâlâ kutu | Console'da `Luxury vehicle models missing` uyarısı varsa `Art/Vehicles/*.fbx` dosyaları kopyalanmamıştır. Kopyala ve Full Setup'ı tekrar çalıştır. |
| Araç modeli yan ya da ters duruyor | `Car_LuxSedan.fbx` → Inspector → **Model** → *Bake Axis Conversion* kutusunu işaretle → Apply → Full Setup. |
| Binalarda pencere yok, eski şeritler var | `Art/Textures/T_FacadeHistoric_A.png` ve diğer cephe dosyaları eksik. Kopyala ve Full Setup'ı tekrar çalıştır. |
| Köprüde FPS düşüyor | Ayarlar → Grafik kalitesi **Orta**. LOD sistemi uzaktaki araçları zaten basitleştiriyor. |
| Göçükler görünmüyor | `Car_LuxSedan.fbx` → Inspector → **Read/Write** açık olmalı (kurulum açar). |

## Teknik notlar
- **Araçlar**:
  - LOD0 sedan yaklaşık 17 bin, minibüs 18 bin, tekerlek 2 bin üçgen; LOD1 bunların yaklaşık beşte biri.
  - `LODGroup` eşikleri %14 (LOD0 → LOD1) ve %1,2 (gizle).
  - Çarpışma için görünmez kutular kullanılıyor. Tekerlek yarıçapı 0,40 m.
- **Hasar**:
  - Sadece kaza anında `Mesh.vertices` güncellenir, normaller yeniden hesaplanır.
  - Her aracın kendi mesh kopyası var, asıl asset bozulmaz.
  - Göçük, sert kenarda ayrılmış köşe noktaları **konuma göre** gürültüyle iter, böylece yüzeyde çatlak açılmaz. Bu davranış testle doğrulandı.
- **Köprü**: rampa eğimi en fazla %13. `BridgeGeometry` testi her 0,5 m'de eğimi kontrol ediyor.
- **Testler**: 69/69 EditMode testi geçiyor (14'ü yeni). Unity API kullanımı Unity'nin gerçek kaynaklarıyla karşılaştırıldı.
- **Lisanslar**:
  - Araçlar, cepheler ve sesler projede üretildi (CC0).
  - Hoca avatarı, kullanıcının MetaPerson Creator ile kendi ürettiği içeriktir. Avatar SDK kullanım koşulları geçerlidir ve hocanın onayı var. ZIP'e konmadı.
  - Mixamo animasyonları Adobe'nin Mixamo koşullarıyla kullanılır.
