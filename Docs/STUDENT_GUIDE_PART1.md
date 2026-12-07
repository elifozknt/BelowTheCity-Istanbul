# PART 1 — Öğrenci Geliştirme Rehberi

Rubrik iki kural koyuyor: **"Gameplay code, especially NPC and AI logic, must be written by you"** ve **"Anything you cannot explain in the demo scores as Missing."**

Bu yüzden iş şöyle bölündü:

| Katman | Kimin | Dosyalar |
|---|---|---|
| Altyapı: state machine, save, sahne geçişi, ses, UI, event kanalları, input okuma, editör otomasyonu | Hazır (AI destekli). **Okuyup açıklayabilmen gerekiyor.** | `Scripts/Core`, `Save`, `Audio`, `UI`, `Events`, `Input`, `Editor` |
| Gameplay: yürüme, zıplama, araç sürüşü, binme/inme, güvenli çıkış | **Sen yazacaksın.** Metotların iskeleti ve adımları hazır. | `PlayerController.cs`, `VehicleController.cs`, `VehicleEnterExit.cs`, `Vehicle.TryGetExitPose` |
| PART 2–3: NPC FSM, algılama, görevler | **Tamamen sen yazacaksın.** Ben mimari, arayüz ve kod incelemesi sağlayacağım. | — |

Kodda `TODO(STUDENT)` geçen her metot senin. Projede `Ctrl+Shift+F → TODO(STUDENT)` ile hepsini listeleyebilirsin (toplam 13 adet).

Her bölümde sırasıyla şu var: **Ne yapacaksın**, **ipuçları**, **kabul testi** ve **demoda sorulabilecek sorular**. Bir bölümü bitirince Git'e kendi commit'ini at (örnek: `feat(player): camera-relative movement`). Rubrik "Clean Git history with meaningful commits" istiyor.

---

## §1 PlayerController (`Scripts/Player/PlayerController.cs`)

### 1.1 Akış (hazır)
`Update()` sırası: `UpdateGrounding → ComputeDesiredPlanarVelocity → Accelerate → RotateTowards → HandleJumpAndGravity → controller.Move(Velocity * dt)`. Yatay hız `planarVelocity`, dikey hız `verticalVelocity` olarak ayrı tutulur. Böylece zıplama yürümeyi bozmaz.

### 1.2 TODO 1 — Grounding
`controller.isGrounded` son `Move` çağrısının sonucunu söyler. Önceki kareyle karşılaştırıp "yere indi" anını yakala ve `Landed` event'ini tetikle. Bu event'i PART 4'te iniş sesi ve toz VFX'i dinleyecek.

### 1.3 TODO 2 — Kameraya göre yön
W tuşu dünyanın +Z'sine değil, **kameranın baktığı yöne** gitmeli. `cameraLook.Yaw` yalnızca yatay açıdır; pitch'i dahil etme, yoksa yukarı bakınca karakter yavaşlar.
- Kabul: Kamerayı 90° çevir, W'ya bas → karakter ekranın ilerisine gider.
- Kabul: Gamepad çubuğunu yarım it → yaklaşık yarım hız.

### 1.4 TODO 3 — İvme
`Vector3.MoveTowards` sabit ivme verir; `Lerp` ise kare hızına bağlıdır. Neden MoveTowards seçtiğini açıklayabilmelisin. Havadayken düşük ivme = az hava kontrolü.

### 1.5 TODO 4 — Dönme
`Mathf.SmoothDampAngle` açıları 359°→0° geçişinde doğru sarar. `Lerp` ile yazarsan karakter ters yönden döner; nedenini açıkla.

