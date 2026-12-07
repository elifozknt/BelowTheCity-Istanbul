# ASSET_CREDITS ve Asset Planı

**Bütçe: 0 TL.** Yalnızca ticari kullanıma uygun ücretsiz assetler kullanılır. Lisansı belirsiz asset **kullanılmaz**.

## A. Şu an projede olan üçüncü taraf assetler
**Yok.** PART 1'deki tüm geometri, materyal, skybox, mesh ve UI proje içinde kodla üretildi. Ayrıntı için `Editor/BTCAssetFactory.cs` ve `SceneCommon.cs`'e bakabilirsin. Fontlar TextMeshPro ile gelen LiberationSans SDF'dir (Unity paketi, SIL OFL).

## B. Kaynak lisans doğrulaması (7 Aralık 2026)
| Kaynak | Lisans | Ticari | Atıf | Doğrulama | Not |
|---|---|---|---|---|---|
| Poly Haven — https://polyhaven.com | CC0 | Evet | Gerekmez | ✅ polyhaven.com/license | Tek kısıt: asset'in yazarı olduğunu iddia etmek veya yeniden lisanslamak yasak. HDRI, doku, model. |
| ambientCG — https://ambientcg.com | CC0 1.0 | Evet | Gerekmez (önerilir) | ✅ docs.ambientcg.com/license | PBR materyaller (asfalt, taş, beton). |
| Quaternius — https://quaternius.com | CC0 | Evet | Gerekmez | 🟡 ikincil kaynaklar | Her paketin içindeki License.txt'yi kontrol et. Low-poly olduğu için yalnızca uzak/dekor ve robot prototiplerinde kullan. |
| Kenney — https://kenney.nl | CC0 | Evet | Gerekmez | 🟡 ikincil kaynak | Prototip, UI ikonları, ses efektleri. Paket içindeki lisans dosyasını kontrol et. |
| Mixamo — https://www.mixamo.com | Adobe şartları | Evet (oyunlarda) | Gerekmez | ✅ helpx.adobe.com Mixamo SSS | **Ham FBX dosyaları ayrıca dağıtılamaz.** Repo private olmalı. |
| Unity Asset Store (ücretsiz) | Standard Unity Asset Store EULA | Evet | — | 🟡 her asset sayfasında | **Rubrik: hazır oyun şablonu/kit YASAK.** Yalnızca tekil modeller/dokular. |
| Sketchfab | Asset başına farklı (CC0 / CC-BY / CC-BY-NC…) | Duruma göre | CC-BY'de zorunlu | ⚠️ asset bazında | Yalnızca **CC0 veya CC-BY**. NC/ND lisanslı asset kullanma. |
| OpenGameArt | Asset başına farklı | Duruma göre | Çoğunda zorunlu | ⚠️ asset bazında | CC-BY-SA alırsan türev eser yükümlülüğünü değerlendir. |
| OpenStreetMap | ODbL | Evet | **Zorunlu** ("© OpenStreetMap contributors") | 🟡 | Yalnızca yol yerleşimi referansı olarak kullan. Veri gömülürse Credits'e ekle. |
| Blender | GPL (araç) | Çıktı senindir | — | — | Özgün modeller (Galata, köprü, metro). |

✅ = resmi sayfa okundu · 🟡 = ikincil kaynakla doğrulandı, indirirken paket lisansını kontrol et · ⚠️ = her asset ayrıca kontrol edilmeli

## C. Placeholder → final değişim planı
| Placeholder (PART 1) | Final hedef | Kaynak önerisi | Part |
|---|---|---|---|
| Kapsül oyuncu | Rigged humanoid + Idle/Walk/Run/Jump | Mixamo | 2 |
| Kutu kamyonet/taksi | Low/mid-poly araç (ayrı tekerlek mesh'leri) | Poly Haven / Quaternius araçlar / Blender | 4 |
| Düz renk asfalt, taş, sıva | 2K PBR doku setleri (ıslak asfalt, kaldırım taşı, sıva, beton) | ambientCG, Poly Haven | 2–4 |
| Procedural skybox | Gün batımı HDRI (pembe/turuncu) | Poly Haven HDRI → *Sunrise/Sunset* kategorisi | 4 |
| Kutu palmiye | Palmiye modeli | Poly Haven modeller / Quaternius nature paketleri | 4 |
| Galata greybox | Özgün Blender modeli (STUDENT_GUIDE §5) | Blender | 4 |
| Kutu bina | Modüler cephe kitleri + pencere atlası | Quaternius/Kenney modüler şehir paketleri + ambientCG dokuları | 4 |
| Ses yok | Müzik, motor döngüsü, şehir ambiyansı, vapur düdüğü, UI | Kenney Audio (CC0), Freesound **yalnızca CC0** | 4 |

> Spesifik asset adlarını burada uydurmuyorum. Bir asset'i seçtiğinde aşağıdaki tabloya **gerçek bağlantısıyla** ekle. Lisans sayfasının ekran görüntüsünü `Docs/licenses/` altına kaydetmek, demoda gelebilecek sorulara karşı en güvenli yol.

## D. Kullanılan assetler (final tablo — doldurulacak)
| Asset | Yazar | Bağlantı | Lisans | Projede yolu | Değişiklik |
|---|---|---|---|---|---|
| — | — | — | — | — | — |
