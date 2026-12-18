# PROGRESS

## PART 10.2 — Bölüm 2 aksiyon · 18 Aralık 2026
- **`SignalDrone`:** NavMesh yolları üzerinde sokak seviyesinin 7 m üstünde uçuyor; uzakken bekliyor, yakınken kaçıyor (`ChaseSpeed`); seri atış yapıyor; vurulunca düşüyor ve çekirdeği E ile alınıyor. `MissionTarget "signal_drone"` işaretçisi drona bağlı.
- **Görev 2 adımları:** tara → dronu düşür (210 sn süreli) → çekirdeği al → Galata kuşatması (5 düşman, SUV, 4 varil) → kaynak. `signal_2/3` kaldırıldı.
- **Testler:** 104/104.

## PART 10.1 — Hata düzeltmeleri · 18 Aralık 2026
- **`VehicleDamage`:** başlatma artık tembel (`EnsureInit`). Gizli başlayan SUV'larda `Repair`/`ApplyHit` NRE veriyordu; Bölüm 1'deki kovalamaca ve takviye dalgası bu yüzden açılmıyordu.
- **`StoryEncounter`:** her sıfırlama try/catch içinde; son 2 düşman 20 sn sonra `Hunt()`; dünyadan düşen düşman `ForceKill()`.
- **İsabet:** tabanca saçılması 1,6° / 0,35°; nişan yardımı; düşman gövde yarıçapı 0,45; `EnemyHealthBar`.
- **Siviller:** isimler modelin cinsiyetine göre.

## PART 10 — Yetenekler, sandıklar, harita, okunabilirlik · 17 Aralık 2026
- **`PlayerAbilities`:** kaçış (dokunulmazlık anı), odak (`SlowMotion.Hold`), el bombası (`Grenade` → `Explosion`), adrenalin.
- **`PlayerHealth`:** zırh (%70 emme) ve dokunulmazlık.
- **`PlayerWeapon`:** 2 silah yuvası (tabanca / tüfek), yuva başına cephane, kalıcı hasar bonusu.
- **Sandıklar:** `SupplyCrate` ve altın sandık; `CrateRewards` (ağırlıklı çekiliş, ikinci sandıkta tüfek garantisi), `CrateRewardUI` (dönen şerit). Şehre 11 + 2 sandık yerleştirildi.
- **`MinimapBaker`:** statik sahne yukarıdan rasterize edilip sokak haritası PNG'si üretiliyor. `MinimapController` bu resmi kamerayla döndürüyor; kamera yalnızca ikonları çiziyor (HDR kapalı, alfa korunuyor). Kuzey işareti, kenarda hedef oku, mesafe; araçta otomatik uzaklaşma.
- **`MissionHUD`:** yüksek kontrastlı liste, büyük yazı, koyu panel. `HintFader` (F1).
- **Girdi:** Dodge, Focus, Grenade, Weapon1, Weapon2, NextWeapon eylemleri.
- **Testler:** 103/103.

## PART 9.1 — Çatışma dengesi · 17 Aralık 2026
- **Oyuncu:** can 150; yenilenme 3,5 sn sonra başlıyor, saniyede 15.
- **Düşmanlar:**
  - Saldırı jetonu sistemi: aynı anda en fazla 2 düşman ateş ediyor (`NpcGun.RequestBurst`).
  - Hasar azaldı (tabanca 6, tüfek 5); isabet ~%25 düştü.
- **1. bölüm:** pusuda 4, takviyede 4 düşman; +2 ilk yardım kutusu.
- **Arayüz:** ölüm ekranında VURULDUN / AĞIR YARALANDIN; MissionHUD'daki geçersiz `</alpha>` etiketi düzeltildi.
- **Testler:** 96/96.

## PART 9 — 1. bölüme aksiyon · 15 Aralık 2026 · ✅ Kod teslim edildi / ⏳ Unity'de oynanarak doğrulanacak