### 1.6 TODO 5 — Zıplama ve yerçekimi
- Zıplama hızı formülü: `v = sqrt(2·g·h)`. Burada `gravity` negatif olduğu için `Sqrt(h * -2 * g)` yazılır.
- **Coyote time:** Kenardan düştükten sonra kısa süre zıplamaya izin verir. **Jump buffer:** Yere inmeden hemen önce basılan zıplamayı hatırlar. Rubrik 2D track'te bunları "game feel" diye sayıyor; 3D'de de oyun hissini belirgin iyileştirir.
- Yerdeyken küçük negatif hız (`groundedStickVelocity`) karakteri rampaya yapıştırır. Bunu 0 yaparsan rampadan inerken karakter sekerek düşer; dene ve gözlemle.
- **Yokuş:** Galata'da 14°'lik iki rampa ve 0.25 m'lik basamaklar var. `CharacterController.slopeLimit` (45°) ve `stepOffset` (0.35 m) prefab'de ayarlı.
- Kabul: Rampaları yürüyerek ve koşarak çık/in; merdivenleri takılmadan çık; garaj duvarına koşunca titreme olmasın.

**Demo soruları:** `isGrounded` neden bazen titrer? `Time.deltaTime` nerede, neden çarpılıyor? Neden Rigidbody değil de CharacterController kullandın?

---

## §2 VehicleController (`Scripts/Vehicles/VehicleController.cs`)

### 2.1 Bilmen gerekenler
- **WheelCollider** gerçek bir silindir collider değildir; aşağı doğru bir raycast ve yay-amortisör sistemidir. Tork Newton·metre cinsindendir.
- Ağırlık merkezi (`centerOfMassOffset`) aşağı çekilmezse araç virajda devrilir. Sahne görünümünde sarı küre olarak çizilir (Gizmo).
- Arkadan itişli: `motor` ön tekerlerde false, arka tekerlerde true. Bunu Inspector'daki `Axles` dizisinden değiştirerek önden çekişi deneyebilirsin.

### 2.2 TODO A — Direksiyon
Hız arttıkça maksimum açı küçülür (`highSpeedSteerFactor`); yoksa 100 km/s hızda araç takla atar. `MoveTowards` ile direksiyon tuşa basınca anında değil, kademeli döner.

### 2.3 TODO B — Gaz / fren / geri vites
Tek eksenli bir durum makinesi kuruyorsun:

| Girdi | İleri gidiyor | ~0 km/s | Geri gidiyor |
|---|---|---|---|
| W | gaz | gaz | **fren** |
| S | **fren** | geri vites | geri gaz |
| yok | motor freni (idle brake) | motor freni (idle brake) | motor freni (idle brake) |

Hız sınırı: limiti aşınca `motorTorque = 0` yap.
- Kabul: Garajdan çık, 100+ km/s'e ulaşma; S ile dur; S'ye basılı tutunca geri git; tuşu bırakınca araç yavaşça dursun.

### 2.4 TODO C — El freni
`ApplyDriveAndBrakes`'ten **sonra** çalışır ve arka tekerlerin fren değerinin üstüne yazar. İsteğe bağlı drift: `sidewaysFriction` bir struct olduğu için önce kopyala, değiştir, sonra geri ata. Neden doğrudan `wheel.sidewaysFriction.stiffness = x` yazamadığını açıklayabilmelisin.

### 2.5 TODO D — Downforce
Hıza orantılı aşağı kuvvet. `AddForce`'u neden `FixedUpdate` içinde çağırıyoruz?

**Demo soruları:** WheelCollider ile Rigidbody nasıl etkileşir? Neden `FixedUpdate`? Hız göstergesi neden her karede değil de event ile güncelleniyor?

---

## §3 Araca binme / inme

### 3.1 TODO F — En yakın aracı bul (`VehicleEnterExit.FindNearestVehicle`)
`OverlapSphereNonAlloc` her karede yeni dizi oluşturmaz, bu yüzden çöp üretmez. Rubrik Basic seviyesinde "Find calls every frame" kötü örnek olarak geçiyor. Arayüz (`IDrivable`) sayesinde taksi ve kamyonet aynı kodla çalışır.

### 3.2 TODO G — Bin
`TryEnter` başarısız olabilir (araç dolu). Mod değişimini `DriverModeSwitcher` yapar: oyuncuyu gizler, koltuğa bağlar, input map'ini ve kamerayı değiştirir, HUD event'ini yayınlar.

