# PART 3 — Kurulum (basit adımlar)

> Bu kod Unity'de henüz derlenmedi. Unity dışında sözdizimi kontrolünden geçti (bkz. `TEST_REPORT.md`). Console'da kırmızı hata görürsen ekran görüntüsünü gönder.

## 1. Dosyaları değiştir
1. Unity'yi kapat.
2. ZIP'i çıkar. İçindeki `BelowTheCity\Assets\_BelowTheCity` klasörünü kopyala.
3. `C:\projeler\EG6-Istanbul\Assets\` içine yapıştır ve **"Hedefteki dosyaları değiştir"** seçeneğini seç.
   - Doğru yer: `C:\projeler\EG6-Istanbul\Assets\_BelowTheCity\Scripts\...`
   - Yanlış yer: `Assets\BelowTheCity\Assets\_BelowTheCity` (iç içe klasör olmamalı).
4. (İsteğe bağlı) `Docs`, `README.md` ve `PROGRESS.md` dosyalarını proje köküne kopyala.

## 2. Projeyi aç
Unity Hub'dan projeyi aç ve derleme bitene kadar bekle.

## 3. Kurulumu çalıştır
Üst menü: **Below The City → Run Full Setup (Part 1 + 2 + 3)** → **Build**.
- 2 yeni görev, Mender robotu, enerji hücresi ve yeni materyaller oluşturulur.
- Dört sahne yeniden kurulur: `BTC_MainMenu`, `BTC_Istanbul`, `BTC_Metro` ve yeni **`BTC_DistrictZero`**.
- Build Settings'e dört sahne eklenir.

Kurulum bittiğinde Console'da `[BTC Setup] BTC_DistrictZero built.` ve `PART 1 + 2 + 3 setup complete.` yazmalı.

Yalnızca yeraltı sahnesini yeniden kurmak için: **Below The City → Part 3 → Rebuild District Zero Scene**.

## 4. Hızlı test (görevleri baştan oynamadan)
1. `BTC_DistrictZero` sahnesini aç ve **Play**'e bas.
2. Önce **Game penceresine bir kez tıkla**. Bunu yapmazsan klavye çalışmaz.
3. Görev 4 o anda aktif değilse hedefler ilerlemez. Mekanikleri yine de deneyebilirsin. Tam akış için `BTC_MainMenu` → **Yeni Oyun** ile başla.

## 5. District Zero'da ne yapılır?
| Yer | Ne yap | Tuş |
|---|---|---|
| Varış salonu | Uyuyan robot **Mender M-7**'ye git ve uyandır. Sonra tekrar E'ye basınca "bekle / takip et" arasında geçer. | E |
| Meydan, sol | Rafta **enerji hücresi** var. Al, batı köprüsüne taşı. | E (al), Sol tık (fırlat) |
| Meydan, batı kenarı | **KÖPRÜ** kolunu çek; köprü uçurumun üstüne uzanır. | E |
| Batı adası | Hücreyi düğümün yuvasına koy (E) ya da yuvaya fırlat. **node_A** onarılır. | E |
| Doğu adası | Mender seni takip ederken arızalı düğümü (kıvılcımlı) kendisi onarır. İki Sentinel devriye gezer, görünme. | — |
| Kuzey asansörü | Platform kendiliğinden iner ve kalkar. Üst katta konsolu kullan: **node_C**. | E |
| Çekirdek | 3 hat onarılınca bariyer kalkar. Konsoldan çekirdeği uyandır. | E |
| Yüzey asansörü | Meydanın sağındaki asansör seni İstanbul'a çıkarır. Havai fişekler patlar ve kazanırsın. | — |

**Dikkat:**
- İki hat onarılınca güvenlik yeniden açılır ve çekirdeğin yanındaki 2 Sentinel devriyeye başlar.
- Uçuruma düşersen son kontrol noktasından devam edersin.
- Mender'in pili azalınca şarj istasyonuna döner.

## 6. Yüzeyde ne değişir? (Dual World)
- **Teslimattan sonra:** İstanbul karanlığa gömülür. Sokak lambaları ve neonlar söner, tramvay durur, vatandaşlar elektrik kesintisinden konuşur.
- **3 hat onarılınca:** elektrik geri gelir.
- **Çekirdek uyanınca:** Boğaz'da havai fişekler patlar ve festival ışıkları yanar. Vatandaşların cümleleri değişir.

## 7. Işık (isteğe bağlı)
`BTC_DistrictZero` açıkken: Window → Rendering → Lighting → **Generate Lighting**.
