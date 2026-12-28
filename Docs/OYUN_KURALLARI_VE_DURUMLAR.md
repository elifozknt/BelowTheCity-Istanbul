# Oyun kuralları, durumlar ve kim ne yaptı

Bu belge, hocanın demoda sorduğu dört soruya cevap verir:
1. Ana karakter nasıl hareket ediyor?
2. Oyunun kuralları neler?
3. Hangi durumlar (state) var, birinden diğerine nasıl geçiliyor?
4. Hangi kısımları kim yaptı?

Satır ve dosya adları, kodda nereye bakılacağını gösterir.

---

## 1. Ana karakterin hareketleri (Ahmet Hoca)

Karakter **MetaPerson Creator** ile yapıldı (Humanoid iskelet). Animasyonlar **Mixamo**'dan alındı. Hareketi kod yapar, animasyon sadece görüntüdür.

| Hareket | Tuş | Nasıl çalışıyor | Dosya |
|---|---|---|---|
| Durma / yürüme / koşma | WASD, Shift | Animator **blend tree**: `Speed` parametresi 0 → Idle, 1,9 m/s → Walking, 6,2 m/s → Running. Hız, karakterin gerçek hızından gelir, kayma olmaz. | `BTCAssetFactory.Part6Teacher.cs` (`CreateTeacherController`), `PlayerAnimatorBridge.cs` |
| Zıplama | Space | `Jump` tetikleyicisi → **Airborne** durumu (Mixamo "Falling Idle"). Yere inince `Grounded` → yürümeye döner. Coyote time ve jump buffer: kenardan düştükten 0,12 sn sonra bile zıplanır. | `PlayerController.cs` (`HandleJumpAndGravity`) |
| Havada yön verme | Space + W | Havada ivme 10 m/s² (yerde 20). Inspector'dan ayarlanır: `SO_PlayerMotor` → Air Acceleration. | `SO_PlayerMotor.asset` |
| Eğilme (gizlice yürüme) | X | Yavaş (1,3 m/s), ayak sesi %30, robotlar seni görüş mesafelerinin sadece %55'inden görür. Shift ya da Space ayağa kaldırır. Mixamo "Crouched Walking" + "Crouch Idle" varsa onlar oynar. | `PlayerController.cs` (`SetCrouch`), `NPCPerception.cs` satır 78, `SO_PlayerMotor` |
| Yuvarlanma | C | Kısa sürede hızlı kaçış, o sırada hasar almaz. Mixamo yuvarlanma klibi varsa o oynar, yoksa gövde kodla eğilir. | `PlayerAbilities.cs` (`DodgeRoutine`), `PlayerAnimatorBridge.PlayRoll` |
| Yumruk | B | Mermi harcamaz, yakın mesafe (1,6 m), 35 hasar: bir muhafız 3 yumrukta düşer. Silahtan çok daha sessiz (6 m). Mixamo "Cross Punch" klibi oynar. Vurulan geri savrulur; siviller bağırıp kaçar (canları yok, ölmezler). | `PlayerAbilities.cs` (`PunchRoutine`), `PlayerAnimatorBridge.PlayPunch` |
| Nişan alma | Sağ tık | Kollar kodla silaha doğru bükülür (iki kemikli IK). | `ArmAim.cs` |
| Araba sürme | F | Oturma pozu kodla kurulur: kalça koltuğa, eller direksiyona, ayaklar pedala. | `SeatedPose.cs` |
| Kol ve bacak açıklığı | — | Mixamo yürüyüşü ince bir manken için yapılmış. Kollar gövdeye sürtmesin diye 9°, ayaklar çarpışmasın diye 2° açılır. Inspector'dan ayarlanır. | `LimbSpacing.cs` |

**Paytak yürüme neden oldu, nasıl düzeldi:** MetaPerson modelinde bacaklar hafif açık, ayak uçları 22° dışa dönüktü. Unity bunu "normal duruş" sandığı için her animasyonu ördek yürüyüşüyle oynattı. Kurulum artık modelin dinlenme pozunda bacakları düz, ayak uçlarını önde kaydediyor (`StraightenTeacherLegs`).

---

## 2. Oyunun kuralları

| Kural | Değer | Nereden ayarlanır |
|---|---|---|
| Oyuncunun canı | 150 | `PlayerHealth` (Inspector) |
| Can **kendiliğinden dolmaz**. İlk yardım çantası (+40), erzak sandığı ödülü ya da yeniden başlama doldurur. | regenPerSecond = 0 | `PlayerHealth` |
| Robot yakalarsa | 100 hasar (çoğu zaman yakalanma = Game Over) | `SO_Sentinel` → captureDamage |
| Yüksekten düşme | Hız eşiğini aşarsa hasar | `PlayerHealth` |
| Boğaz'a düşme | Ölüm yok: karakter veya araç en yakın kıyıya geri konur | `WaterRescue` |
| 5. bölüm kaçışı | 150 saniye | Görev verisi |
| Ateş etmek ses çıkarır | Siviller kaçar, bekçiler bakmaya gelir | `WeaponDefinition` → noiseRadius |
| Hızlı araba | 18 km/s üstü ve 9 m'den yakınsa siviller kaçar | `SO_Civilian` |