### 3.3 TODO H + E — İn ve güvenli çıkış
`Vehicle.TryGetExitPose`: Sırayla her çıkış noktasında `CheckCapsule` (bir şey var mı?) ve aşağı `Raycast` (zemin var mı, su değil mi?) kontrolü yapılır. Gizmo'lar seçili araçta yeşil kapsülleri gösterir.
- Kabul: Aracı sol tarafı duvara dayalı park et → F → sağdan in. İki taraf da kapalıysa inilemez. 8 km/s üstünde inilemez. İskele kenarında suya inilemez.

**Demo soruları:** `CheckCapsule` ile `OverlapSphere` arasındaki fark ne? Oyuncu araçtayken CharacterController neden kapatılıyor?

---

## §4 Karakter modeli ve animasyon (Mixamo)
1. https://www.mixamo.com → ücretsiz Adobe hesabı → bir karakter seç → **Download**: FBX for Unity, **With Skin**.
2. Animasyonlar: `Idle`, `Walking`, `Running`, `Jump` → her biri **Without Skin**, **In Place** işaretli.
3. Dosyaları `Assets/_BelowTheCity/Models/Characters/` içine koy. Ham indirmeleri saklamak istersen `_RawMixamo/` alt klasörünü kullan; bu klasör `.gitignore`'da.
4. Her FBX → Inspector → **Rig: Humanoid** → Apply. Animasyon FBX'lerinde: Avatar Definition = *Copy From Other Avatar* (karakterin avatarı), Animation sekmesinde **Loop Time** açık (Jump hariç). Klip adlarında `idle`, `walk`, `run`, `jump` geçmeli.
5. Menü: **Below The City → Animation → Assign Locomotion Clips (Mixamo)**. Klipler blend tree'ye yerleşir; eşik değerleri `SO_PlayerMotor`'daki yürüme/koşu hızlarından okunur.
6. `Player` prefab'ini aç → `Visual` altındaki `Body_Placeholder` ve `Facing_Placeholder`'ı sil → karakter modelini `Visual` altına sürükle → modelin Animator'ünü kaldır → `Visual` üzerindeki Animator'e **Avatar** olarak modelin avatarını ata.

> **Mixamo lisansı:** Adobe'nin SSS'sine göre karakter ve animasyonlar ticari oyunlarda telifsiz kullanılabilir, ancak ham dosyaları ayrı olarak yeniden dağıtamazsın. Git deposunu **private** tut. Repo public olacaksa FBX'leri LFS'te bile tutma.

## §5 Galata Kulesi — özgün Blender modeli (isteğe bağlı, PART 4 polish)
Sahnedeki `GalataTower_Greybox` silindir ve koni parçalarından oluşur. Daha iyi bir model için şu adımları izle (birebir kopya değil, stilize ve özgün olsun):
1. Blender → Cylinder (32 kenar, r=4.5, h=22) → üst kısımda **Inset + Extrude** ile balkon halkası.
2. Pencereler: üst bölümde 16 adet dikdörtgen yüz seç → Inset → Extrude −0.2. Pencere yüzlerine ayrı materyal slotu ver (emission için).
3. Çatı: Cone (32 kenar, r=5, h=9) + tepede küçük küre.
4. UV: Smart UV Project → ambientCG'den CC0 taş dokusu (Sayfa: ASSET_CREDITS).
5. Export: FBX, Apply Transform, +Y Up / −Z Forward. Unity'de: Scale Factor 1, Generate Colliders kapalı. Collider olarak greybox'taki Capsule'ü bırak.

## §6 Kod inceleme kontrol listesi (her TODO sonrası)
- [ ] Console'da hata ya da uyarı yok.
- [ ] `Update` içinde `Find`, `GetComponent` veya `new` yok.
- [ ] Sihirli sayı yok: değerler `SO_PlayerMotor` / `SO_Vehicle_*` içinde.
- [ ] Metot 30 satırı geçmiyor; geçiyorsa böl.
- [ ] Kabul testleri geçti ve kısa bir video çekildi (demo için).
- [ ] Commit mesajı ne yapıldığını söylüyor.
- [ ] "Bu satırı neden yazdım?" sorusuna her satır için cevap verebiliyorum.

Bitirdiğin dosyaları gönder; şartnameye uygunluk ve hatalar için satır satır inceleme yapacağım.