### Eklenenler
- **Hikâye:**
  - Görev 1'e iki çatışma hedefi eklendi: `ObjectiveType.Defeat` (sona eklendi, kayıtlar bozulmaz).
  - `StoryEncounter`: hikâye belirli bir hedefteyken içeriği açar ve her seferinde sıfırdan başlatır. Herkes düşünce hedefi tamamlar.
  - Bölüm 1 sırası: SUV kovalamacası → iskele pususu → teslim → takviye.
- **Araçlar ve silah:**
  - `PursuerCar`: NavMesh ile takip eden SUV; sunroof'ta tüfekli adam (`PursuerGunmanAim`). Çarpma ve kurşunla hasar alıyor; patlayıp fizikle duruyor.
  - Araçtan ateş: araç haritasına `Shoot` eylemi eklendi. `PlayerWeapon` oyuncuyu ve aracını yok sayan ışın kullanıyor.
- **Patlama ve efektler:**
  - `ExplosiveBarrel` (sızıntı → fitil → patlama), `Explosion` (alan hasarı, itme, araç göçüğü, zincirleme, ateş topu, ışık, sarsıntı).
  - `SlowMotion` (duraklatma menüsüyle çakışmıyor), `DamageIndicatorHUD`, `NpcGun` (yaya ve araçtaki düşmanlar için ortak atış).
- **Yan işlere ekler:** variller (Galata, İskele) ve SUV eskortu (Kaçak Kamyonet).

### Gerçek testler
- Derleme 0 hata. NUnit **95/95**. API 1.268 sembol. Lint temiz.


## PART 8 — Bütün araçlar, gerçek insanlar, yan işler, silahlı çatışma · 15 Aralık 2026 · ✅ Kod teslim edildi / ⏳ Unity'de oynanarak doğrulanacak

### Eklenenler
- **Araçlar:**
  - 8 yeni sürülebilir park aracı prefab'ı (6 sedan rengi, 2 minibüs).
  - El yapımı haritada 11 park yeri, gerçek haritada sokak kenarlarında en fazla 32 araç. Bina çakışması kontrol ediliyor.
  - `HeadlightsWhenDriven`: park hâlindeki arabanın farları sadece sürülürken yanıyor.
- **İnsanlar:**
  - 8 Rocketbox sivil, 3 düşman modeli (URP materyalleri, saç kartları cutout).
  - Kadın animasyon kontrolcüsü `AC_PersonFemale`.
  - Siviller sırayla farklı modelleri kullanıyor; Kemal Usta = `Male_Adult_10`.
- **Çatışma (`Scripts/Combat`):**
  - `PlayerWeapon`: nişan, ateş, şarjör, kafa çarpanı, hasar düşüşü, kamera sarsıntısı, gürültü.
  - `ArmAim`: omurga eğimi, iki kemik kol IK'sı, iki elle tutuş. Rocketbox Generic ve Humanoid hoca modelinde çalışıyor.
  - `EnemyBrain`: nöbet → alarm → çatışma (mesafe koru, yana kay, seri atış, arkadaşları çağır) → ölüm; araçtaki oyuncuya azaltılmış hasar.
  - Diğerleri: `Health`, `DamageZone`, `ShotEffects` (havuzlu iz, namlu ışığı, kıvılcım), `Pickup` (mermi, ilk yardım, paket).
- **Yan işler (`Scripts/SideJobs`):**
  - `SideJob` verisi, `SideJobManager` (hikâyeden bağımsız; süre, başarısızlık, sıfırlama, itibar, GPS devralma), `SideJobStarter`, `ChaseTarget` (kaçan kamyonet).
  - `SideJobsBuilder` 6 işi kuruyor; gerçek haritada her nesne kendi mekânıyla taşınıyor.