### 5 görünüm + 5 silah kaplaması (ana menü ve duraklatma ekranındaki STİL paneli, oyunda L tuşu)
Silah kaplamaları: Mat siyah, Krom, Altın, Kamuflaj, Neon mor (`GunSkin.cs`, `StylePicker.cs`). Dünya görünümleri: Gün batımı (sahnenin kendi ışığı), Gündüz, Gece, Neon, Sisli sabah. Güneşi, ortam ışığını, sisi, gökyüzünü ve renk ayarını değiştirir. Seçim kaydedilir. Yer altı sahneleri kendi ışığını korur. Silahların ışık şeritleri seçilen görünümün rengine bürünür. Dosyalar: `WorldLook.cs`, `GunAccent.cs`.

### Silah dükkânı (K tuşu ya da Esc → soldaki panel)
Para birimi **itibar** (altın para simgesi): yan işler, erzak sandıkları ve her yenilen düşman (+25) verir. Satılanlar: Ürünler resimli kartlar: Tüfek 300 (varsa 2 şarjör), Cephane +60 80, El bombası ×2 100, Zırh +50 120, İlk yardım +50 can 100, Altın mermi +%15 hasar 250. Resimler kurulumda her ürünün 3D modelinden çekilir (`BTCAssetFactory.Part11Shop.cs`). Parası yetmeyen kart soluk görünür. Dosya: `WeaponShop.cs`.

### 5 silah (1 – 5 tuşları; sağ alttaki küçük silah butonu, T ile 5 silah açılır; Esc → SİLAH SEÇ kartları)
Hepsi baştan senin. | 1 Tabanca: dengeli, 34 hasar | 2 Tüfek: otomatik, 24 hasar | 3 Keskin nişancı: tek atış, 150 hasar | 4 Pompalı: 8 saçma × 16 hasar, 32 m menzil, yakında tek atışta düşürür | 5 Hafif makineli: saniyede 14 mermi, 13 hasar, hareket ederken iyi |
Saçmalı atış: her saçma ayrı ışın (`PlayerWeapon.TryFire`, `WeaponDefinition.pellets`). Modeller: `BuildShotgun`, `BuildSMG` (`BTCAssetFactory.Part8.cs`).

### Karakter
Yaka kartı kaldırıldı. Güneş gözlüğü isteğe bağlı: STİL → KARAKTER → Gözlük (gözlerin önünde durur, `AccessoryToggle.cs`).
Binalardan geçme düzeltmesi: animasyonlardaki ileri hareket artık pozun içine gömülmüyor; beden çarpışma kapsülünden ayrılıp duvara girmiyor (`BTCAssetFactory.Part6Teacher.cs`, `lockRootPositionXZ = false`).

### Silahlar (eski 1 / 2 / 3 açıklaması)

Her silah bir **ScriptableObject** (`ScriptableObjects/Combat/WPN_*.asset`). Değerler Inspector'dan değişir.

| Tuş | Silah | Hasar | Bekçi (100 can) | Paralı asker (140 can) | Özellik |
|---|---|---|---|---|---|
| 1 | Tabanca | 34 | **3 atış** | 5 atış | Başta var. Mermi bitince yavaşça yedek bulur. |
| 2 | Tüfek | 24 | 5 atış (otomatik) | 6 atış | Erzak sandığından çıkar. |
| 3 | Keskin nişancı tüfeği | 150 | **Tek atış** | **Tek atış** | Başta var. Yavaş (1,1 sn), şarjörde 5 mermi. |

Kafaya isabet 2,5 kat hasar verir. Menzilin son %40'ında hasar yarıya kadar düşer (`CombatMath.Falloff`).

---

## 3. Durumlar (State Machine)

### Oyunun genel durumu: `GameStateMachine.cs`

```
Boot → MainMenu → Loading → Playing ⇄ Paused
                              Playing → GameOver → Loading (tekrar dene)
                              Playing → Victory  → Loading (ana menü)
```
Kural tablosu `GameStateMachine.cs` satır 36–43'te. Örnek: oyun bittiyse (GameOver) duraklatma açılamaz, sadece yeniden yüklenir. Tek yönetici `GameManager` olduğu için menüler kendi başına durum değiştiremez.

### Nöbetçi robot (Sentinel): `SentinelStates.cs`, 9 durum

| Durum | Ne yapar | Ne zaman çıkar |
|---|---|---|
| Idle | Bekler | Kısa süre sonra devriyeye |
| Patrol | Noktalar arasında dolaşır | Ses duyarsa → Investigate, görürse şüphe dolar |
| Investigate | Sesin geldiği yere gider | Bir şey bulamazsa → Search |
| Chase | Oyuncuyu kovalar (4,8 m/s) | Yaklaşırsa → Capture, kaybederse → Search |
| Capture | 1,5 m'de 0,7 sn kalırsa yakalar | 100 hasar |
| Search | Son görülen yerin etrafını arar | Bulamazsa → Return |
| Return | Devriye yoluna döner | → Patrol |
| Stunned | Ateş edilirse 12 sn kapanır (sadece District Zero) | Süre bitince → Search |
| Offline | Enerji hattı kesilince kapanır | Hat gelince → Idle |

