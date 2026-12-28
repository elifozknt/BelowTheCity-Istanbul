# ASSET_CREDITS ve Asset Planı

**Bütçe: 0 TL.** Yalnızca ticari kullanıma uygun ücretsiz assetler kullanılır. Lisansı belirsiz asset **kullanılmaz**.

## A. Projedeki assetler (final, PART 4)
Üçüncü taraf assetler: MetaPerson ana karakteri, Mixamo animasyonları, **Microsoft Rocketbox (MIT)** karakterleri, LiberationSans yazı tipi ve "Gamsız Hayat" şarkısı (tam liste **D** tablosunda). Geri kalan her asset bu projede üretildi; proje bunları **CC0** olarak yayınlar.

| Asset | Nasıl üretildi | Projede yolu | Lisans |
|---|---|---|---|
| **Ana karakter (kurye)**: model + 10 animasyon | Microsoft Rocketbox Avatar Library — `Male_Adult_04` ve `m_*` animasyonları. https://github.com/microsoft/Microsoft-Rocketbox · Albedo dokusu `tools/recolor_courier.py` ile yeniden renklendirildi (beyaz tişört, siyah kot, beyaz ayakkabı); kart askısı ve güneş gözlüğü kodla eklendi | `Art/Characters/Courier`, `Art/Animations/Rocketbox` | **MIT** (© 2020 Microsoft). Lisans metni klasörlerde: `LICENSE_Microsoft_Rocketbox_MIT.md` |
| Tüm geometri (şehir, metro, District Zero, araçlar, NPC gövdeleri) | Editör kodu (`Editor/*Builder*.cs`, `BTCAssetFactory*.cs`). Küpler dünya ölçülü UV ile (`BoxMeshLibrary`) | sahneler, `Models/Generated` | CC0 (proje) |
| 11 doku seti: albedo, normal, emission | `tools/gen_textures.py`: numpy ile prosedürel gürültü, Voronoi ve tuğla desenleri | `Art/Textures/T_*.png` | CC0 (proje) |
| 4 müzik döngüsü | `tools/gen_audio.py`: Karplus-Strong telli, sentez pad, davul. Hicaz makamı esinli melodi | `Audio/Music/*.ogg` | CC0 (proje) |
| 4 ambiyans döngüsü | `tools/gen_audio.py`: filtrelenmiş gürültü + sentez olaylar | `Audio/Ambience/*.ogg` | CC0 (proje) |
| 35 ses efekti | `tools/gen_audio.py` | `Audio/SFX/*.wav` | CC0 (proje) |
| Skybox, post-process profilleri, materyaller | Editör kodu | `Materials/Generated`, `Settings/Rendering` | CC0 (proje) |
| Font: LiberationSans SDF | TextMeshPro ile gelir | Unity paketi | SIL OFL 1.1 |
| Unity paketleri (URP, Input System, Cinemachine, AI Navigation, TMP) | Unity Package Manager | `Packages/` | Unity Companion License |

İsteğe bağlı iyileştirmede (ör. Mixamo animasyonları veya CC0 modeller) yeni bir asset eklersen, aşağıdaki **D** tablosuna gerçek bağlantısıyla yaz.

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