- **HUD:** `CombatHUD` (nişangâh, isabet işareti, mermi, yan iş paneli ve süresi, itibar).
- **Girdi:** Fire / Aim / Reload eylemleri (fare + gamepad).
- **Ses:** 13 yeni efekt (`tools/gen_audio.py --part8`).

### Gerçek testler
- Derleme 0 hata. NUnit: **90/90** (10 yeni test).
- Unity API: 1.256 sembol doğrulandı (16 bilinen istisna, PART 7 ile aynı).
- Lint temiz.

### Bilinen sınırlar
- Henüz Unity'de oynanarak test edilmedi.
- Düşmanlarda ragdoll yok: prosedürel düşme var.
- Tramvay ve vapur sürülemiyor.


## PART 7 — Gerçek İstanbul haritası (OpenStreetMap) · 15 Aralık 2026 · ✅ Kod teslim edildi / ⏳ Unity'de gerçek veriyle doğrulanacak

### Eklenenler
- **Veri okuma:** `OsmData`, `.osm` / `.osm.gz` dosyasını satır satır okur (XML). Multipolygon halkalarını birleştirir.
- **Arazi ve deniz:**
  - `RealMapWorld`: kıyı ızgarası ve deniz dolgusu (sızıntı korumalı).
  - Kıyıya uzaklıktan tepeler; görev mekânları için düzleştirme.
- **Sahneyi kuran `RealMapBuilder`:**
  - Unity Terrain (kaldırım, park çimi, kıyı taşı katmanları), deniz, rıhtım duvarları.
  - Gerçek sokaklar (genişlik, yüzey, şerit), yaya alanları.
  - Gerçek bina tabanları (yükseklik ve kat, PART 6 cepheleri), vitrinler, neon taç ve tabelalar.
  - Sürülebilir köprüler (eğimli rampalar, korkuluk, güvenlik duvarı, ayaklar); boğaz köprüsünde kule, LED halat ve askılar.
  - Camiler, ağaçlar, sokak lambaları, tramvay rayları, harita kenarı silueti.
- **`RealMapScene`:**
  - Garaj, Karaköy İskelesi, Galata ve Taksim gerçek yerlerine taşınır ve döndürülür.
  - Tüm görev nesneleri onlarla birlikte taşınır.
  - Tramvay gerçek T1 hattında, vapur Karaköy–Üsküdar arasında; su kurtarma, Üsküdar doğma noktası.
- **Menü:** Gerçek Harita (PART 7) → klasör/ayar, tarayıcıdan indirme, kontrol + kuşbakışı önizleme, sahneyi kurma, aç/kapa.
- Dosya yoksa eski harita aynen kurulur.

### Gerçek testler
- Derleme 0 hata. NUnit: **80/80** (11 yeni harita testi).
- Unity API: 1.228 sembol; yenilerin hepsi (Terrain, TerrainData, TerrainLayer, ImageConversion…) kaynakla doğrulandı.
- **Sentetik İstanbul kıyısıyla uçtan uca deneme** (Haliç, Boğaz, Tarihi Yarımada, Asya kıyısı, 7 × 5 km):
  - Deniz %36, tek dolgu, sızıntı yok, 1 sn.
  - Karaköy iskelesi kıyıda; Galata ~40 m, Taksim ~57 m yükseklikte; Kız Kulesi denizde.

### Bilinen sınırlar
- Bu ortamdan OpenStreetMap'e erişim yok, bu yüzden **gerçek veriyle kurulum henüz denenmedi**. İlk kurulumda `import_report.txt` ve `map_preview.png` dosyaları kontrol edilmeli.
- Tepeler gerçek yükseklik verisinden değil, kıyıya uzaklıktan tahmin ediliyor (yaklaşık doğru).


## PART 6 — Hoca karakteri, lüks araçlar, hasar, Boğaz köprüsü, gerçekçi cepheler · 8 Aralık 2026 · ✅ Kod teslim edildi / ⏳ Unity'de doğrulanacak

