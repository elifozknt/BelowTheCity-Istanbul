# PROGRESS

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