## D. Kullanılan assetler (final tablo)
| Asset | Yazar | Bağlantı | Lisans | Projede yolu | Değişiklik |
|---|---|---|---|---|---|
| Ana karakter "Ahmet Hoca" (model + dokular) | Avatar SDK — MetaPerson Creator | https://metaperson.avatarsdk.com | MetaPerson Creator kullanım şartları (ücretsiz export: ticari olmayan kullanım — okul projesi) | `Art/Characters/Teacher` | Humanoid rig, ölçek/yön düzeltmesi kodla |
| Idle, Walking, Running animasyonları | Adobe Mixamo | https://www.mixamo.com | Adobe Mixamo şartları (oyunda kullanım serbest, ham FBX ayrıca dağıtılmaz) | `Art/Animations/Mixamo` | Humanoid içe aktarma, kök hareketi poza gömüldü |
| Male_Adult_04 + 10 animasyon (yedek karakter) | Microsoft (Rocketbox) | https://github.com/microsoft/Microsoft-Rocketbox | MIT | `Art/Characters/Courier`, `Art/Animations/Rocketbox` | Renk düzenlemesi, aksesuar, Generic rig içe aktarma |
| Lüks sedan, VIP minibüs, 21" tekerlek (LOD0/LOD1) | Bu proje | `tools/gen_cars_blender.py` | CC0 (projede üretildi) | `Art/Vehicles` | — |
| Sokak modelleri: simit arabası, çay masası, olta takımı, kediler, martı, manav tezgâhı, ses kayıt cihazı, sarnıç mührü | Bu proje | `ArtSource/` (Blender) | CC0 (projede üretildi) | `Models/Props` | — |
| Palmiye, ağaç, balkon, apartman girişi, otobüs durağı, dört sembol taşı | Bu proje | `tools/gen_props2.py` | CC0 (projede üretildi) | `Models/Props` | — |
| Açık tekerlekli yarış arabası, tekerleği, sarı-kırmızı atkı | Bu proje | `tools/gen_race_models.py` | CC0 (projede üretildi; takım, sponsor veya kulüp işareti yok) | `Models/Props` | — |
| Ejderha uçuş müziği, yarış motoru sesi | Bu proje | `tools/gen_race_audio.py` | CC0 (projede bestelendi ve üretildi) | `Audio/Music/music_dragon.ogg`, `Audio/SFX/f1_engine_loop.wav` | — |
| Taksim ejderhası, nostaljik tramvay, telefon kulübesi, jeneratör, batarya, vana, ışık halkası | Bu proje | `tools/gen_story_models.py` | CC0 (projede üretildi) | `Models/Props` | — |
| Telefon, jeneratör, ejderha, tramvay ve karartma sesleri | Bu proje | `tools/gen_story_audio.py` | CC0 (projede üretildi) | `Audio/SFX/story_*` | — |
| Modern cephe dokuları ve sekiz dükkân vitrini | Bu proje | `tools/gen_modern_facades.py`, `tools/gen_shop_windows.py` | CC0 (projede üretildi) | `Art/Textures/T_FacadeModern*`, `T_FacadeCurtain*`, `T_ShopWindows_E.png` | — |
| Bina cephe dokuları (4 stil, albedo/normal/emission) | Bu proje | `tools/gen_facades.py` | CC0 (projede üretildi) | `Art/Textures/T_Facade*` | — |
| Kaza, sürtme ve cam sesleri | Bu proje | `tools/gen_audio.py` | CC0 (projede üretildi) | `Audio/SFX/car_*`, `glass_break` | — |
| Hoca avatarı (isteğe bağlı, ZIP'te yok) | Kullanıcı, MetaPerson Creator ile | https://avatarsdk.com | Avatar SDK kullanım koşulları; kişinin onayıyla | `Art/Characters/Teacher` | Humanoid içe aktarma, saç malzemesi |
| Hoca animasyonları (isteğe bağlı, ZIP'te yok) | Adobe Mixamo | https://www.mixamo.com | Mixamo koşulları (oyunlarda telifsiz kullanım) | `Art/Animations/Mixamo` | Humanoid, kök hareketi poza gömülü |
| İstanbul harita verisi (sokaklar, bina tabanları, kıyı, köprüler, ağaçlar) | OpenStreetMap katkıcıları | https://www.openstreetmap.org/copyright | ODbL 1.0 — oyunda ve Credits ekranında "© OpenStreetMap katkıcıları" yazılır | **Teslim edilen oyunda kullanılmadı** (harita el yapımı). İsteğe bağlı: `Map/istanbul.osm` | Projeksiyon, araziye oturtma, cephe malzemeleri |
| Çim dokusu (arazi) | Bu proje | `tools/gen_grass.py` | CC0 (projede üretildi) | `Art/Textures/T_Grass_*` | — |
| Ejderha uçuşundaki şarkı: "Gamsız Hayat", Candan Erçetin | Öğrencinin kendi dosyası | — | **Tüm hakları sahiplerinindir, CC0 değildir.** Yalnız ders teslimi için | Depoda yoktur. Teslim edilen klasörde `Muzik/ejderha.mp3`, videoda ejderha sahnelerinde toplam yaklaşık 13 sn | Kesildi (0:52'den başlar), sesi 3 dB kısıldı |
| Videonun fragman müziği | Bu proje | FluidSynth + Fluid (R3) GM soundfont, MIT lisansı | Özgün beste | Yalnız videoda | — |
