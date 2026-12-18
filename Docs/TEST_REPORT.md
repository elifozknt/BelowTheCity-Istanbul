# TEST_REPORT

## PART 10.1 — 18 Aralık 2026
- Oyuncunun bulduğu hata: takviye dalgasında NullReferenceException; oyun tıkanıyordu. Kod incelendi: `PursuerCar.ResetPursuer` → `VehicleDamage.Repair`, nesnenin `Awake`'i çalışmadan çağrılıyordu (`meshes == null`). Düzeltildi; ayrıca `StoryEncounter` sıfırlamaları birbirinden yalıtıldı.
- Derleme 0 hata. NUnit **103/103**. **Unity'de yeniden oynanarak doğrulanmadı.**


## PART 10 — 17 Aralık 2026
| # | Test | Sonuç |
|---|---|---|
| 1 | Derleme (4 derleme) | ✅ 0 hata |
| 2 | NUnit | ✅ **103/103**. 7 yeni test: sandık nadirlik dilimleri ve tüfek kuralı, her nadirlikte ödül var, zırh %70 emiyor, kaçış eğrisi tam mesafe, ödül şeridi yavaşlaması, mini harita UV penceresi, kameraya göre döndürme. Checklist testi yeni biçime göre güncellendi |
| 3 | Harita çizici (MinimapBaker) | ✅ Unity dışında mono ile çalıştırıldı (sentetik sahne): zemin, yol (aynı yükseklikte boyalı yol dahil), bina çatısı ve deniz doğru sınıflandı; isim/materyal sınıflandırması doğru |
| 4 | Unity API | ✅ 1.313 sembol. Yeni bulgu yalnızca `Mathf.Max(params float[])` (gerçek imza; doğrulayıcı params'ı saymıyor). `enableWordWrapping` → `textWrappingMode` olarak düzeltildi |
| 5 | Yeni sesler | ✅ sandık açılışı + şerit tıkırtısı |

### Manuel test
`Docs/SETUP_PART10.md` → 8 adım. **Henüz Unity'de oynanarak test edilmedi.**


## PART 9 — 15 Aralık 2026
| # | Test | Sonuç |
|---|---|---|
| 1 | Derleme: Scripts ×2, Editor, Tests | ✅ 0 hata |
| 2 | NUnit EditMode | ✅ **95/95**. 5 yeni test: patlama hasarı ve düşüşü; hikâye çatışmasının hangi hedefte açık olduğu; Defeat hedefi eşleşmesi ve enum sırası; hasar yönü açısı; SoundId sırası |
| 3 | Unity API doğrulaması | ✅ 1.268 sembol (AddExplosionForce, ParticleSystem modülleri, RaycastNonAlloc…). Kalan 16 madde bilinen istisnalar |
| 4 | Yeni sesler | ✅ 2 patlama + ağır çekim sesi; tepe ≤ 0,9 |
| 5 | Lint | ✅ yeni bulgu yok |

### Manuel test (PART 9)
`Docs/SETUP_PART9.md` → "Hızlı test" (9 adım). **Henüz Unity'de oynanarak test edilmedi.**


## PART 8 — 15 Aralık 2026
| # | Test | Sonuç |
|---|---|---|
| 1 | Derleme: Scripts ×2, Editor, Tests | ✅ 0 hata |
| 2 | NUnit EditMode | ✅ **90/90**. 10 yeni test: şarjör hesabı, düşman isabet olasılığı (mesafe, koşma, ilk mermi), mesafeyle hasar düşüşü, iki kemik kol IK'sı (kemik boyları korunuyor), dik vektör, sağlık, yan iş adım eşleşmesi (araç / taksi kuralı), rota süresi, itibar yıldızları, SoundId sırası |
| 3 | Unity API doğrulaması | ✅ 1.256 sembol doğrulandı. Kalan 16 madde PART 7'deki bilinen durumlar (`#if` arkasındaki URP üyeleri, çok boyutlu dizi sayımı, `EncodeToPNG` uzantısı) |
| 4 | Animasyon bağlama | ✅ kadın klipleri (f_*) 4 kadın modelin iskeletini sürüyor (F05: 178 kemik). Erkek klipleri güvenlik görevlisini sürüyor. Bütün modellerde IK kemikleri bulundu (`Bip01 R UpperArm/Forearm/Hand`, `Spine2`, `Head`) |
| 5 | Yeni sesler | ✅ 13 efekt üretildi; tepe ≤ 0,9, NaN yok |
| 6 | Lint | ✅ yeni bulgu yok (iki sahte-null bulgusu düzeltildi; HUD'daki kare başı string üretimi kaldırıldı) |

### Manuel test (PART 8)
`Docs/SETUP_PART8.md` → "Hızlı test listesi" (10 adım). **Henüz Unity'de oynanarak test edilmedi.**


## PART 7 — 15 Aralık 2026
| # | Test | Sonuç |
|---|---|---|
| 1 | Derleme: Scripts ×2, Editor, Tests | ✅ 0 hata |
| 2 | NUnit EditMode | ✅ **80/80**. 11 yeni test: OSM okuma, multipolygon, birimler, projeksiyon (Karaköy→Galata 460 m, →Taksim 1,83 km), çapraz sızıntısız kıyı dolgusu, mesafe alanı, tepeler, poligon üçgenleme, yol ofsetleri, yol stilleri, köprü profili |
| 3 | Unity API doğrulaması | ✅ 1.228 sembol. Terrain API'leri Unity kaynağıyla elle karşılaştırıldı (otomatik araç çok boyutlu dizilerde sayıyı yanlış okuyor) |
| 4 | Uçtan uca harita analizi, sentetik İstanbul kıyısı ile (mono, editör kodunun kendisi) | ✅ 3533×2499 ızgara 1 sn'de. Deniz %36, Karaköy kıyıda, Galata 41 m, Taksim 57 m, Kız Kulesi denizde, Üsküdar kıyısı bulundu |
| 5 | Lint | ✅ yeni bulgu yok |

### Manuel test (PART 7)
| # | Adım | Beklenen | ☐ |
|---|---|---|---|
| 1 | 3 - OSM dosyasını kontrol et | Deniz %25–45; önizlemede Haliç, Boğaz ve iki yaka doğru | ☐ |
| 2 | 4 - Sahneyi kur → Play | Garajdan çıkınca gerçek Tophane sokakları; aşağıda Boğaz, karşıda Üsküdar | ☐ |
| 3 | Karaköy İskelesi'ne sür | İskele kıyıda, denize bakıyor; Kemal Usta orada | ☐ |
| 4 | Galata'ya çık | Yokuş; kule meydanda, sinyaller yerinde | ☐ |
| 5 | Taksim'e çık | Meydan ve metro girişi; metroya iniş çalışıyor | ☐ |
| 6 | Galata Köprüsü'nden geç | Sürülebilir, korkuluklar engelliyor, tramvay geçiyor | ☐ |
| 7 | Elektrik kesintisi (Bölüm 2) | Lambalar, neon, pencereler ve vitrinler kararıyor | ☐ |


## PART 6 — 8 Aralık 2026
| # | Test | Sonuç |
|---|---|---|
| 1 | Derleme (`tools/compilecheck/build.sh`): Scripts ×2, Editor, Tests | ✅ 0 hata |
| 2 | NUnit EditMode | ✅ **69/69**. 14 yeni test: darbe gücü, sağlık ve güç, göçük (yakın/uzak, sınır, ayrık köşe noktaları), kaza sesi seçimi, devrilme, sayaç, manuel düzeltme, yön koruma, köprü rampası eğimi, halat yüksekliği, LED gösterisi |
| 3 | Unity API doğrulaması | ✅ 1.170 sembolden 1.157'si otomatik doğrulandı. Kalan 13 sembol, daha önce elle doğrulanmış `#if` arkasındaki URP ve Cinemachine API'leri |
| 4 | Lint ve performans lint'i | ✅ yeni dosyalarda bulgu yok |
| 5 | Araç FBX'leri: assimp ile köşe noktaları ve düğümler okundu | ✅ LED_Head z = +2,3 (ön +Z), LED_Tail z = −2,4, düğümler birim matris, metre ölçeği |
| 6 | Araç görsel kontrolü: FBX'ler Blender'a geri yüklenip Cycles ile render edildi (`Docs/images/cars_preview.jpg`) | ✅ |
| 7 | Cephe dokuları: kat ızgarası 3,2 m, karo 25,6 × 12,8 m; yanan pencere oranı %6–9 (ofis %29) | ✅ `Docs/images/facades_preview.jpg` |
| 8 | Köprü yerleşimi: `BridgeGeometry` ile aynı formüllerle Blender render'ı (`Docs/images/bridge_layout.jpg`) | ✅ halatlar kulelere oturuyor, askılar yola iniyor, vapur rotası ana açıklıktan geçiyor |
| 9 | Kaza sesleri: süre, tepe ve RMS ölçüldü | ✅ tepe 0,9, RMS −20…−22 dBFS (mevcut seslerle aynı seviye) |

### Manuel test (PART 6)
| # | Adım | Beklenen | ☐ |
|---|---|---|---|
| 1 | Karaköy sahil yolundaki siyah sedana bin | Lüks model, LED farlar, camdan sürücü görünüyor | ☐ |
| 2 | Park etmiş araca 40 km/s ile çarp | Kaza sesi, kıvılcım, iki araçta da göçük; park eden araç itiliyor | ☐ |
| 3 | Önden duvara sert çarp | O taraftaki far ışığı söner, cam sesi; birkaç kazadan sonra motordan duman çıkar | ☐ |
| 4 | Aracı rampadan ters çevir | "Araç devrildi! R…" ipucu; R ile ya da 2,5 sn sonra araç tekerleklerinin üstünde | ☐ |
| 5 | Doğuya sür → ÜSKÜDAR tabelası → köprü | Rampa rahat çıkılıyor, LED halatlar renk değiştiriyor, Üsküdar'a iniyor | ☐ |
| 6 | Üsküdar seyir terası | Cami, minare ışıkları, karşıda Karaköy ve Galata | ☐ |
| 7 | Bölüm 2 (elektrik kesintisi) | Neonlar, pencereler ve vitrinler kararıyor; köprü LED'leri yanmaya devam ediyor | ☐ |
| 8 | Hoca dosyaları eklenince Full Setup | Oyuncu hoca; yürüme, koşu ve araçta oturma çalışıyor | ☐ |


## PART 5 — 8 Aralık 2026
| # | Test | Sonuç |
|---|---|---|
| 1 | Derleme (`tools/compilecheck/build.sh`): Scripts ×2, Editor, Tests | ✅ 0 hata |
| 2 | NUnit EditMode | ✅ **55/55** (12 yeni: bölüm kuralları, sayaç, yön tarifi, görev listesi, kök pin) |
| 3 | Unity API doğrulaması | ✅ 1.100 sembol. Bilinen 15 sembolü otomatik araç bulamadı; bunlar elle doğrulandı |
| 4 | Serialized alan yolları (212) | ✅ hepsi çözüldü |
| 5 | Lint ve performans lint'i | ✅ yeni sorun yok |
| 6 | **Animasyon bağlama:** Rocketbox klipleri `Male_Adult_04` modeline Unity Generic kurallarıyla uygulanıp kaplama hesaplandı (`audit/anim_binding_check.py`) | ✅ duruş, yürüme, hızlı koşu ve oturma pozları doğru. Kök kemikte ileri hareket var → `RootBonePin` + Root Node `Bip01` |
| 7 | Klip hızları kökten ölçüldü: yürüme 1,01 · hızlı yürüme 1,50 · koşu 2,41 · hızlı koşu 5,84 m/s | Blend tree eşikleri ve zaman ölçekleri bu değerlere göre ayarlandı |
| 8 | Aksesuar yerleşimi: model ölçüleri (göğüs yüzeyi 0,137 m, alın ~0,11 m) | ✅ kart askısı ve gözlük gövdenin içinde kalmıyor |
| 9 | Görsel kontrol: Blender Cycles render'ı (`Docs/images/courier_preview.png`) | ✅ |

### Manuel test (PART 5)
| # | Adım | Beklenen | ☐ |
|---|---|---|---|
| 1 | Yeni Oyun | "BÖLÜM 1 — SON TESLİMAT" kartı; kurye garajda, kart askısı ve gözlük görünüyor | ☐ |
| 2 | Yürü / koş | Ayaklar kaymıyor; vücut çarpışma kapsülünden ayrılmıyor | ☐ |
| 3 | Kamyonete bin | Kurye koltukta oturuyor, camdan görünüyor; 5:00 geri sayımı başlıyor | ☐ |
| 4 | Sür | Haritanın altında "… m sonra SAĞA/SOLA dön" değişiyor | ☐ |
| 5 | Süreyi bitir | Game Over: "Teslimat gecikti…" → kontrol noktasından devam → sayaç yeniden 5:00 | ☐ |
| 6 | Bölüm 1'i bitir | "YENİ BÖLÜM AÇILDI" → menüde Bölüm 2 açık | ☐ |
| 7 | Dev → Unlock All → Bölüm 5 | Çekirdek meydanında başlar; konsol → 2:30 sayaç, kırmızı alarm, siren, sarsıntı | ☐ |
| 8 | Asansöre yetiş | İstanbul'da havai fişek, Victory | ☐ |

---


## PART 4 — 7 Aralık 2026 (final)

### Ortam
Unity Editor bu bulut ortamında yok. Unity indirme ve paket sunucularına ağ erişimi engelli, bu yüzden **Unity'de çalıştırma ve standalone build burada yapılamadı.** Yapılabilen tüm testler gerçek araçlarla yapıldı:
- Roslyn C# derleyicisi (.NET SDK 8.0.134), C# 9 (Unity 6 ile aynı dil sürümü)
- NUnit 2.6.3, mono 6.8
- Unity'nin gerçek C# kaynakları (git ile alındı):
  - UnityCsReference `6000.3` dalı
  - Unity-Technologies/InputSystem (1.20.3)
  - com.unity.cinemachine (3.1.8)
  - Graphics `6000.3/staging` (URP + Core RP)
  - uGUI (TMP dahil)
  - NavMeshComponents

### Gerçekten yapılan testler
| # | Test | Araç | Sonuç |
|---|---|---|---|
| 1 | Tüm C# kodu asmdef ayrımıyla derleme: Scripts (oyuncu build'i gibi), Scripts (`UNITY_EDITOR`, `DEVELOPMENT_BUILD`), Editor, Tests | Roslyn + `tools/compilecheck/stubs` | ✅ 4 assembly, **0 hata** |
| 2 | EditMode testleri | NUnit console | ✅ **43/43 geçti** (önceki partlardan 35 + PART 4'te 8 yeni) |
| 3 | Kullanılan her Unity API sembolünün gerçekten var olduğu (ad + parametre sayısı) | Roslyn semantic model + `verify_api.py` | ✅ **1.024 sembol**: 1.009'u otomatik doğrulandı. 15'ini araç `#if` blokları yüzünden bulamadı; hepsi kaynakta elle bulundu (ör. `UniversalRenderPipelineAsset.shadowDistance`, satır 1463) |
| 4 | Cinemachine alan yolları (`DefaultBlend.Time`, `AvoidObstacles.*`, `TrackerSettings.BindingMode`, `CollideAgainst`, Impulse alanları) | Cinemachine 3.1.8 kaynağı | ✅ |
| 5 | Editörün bağladığı 197 serialized alan yolu runtime'da var mı | Python | ✅ çözülemeyen yol yok |
| 6 | Unity lint: mesaj imzaları, `UnityEngine.Object` üzerinde `?.` / `??`, string `StartCoroutine` | Roslyn (`Lint.cs`) | ✅ 1 gerçek risk düzeltildi (`Shader.Find ?? ...`). Kalan 24 `?.` kapanınca null'lanan singleton'larda, güvenli |
| 7 | Performans lint: `Update`/`LateUpdate`/`OnGUI`/`Tick` içinde lookup, LINQ, `new`, string | Roslyn (`PerfLint.cs`) | ✅ yalnızca F2 overlay metni vardı; saniyede 4'e indirildi |
| 8 | Görev grafiği: 18 hedefin tetikleyicisi ve GPS hedefi | Python | ✅ hepsi bağlı |
| 9 | Ses QA: 43 klibin tepe seviyesi, RMS, döngü dikişi ve kırpılması | numpy + ffmpeg | ✅ kırpılma yok; efektler −17 dB RMS'e eşitlendi; motor/asansör/kıvılcım döngü dikişi < 0,01 |
| 10 | Dokular: 22 PNG'nin görsel kontrolü (kontakt sayfası) | PIL | ✅ |
| 11 | Sözdizimi + sınıf adı = dosya adı (141 dosya) | tree-sitter | ✅ |

Yeniden çalıştırma: `tools/compilecheck/build.sh` (README aynı klasörde).

### Sınırlar (stub'larla test edilemeyenler)
- Sahne/prefab bağlantıları, shader'lar, fizik ve NavMesh davranışı, gerçek ses çalma, Cinemachine impulse hissi.
- PlayMode davranışı.

Bunlar için Unity'de: **Below The City → Build → Validate Project** (otomatik) ve aşağıdaki manuel liste.

### Manuel oynanış testi (PART 4)
| # | Adım | Beklenen | ☐ |
|---|---|---|---|
| 1 | Validate Project | 0 error | ☐ |
| 2 | Ana menü | İstanbul müziği + şehir ambiyansı; butonlarda hover/tık sesi | ☐ |
| 3 | Ayarlar → Müzik 0 | Müzik susar, efektler devam eder | ☐ |
| 4 | Ayarlar → Grafik Düşük | Post-process kapanır (build'de görüntü de yumuşar) | ☐ |
| 5 | Yürü / koş / zıpla | Adım sesleri (koşarken daha yüksek), zıplama ve iniş sesi | ☐ |
| 6 | Kamyonet | 3D motor sesi devire göre değişir; H korna; duvara çarpınca metal ses + sarsıntı | ☐ |
| 7 | Teslimat sonrası | Gergin müzik + deniz ambiyansı (karartma) | ☐ |
| 8 | Metro Sentinel | ? → bip, ! → alarm; yakalanınca zap + Game Over müziği | ☐ |
| 9 | District Zero | Kıvılcım sesi hat onarılınca kesilir; asansör yalnızca hareket ederken uğuldar | ☐ |
| 10 | Çekirdek | Patlama sesi + güçlü sarsıntı; müzik final temasına geçer | ☐ |
| 11 | Galata finali | Havai fişek patlamaları 3D; Victory müziği | ☐ |
| 12 | Duvarlar ve yollar | Dokular uzamıyor; tuğla/taş ölçeği gerçekçi; su dalgalanıyor | ☐ |
| 13 | F2 / F10 | Gösterge açılır; 30 sn sonra sonuç bildirimi + CSV dosyası | ☐ |
| 14 | Ayarlar → Kamera Sarsıntısı kapalı | Hiç sarsıntı yok | ☐ |
| 15 | Standalone build | Açılır, menü → oyun → Esc → Ana menü; Console/Player.log'da hata yok | ☐ |

### Performans ölçümleri (kullanıcı dolduracak, F10)
| Sahne | Kalite | Ortalama FPS | %1 düşük | Batches | Donanım |
|---|---|---|---|---|---|
| İstanbul (araçla) | Yüksek | | | | |
| Metro | Yüksek | | | | |
| District Zero | Yüksek | | | | |

---


## PART 3 — 7 Aralık 2026

### Gerçekten yapılanlar (Unity dışında)
| Test | Araç | Sonuç |
|---|---|---|
| 124 C# dosyasının sözdizimi | tree-sitter C# | ✅ 0 hata |
| MonoBehaviour / SO sınıf adı = dosya adı | Python | ✅ |
| Editörün bağladığı 170 serialized alan adı runtime'da var mı | Python regex | ✅ (yalnızca Cinemachine/TagManager alanları dışarıda, beklenen) |
| PART 3 saf mantığı (`WorldCondition`, `MissionLogic`) gerçek derleme + çalıştırma | Mono `mcs` + küçük NUnit taklidi, Unity'siz | ✅ 9/10. 10. test (`Clone`) Unity'nin `JsonUtility`'sine ihtiyaç duyduğu için orada çalışmadı; Unity Test Runner'da çalıştırılmalı |

### Yapılmayanlar (Unity Editor gerekli)
Derleme, 35 EditMode testi, NavMesh bake (3 sahne), oynanış, build.

### Manuel oynanış testi (PART 3)
| # | Adım | Beklenen | ☐ |
|---|---|---|---|
| 1 | Görev 1'i bitir, Galata'ya bak | Lambalar ve neonlar sönük, tramvay durmuş, vatandaşlar kesintiden bahsediyor | ☐ |
| 2 | Metro sarnıcının sonundaki kapı | Görev 3 öncesi "mühürlü", sonra District Zero yüklenir | ☐ |
| 3 | Mender'e E | Uyanır, takip eder; tekrar E → bekler | ☐ |
| 4 | Hücreyi al, kolu çek, köprüden geç, yuvaya koy | node_A onarılır; güç hattı yanar; görev hedefi ilerler | ☐ |
| 5 | Doğu adasına Mender ile git | Mender arızaya gider, onarım kıvılcımı, node_B onarılır | ☐ |
| 6 | 2 hat onarılınca | "Güvenlik sistemi yeniden başlatıldı"; çekirdek muhafızları devriyeye başlar | ☐ |
| 7 | Asansör → üst kat konsolu | node_C; bariyer kalkar | ☐ |
| 8 | Hücreyi sıra gelmeden fırlatarak onar | Görev hedefi sırası gelince otomatik geçilir | ☐ |
| 9 | Çekirdek konsolu | Halkalar hızlanır, patlama, şehir ışıkları dalga hâlinde yanar | ☐ |
| 10 | Yüzey asansörü | Galata'da doğ; havai fişekler; ~6 sn sonra Victory | ☐ |
| 11 | Uçuruma düş | Game Over → son DZ kontrol noktası | ☐ |
| 12 | Kaydet (F5), ana menü, Devam | Onarılan düğümler, köprü ve çekirdek durumu korunur | ☐ |


## PART 2 — 7 Aralık 2026

### Gerçekten yapılanlar (Unity dışında)
| Test | Araç | Sonuç |
|---|---|---|
| 104 C# dosyasının sözdizimi | tree-sitter C# | ✅ 0 hata |
| Editör kodunun bağladığı her serialized alan adı bir runtime scriptinde var mı? | Python regex denetimi | ✅ çözülemeyen ad yok (Cinemachine alanları bilerek "isteğe bağlı") |
| MonoBehaviour / ScriptableObject sınıf adı = dosya adı | Python | ✅ uyumsuzluk yok |
| Materyal adı referansları | Python | ✅ hepsi tanımlı |
| `BTC_Controls.inputactions` geçerliliği | Python json | ✅ 3 harita, 20 aksiyon, 59 binding |

### Unity'de gerçekleşen (kullanıcı ekran görüntüleri, PART 1)
- Proje derlendi ve "Below The City" menüsü göründü.
- Kurulum iki sahneyi oluşturdu, Play çalıştı.

### Yapılmayanlar (Unity Editor gerekli)
| Test | Nasıl |
|---|---|
| PART 2 derlemesi | Projeyi aç → Console 0 kırmızı |
| 25 EditMode testi | Test Runner → EditMode → Run All |
| NavMesh bake | Kurulum logu: `NavMesh baked -> ...` (2 kez) |
| Oynanış | Aşağıdaki liste |
| Standalone build + Profiler | PART 4 |

### Manuel oynanış testi (PART 2)
| # | Adım | Beklenen | ☐ |
|---|---|---|---|
| 1 | Ana menü → Yeni Oyun | Garaj; mesaj: "Deniz, son paket seninle…"; görev paneli | ☐ |
| 2 | Kamyonete yürü | "F Sür" istemi kamyonetin üstünde | ☐ |
| 3 | F | Görev hedefi: iskeleye götür; GPS çizgisi minimapte; altın ışık sütunu | ☐ |
| 4 | İskeleye sür | Hedef: Kemal Usta; vatandaşlar hızlı araçtan kaçar, H ile korna | ☐ |
| 5 | Araçtan in, Kemal'e E | Konuşma balonu + mesaj; Görev 2 başlar | ☐ |
| 6 | Galata'da Q | Mavi halka; sinyal küresi görünür; 3 tarama + çekirdek | ☐ |
| 7 | Taksim metro girişi | Görev 2'den önce "kapalı" mesajı; sonra BTC_Metro yüklenir | ☐ |
| 8 | Metro: Sentinel görüş alanına gir | ? → ! ikon, ışık sarı → kırmızı, diğer robotlar gelir | ☐ |
| 9 | Kolon arkasına saklan | Search → Return | ☐ |
| 10 | Kutu al (E), fırlat (Sol tık) | Robot sese gider (Investigate) | ☐ |
| 11 | Yakalan | Game Over → Tekrar dene → peron checkpoint'i | ☐ |
| 12 | Gizli panel (E), rampa | Görev 3 tamamlanır; sarnıç girişi görünür | ☐ |
| 13 | M / Tab / F3 | Tam harita / telefon / AI durum etiketleri | ☐ |
| 14 | Touchpad + ok tuşları + iki parmak | Kamera döner, zoom çalışır | ☐ |
| 15 | 5 dk bekle (İstanbul) | Hiçbir vatandaş takılı kalmaz | ☐ |

## PART 1
Bkz. Git geçmişi; 15 test, sözdizimi kontrolü, kurulum Unity'de çalıştı.