**Görme:** menzil 13 m + açı 95° + **Raycast** (arada duvar varsa görmez): `NPCPerception.cs` satır 78, 83, 86. **Şüphe ölçeri:** görünce saniyede 0,9 dolar, görmeyince 0,25 azalır. %100 olunca Chase başlar. **Duyma:** `NoiseSystem` (ayak sesi, araba, silah). **Haber verme:** kovalamaya başlayan robot 25 m içindeki robotlara haber verir (`SentinelBrain.cs` satır 222, `alertRadius`).

### Sivil: `CivilianStates.cs`, 6 durum
Idle → Wander (dolaşır) → Observe (merakla bakar) → React (silah ya da hızlı araba görünce kaçar) → Return (sakinleşip yerine döner). Interact: görev konuşması.

### Mender (dost robot): `MenderStates.cs`, 6 durum
Idle → Follow (oyuncuyu izler) → Navigate (hatta gider) → Repair (7 sn onarır, robotlar onu rahatsız eder) → Recharge.

### Silahlı düşman: `EnemyBrain.cs`, 4 durum
Guard (nöbet) → Alert (ses ya da görüş) → Combat (yaklaşıp ateş eder) → Dead (cephane bırakır).

---

## 4. Kim ne yaptı

> **Not:** Bu bölüm dürüst olmalı. Hoca "anlatamadığın kısım sıfır puan" diyor. Kod yapay zekâ ile yazıldıysa bu söylenmeli ve anlatılabilmeli. Şartname yapay zekâ kodunu "anladığın sürece" kabul ediyor, ama "oyun kodu, özellikle NPC/AI mantığı senin olmalı" da diyor. Bu konuyu hocaya açıkça sorun.

### Temel oyun (ilk sürüm)
- Hikâye, 5 bölüm ve görev akışı
- İstanbul / Metro / District Zero sahneleri
- NPC türleri ve durum makineleri (Sentinel, sivil, Mender, silahlı düşman)
- Araba sürme, sesler, menüler, kurulum araçları

### Sonradan eklenenler ve düzeltmeler (Claude yapay zekâ desteğiyle yazıldı, anlaşılıp oyunda test edildi)
| Ne | Neden | Dosya |
|---|---|---|
| Ahmet Hoca karakteri (MetaPerson + Mixamo kurulumu) | Ana karakter hocaya benzesin | `BTCAssetFactory.Part6Teacher.cs` |
| Paytak yürüme düzeltmesi (dinlenme pozu + kol/bacak açıklığı) | Animasyon Mixamo'da düzgün, oyunda bozuktu | `Part6Teacher.cs` → `StraightenTeacherLegs`, `LimbSpacing.cs` |
| 3. silah (keskin nişancı) ve 1/2/3 ile değiştirme | Hocanın isteği: tek atış ve 3 atış silahlar | `PlayerWeapon.cs`, `WPN_PlayerSniper.asset` |
| Detaylı silah modelleri (ray, holografik nişangâh, dürbün, ışık şeritleri) | Silahlar sade kutulardı | `BTCAssetFactory.Part8.cs` (`BuildGun`, `BuildSniper`) |
| 5 görünüm (gündüz, gece, neon…) | Oyuncu seçip oynayabilsin | `WorldLook.cs`, `GunAccent.cs`, `SettingsMenuController.cs` |
| Silah dükkânı (K) | Tüfeği ve cephaneyi itibarla satın alabilmek | `WeaponShop.cs`, `PlayerAbilities.cs` (düşman başına +25 ★) |
| Yumruk (B) | Mermi bitince de dövüşebilmek, sessiz saldırı | `PlayerAbilities.cs`, `PlayerInputReader.cs`, `BTCAssetFactory.Part6Teacher.cs` |
| Eğilerek gizlice yürüme, yuvarlanma animasyonu | Karaktere işe yarar özellik: 3. bölümde robotlardan saklanmak | `PlayerController.cs`, `NPCPerception.cs`, `PlayerAnimatorBridge.cs` |
| Canın kendiliğinden dolmasının kaldırılması | Hocanın geri bildirimi | `PlayerHealth.cs` |
| Havada yön kontrolü | Space + W ile ileri gitmiyordu | `SO_PlayerMotor.asset` |
| Arabada oturma pozu, arabadan ateş | Kafa tavandan çıkıyordu, atış yönü belli değildi | `SeatedPose.cs`, `DriveBy.cs` |
| Hız göstergesi düzeltmesi | Bağlantı kopuktu, görünmüyordu | `BTCAssetFactory.cs` |
| Robotların ateşle kapanması (stun), asansör, ışıklar | 3. ve 4. bölüm oynanabilirliği | `SentinelStates.cs`, `MovingPlatform.cs` |

*(Bu listeyi kendi bildiğin gerçek duruma göre düzelt. Bir satırı sen yazmadıysan "ben yaptım" deme.)*