### Eklenenler
- **Lüks araçlar:**
  - `tools/gen_cars_blender.py` ile sıfırdan modellenen sedan, VIP minibüs ve 21" tekerlek. Her birinde LOD0/LOD1 var.
  - Complex Lit vernikli boya, krom, LED far ve stop şeritleri, neon alt ışık, iç döşeme.
  - Taksi, teslimat aracı ve yeni **Vehicle_Executive** (siyah sedan) bu modelleri kullanıyor.
  - 11 park etmiş araç fiziğe bağlı ve eziliyor.
- **Hasar** (`VehicleDamage`): mesh göçüğü, kıvılcım, kırık far, duman ve güç kaybı. Yeni sesler: `car_crash_1-3`, `car_bump_1-2`, `glass_break`, `car_scrape`.
- **Devrilme kurtarma** (`VehicleFlipRecovery`): 2,5 sn sonra otomatik, ya da **R** / D-pad ↓. Ağırlık merkezi düşürüldü.
- **Boğaz köprüsü:**
  - Sürülebilir: 14 m yükseklikte yol, 75 m kuleler, 290 m ana açıklık.
  - `BridgeLightShow` LED halatların rengini sürekli değiştirir.
  - Güvenlik duvarları var; suya düşen araç ya da oyuncuyu `WaterRescue` kıyıya geri koyar.
- **Üsküdar:** seyir terası, cami (4 minare), sokaklar, bloklar, tabelalar.
- **Manzara:**
  - Boğaz genişletildi; ada kulesi ve cami siluetleri eklendi.
  - Sis inceltildi; vapur köprünün altından geçiyor.
- **Cepheler:**
  - `tools/gen_facades.py`: 4 stil, kat ızgarasına hizalı, gece pencereleri yanıyor.
  - Vitrinler, cumbalar, çatı depoları, anten ve çanaklar.
  - Modern kulelerde neon taç ve köşe şeritleri, çatı tabelaları.
  - Elektrik kesintisinde pencereler de kararıyor.
- **Hoca karakteri hattı:**
  - MetaPerson FBX → Humanoid; Mixamo klipleri adlarına göre bulunur.
  - `AC_Teacher` animatörü, oyuncu ve sürücü olarak otomatik kurulum.
  - Menüler: **Part 6 → Create Teacher Folders / Check Teacher Files / Accessories**.

### Gerçek testler
- Derleme: 4 assembly, 0 hata. NUnit: **69/69** (14 yeni).
- 1.170 Unity API sembolü Unity kaynağıyla doğrulandı. Yeni API'ler de dahil: LODGroup, Mesh.isReadable, ModelImporter, Complex Lit clear coat, HumanBodyBones.
- Araç FBX'leri assimp ile okundu: ön taraf +Z, düğüm dönüşümleri birim matris. Blender'da geri okunarak render edildi.
- Köprü eğimi her 0,5 m'de test edildi (en fazla %13). Halat her noktada yolun üstünde kalıyor. Yerleşim render'ı alındı.

### Bilinen sınırlar
- Hocanın yüzü ancak onun fotoğrafından üretilebilir. Bu adımı kullanıcı MetaPerson Creator'da yapacak (`Docs/SETUP_PART6.md`).
- Unity'de oynanarak test edilmedi. Riskli noktalar:
  - FBX eksen dönüşümü (çözüm: *Bake Axis Conversion*);
  - Complex Lit (vernikli boya) URP'nin standart shader'ı; Deferred yolunda bile forward geçişle çizilir.


## PART 5 — Gerçekçi kurye, bölümler, yön tarifi, final kaçışı · 8 Aralık 2026 · ✅ Kod teslim edildi / ⏳ Unity'de doğrulanacak

### Eklenenler
- **Ana karakter:**
  - Microsoft Rocketbox `Male_Adult_04` (MIT), konsept görsele göre yeniden renklendirildi.
  - Kırmızı kart askısı, kart ve güneş gözlüğü eklendi.
  - 10 Rocketbox animasyonu, `AC_Courier` (hıza göre karışım, havada, sürüş, telefon, sevinç).
  - `RootBonePin`: animasyondaki ileri kaymayı engeller.
- **Görünür sürücü:** şeffaf cam, koltuk, direksiyon; araçta oturma pozu.
- **5 bölüm:**
  - `ChapterDatabase`, ana menüde **BÖLÜMLER**, bitirdikçe açılır (`ChapterTracker`).
  - Her bölüm kendi dünya durumuyla başlar (`ChapterLogic`).
  - Sinematik bölüm kartı.
- **Adım adım görev listesi** ve **navigasyon tarzı yön tarifi** ("120 m sonra SAĞA dön").
- **Süreli hedefler:**
  - Bölüm 1: 5 dk teslimat.
  - Bölüm 5: 150 sn kaçış (`EscapeSequence`: alarm ışıkları, siren, sarsıntı).
  - Süre biterse Game Over ekranında sebebi yazar.
- **Testler:** 43 → 55 (bölüm kuralları, sayaç, yön tarifi, görev listesi, kök pin).

### Gerçek testler
- Derleme: 4 assembly, 0 hata. NUnit: **55/55**.
- **1.100 Unity API sembolü** Unity kaynağıyla doğrulandı. Yeni API'ler de dahil: ModelImporter, AddRemap, clip ayarları.
- **Animasyon bağlama testi:** Rocketbox kliplerinin modele, Unity'nin Generic kurallarıyla (kemik adı + yerel dönüşüm) doğru uygulandığı Python ile hesaplandı ve render edildi. Sonuç: duruş, yürüme, koşma ve oturma doğru. Blender'ın kendi FBX içe aktarıcısı yanlış poz veriyordu; bu Unity'yi etkilemez.
- Aksesuar konumları modelin gerçek ölçülerinden hesaplandı: göğüs yüzeyi ~0,14 m, alın ~0,11 m.

### Bilinen sınırlar
- Diğer NPC'ler (vatandaş, Sentinel, Mender) hâlâ placeholder gövdeli. Rocketbox'ta 100+ karakter var; istenirse aynı yöntemle eklenebilir.
- Araçlar hâlâ kutu gövdeli.
- Zıplamada özel animasyon yok; havada koşu pozu yavaşlatılıyor.
- Unity'de oynanarak test edilmedi ve standalone build bu ortamda alınamadı.

---

## PART 4 — Polish, Audio, Performance, Build · 7 Aralık 2026 · ✅ Kod teslim edildi / ⏳ Unity'de doğrulama ve build bekliyor

### Gerçek testler (bu ortamda yapıldı)
- **Derleme:** Tüm proje Roslyn (C# 9) ile asmdef ayrımına göre derlendi. Scripts iki kez derlendi (oyuncu build'i gibi ve `UNITY_EDITOR` ile); Editor ve Tests de derlendi. Hepsi **0 hata**. Ayrıntı: `tools/compilecheck/`.
- **Testler:** 43 EditMode testi NUnit ile gerçekten çalıştırıldı: **43/43 geçti** (önceki partlardan 35 + PART 4'te 8 yeni).
- **API doğrulaması:** Kodun kullandığı **1.024 Unity API sembolü**, Unity'nin gerçek C# kaynaklarıyla karşılaştırıldı (UnityCsReference 6000.3, Cinemachine 3.1.8, Input System 1.20, URP 6000.3, uGUI/TMP). 15 sembolü otomatik araç bulamadı; hepsi kaynakta elle bulundu.
- **Unity lint:** Yanlış yazılmış mesaj imzası yok. Sahte-null riski taşıyan 1 kullanım (`Shader.Find ?? ...`) düzeltildi. Kalan 24 `?.` kullanımı, kapanınca `Instance` alanını null'layan singleton'larda; bunlar güvenli.
- **Performans lint:** Kare başına çalışan kodda `GetComponent`/`Find`/LINQ/`new` yok. Sadece F2 overlay'inde metin oluşturma vardı; saniyede 4 kereye indirildi.
- **Görev grafiği:** 5 görevdeki 18 hedefin her birinin sahnede onu tetikleyen bir nesnesi ve GPS hedefi var.
- **Ses QA:** 43 klip kontrol edildi: tepe seviyesi, RMS, döngü dikişi ve kırpılma ölçüldü.

### Eklenenler
- **Ses (sıfırdan üretildi, CC0):**
  - 4 müzik döngüsü: Galata Sunset (hicaz), Station Zero, Machine City, Wake the City.
  - 4 ambiyans döngüsü: şehir, deniz, metro, District Zero.
  - 35 efekt: adım ×4, UI, telefon, tarayıcı, Sentinel alarmları, enerji hattı, çekirdek, havai fişek, korna, motor döngüsü vb.
  - Kod: `AudioLibrary` (ScriptableObject), havuzlu 3D `Sfx` sistemi, `GameAudioDirector` (olaylar → ses).
  - `SceneAudio`: müzik Dual World durumunu takip eder. Karartmada gergin tema çalar, final temasında havai fişek sesleri gelir.
  - 4 ses kaydırıcısı BTC_Mixer olmadan da çalışıyor.
- **Geri bildirim:**
  - Cinemachine Impulse ile kamera sarsıntısı: çekirdek, enerji hattı, yakalanma, sert iniş, araç çarpması. Ayarlardan kapatılabilir.
  - Hasar sesi, UI hover/tıklama sesleri, araç çarpma geri bildirimi.
- **Grafik:**
  - 11 prosedürel, tekrarlanabilir doku seti: asfalt, arnavut kaldırımı, karo, sıva, tuğla, kesme taş, beton, metal panel, DZ zemini (ışıyan derzler), kaya, su normal haritası.
  - **Dünya ölçülü UV'li küp mesh'leri:** dokular duvarlarda uzamıyor, her yüzeyde aynı yoğunlukta.
  - Hareketli su dalgacıkları.
- **Performans:**
  - Kalite ön ayarları (Düşük/Orta/Yüksek: render ölçeği, gölge mesafesi ve kaskadı, ışık sınırı, post-process, LOD).
  - URP ayarı: SRP Batcher, HDR, 110 m gölge, 8 ek ışık.
  - Nokta ışık gölge bütçesi ve katman bazlı culling mesafeleri.
  - **F2** FPS/draw call göstergesi; **F10** 30 sn benchmark → CSV dosyası.
- **Build:**
  - `Below The City → Build → Windows / macOS / Linux`.
  - `Validate Project`: sahneler, Build Settings, URP, TMP, Resources, katmanlar, eksik script, kamera ve ses dinleyicisi, NavMesh, gölge bütçesi.
  - Komut satırı build'i (`-executeMethod ...BuildWindowsBatch`) ve `build_report.txt`.
- **Ayarlar menüsü:** iki sütun; grafik kalitesi, kamera sarsıntısı ve FPS göstergesi eklendi.

### Yapılamayanlar (dürüst durum)
1. **Standalone build alınamadı.** Bu ortamda Unity Editor yok; Unity indirme sunucularına erişim engelli. Build kullanıcının bilgisayarında tek menü komutuyla alınır (`Docs/BUILD.md`).
2. Unity'de oynanış testi ve Profiler ölçümü bekleniyor (`Docs/TEST_REPORT.md` listesi).
3. Karakterler hâlâ kapsül/kutu. Mixamo animasyonları kullanıcı hesabı gerektiriyor (`Docs/STUDENT_GUIDE_PART1.md` §4). Rubrik 7a bu yüzden "Good" sınırında.
4. Müzik ve efektler prosedürel sentez. İstenirse CC0 kayıtlarla değiştirilebilir; `AudioLibrary` üzerinden tek tek değiştirilebilir.

---

## PART 3 — District Zero & Final · 7 Aralık 2026 · ✅ Kod teslim edildi / ⏳ Unity doğrulaması bekliyor

### Eklenenler
- **Yeni sahne `BTC_DistrictZero`:** uçurumun üstünde 4 ada ve bir üst kat.
  - Bölümler: varış salonu (sarnıçtan), merkez meydan ve enerji çekirdeği, batı adası (çekilir köprü), doğu adası (makine bloğu + 2 Sentinel), kuzey üst kat (asansör).
  - Görsel: 70 kuleli silüet, turkuaz/altın ışık, sis, `VP_DistrictZero` post-process.
- **Mender (3. NPC türü):** müttefik robot, 5 durumlu FSM: Idle, Follow, NavigateToFault, Repair, Recharge.
  - Pil sistemi var; pil azalınca şarj istasyonuna gider.
  - Oyuncunun yakınındaki arızayı `EnergyNode.FaultRegistry` ile bulur.
  - E: uyandır, sonra bekle/takip et.
- **Sentinel güç sistemi:** Offline durumu (toplam 8 durum) ve `SentinelPowerLink`. Çekirdek muhafızları 2 hat onarılınca devreye girer.
- **Dual World Energy System (tam):** 3 düğüm, 3 farklı onarım yolu:
  - fizik: hücre taşı ya da fırlat → yuva
  - yapay zekâ: Mender onarır
  - konsol
- **Yüzey tepkileri** (`WorldCondition` + `WorldConditionActivator`):
  - Teslimattan sonra karartma: lambalar, neonlar ve tramvay durur.
  - Güç geri gelince her şey yeniden yanar.
  - Çekirdek uyanınca havai fişek ve festival ışıkları.
  - Vatandaş repliklerinin değişmesi.
- **Fizik ve etkileşim:** `EnergyCell` (taşı/fırlat/yuvaya kilitle), `EnergySocket` (trigger), `Lever`, `FlagMover` (köprü, kayıtlı), `MovingPlatform` (kinematik Rigidbody, oyuncuyu taşır), `Spinner`.
- **Görev 4–5:** Machines Below (bölgeye gir → Mender'i uyandır → node_A/B/C, sıra serbest) ve Wake the City (konsol → yüzey asansörü).
  - Önceden onarılmış düğümler otomatik geçilir (`MissionLogic.IsAlreadySatisfied`).
- **Final:** `EnergyCore` sekansı: bariyer, halkalar hızlanır, patlama VFX, `CityLightWave` ile şehir ışıkları dalga hâlinde yanar.
  - Ardından yüzeye dönüş, havai fişekler ve `CampaignEnding` → Victory ekranı.
- **VFX:** `VFXFactory`: kıvılcım, patlama, havai fişek (URP varsayılan partikül materyali).
- **Bağlantılar:**
  - Metro sarnıcının sonunda mühürlü "DISTRICT ZERO" kapısı (Station Zero bulununca açılır), dönüş noktası.
  - İstanbul'da `surface_return` doğma noktası (Galata).
- **Testler:** 25 → 35 EditMode testi.

### Bilinen riskler
1. **Unity'de derlenmedi.** En riskli kısımlar:
   - `SerializedObject` ile struct alt alanlarının ayarlanması (`condition.requiredFlag`).
   - Kinematik platformda CharacterController taşıma.
   - URP varsayılan partikül materyalinin bulunması.
2. Köprü ve asansör NavMesh'e dahil değil. Mender batı adasına ve üst kata gelmez; bu tasarım gereği, çünkü o düğümler onu gerektirmiyor.
3. Robotlar hâlâ placeholder gövdeli. Sesler PART 4'te eklenecek.

### Sonraki adım: PART 4
Ses (müzik + 3D), rigged modeller, kamera sarsıntısı, ışık bake, Profiler, standalone build, video planı, belgelerin son hâli.

---

## PART 2 — Living City · 7 Aralık 2026 · ✅ Kod teslim edildi / ⏳ Unity doğrulaması bekliyor

### Eklenenler
- **NPC yapay zekâsı:** ortak `StateMachine`, `NPCMotor` (NavMesh, takılma kurtarma, hız→animasyon), `NPCPerception` (görüş konisi + LOS + duyma).
  - **Civilian**, 6 durum: Idle, Wander, Observe, React, Return, Interact. 16 vatandaş ve görev NPC'si Kemal Usta.
  - **Sentinel**, 7 durum: Idle, Patrol, Investigate, Chase, Capture, Search, Return. Şüphe ölçeri, ekip alarmı, durum renkli görüş ışığı, ?/! ikonları.
- **Ses mekaniği:** koşma/iniş/metal zemin, fırlatılan kutu, korna, tarayıcı → `NoiseSystem`. HUD'da ses göstergesi.
- **Görev sistemi (ScriptableObject):** 3 görev, 11 hedef. Son Teslimat → Bilinmeyen Sinyal → Station Zero. İlerleme kayda yazılır.
- **Etkileşim:** E ile konuş/aç/al, Sol tık ile fırlat, Q ile sinyal tarayıcı, kapılar, gizli panel.
- **HUD:** görev paneli, telefon (Tab), bildirimler, sağlık + ses, minimap + tam ekran harita (M), GPS rotası, ekran işaretçisi, hedefte ışık sütunu, world-space istemler.
- **Metro (BTC_Metro):** gizlilik seviyesi; peron, tren, kolonlar, metal ızgaralar, 3 Sentinel, gizli panel, PART 3 için sarnıç girişi. İstanbul ⇄ Metro geçişi; dünya durumu korunur.
- **Checkpoint'ler (6) + kaybetme:** yakalanma veya denize düşme → Game Over → kontrol noktasından devam.
- **Kamera:** touchpad desteği; ok tuşlarıyla kamera, iki parmakla zoom, otomatik arkadan takip (Ayarlar'dan açılıp kapatılabilir).
- **Görsel:** Galata için magenta + altın aydınlatma, kırmızı köprü kuleleri, pembe pencere ışıkları, daha mavi deniz.
- **Testler:** 15 → 25 EditMode testi.

### Bilinen riskler (ilk derlemede kontrol et)
1. **Unity'de derlenmedi.** En riskli API'ler: NavMeshSurface editörde bake + asset kaydı, `RenderPipelineManager` ile minimap'te fog'u kapatma, TMP world-space metinleri.
2. Bake başarısız olursa `NavMeshBakeGuard` oyun başında NavMesh'i oluşturur ve Console'a uyarı yazar.
3. NPC ve araçlar hâlâ **placeholder** (kapsül ve kutu). Animator "Speed" parametresi bağlı; rigged model eklenince çalışır.
4. Minimap için `MinimapIcon` ve `MapHidden` katmanları gerekli; kurulum bunları otomatik ekler (32 katman sınırı içinde).

### Sonraki adım: PART 3 — District Zero
Yer altı şehri sahnesi, Mender (3. NPC türü, 5 durum), enerji düğümleri ve Dual World etkileri (yüzeyde ışıkların yanması, tramvayın çalışması), hareketli platformlar ve köprüler, fizik bulmacaları, Görev 4–5, Victory finali.

---

## PART 1 — Foundation & Istanbul · ✅ (Unity'de kurulum çalıştı: kullanıcı ekran görüntüleri)
Mimari, Bootstrap servisleri, input, kamera, oyuncu ve araç (tam kod), menüler, kayıt sistemi, İstanbul greybox, editör otomasyonu, 15 test.
