# Canlı demo — olası kod soruları ve kısa cevaplar

Rubrik: "demoda açıklanamayan özellik Missing sayılır." Her cevabın yanında açman gereken dosya var.

### NPC & AI
1. **FSM nasıl çalışıyor?**
   - `AI/StateMachine.cs`: her durum bir `IState` (`Enter/Tick/Exit`); `ChangeState` önce `Exit`, sonra `Enter` çağırır ve `TimeInState` süresini sıfırlar.
   - Beyin sınıfları (`SentinelBrain`, `CivilianBrain`, `MenderBrain`) kararları verir; durum sınıfları küçük tutulur.
   - Bu mantık birim testli (`StateMachineTests`).
2. **Sentinel oyuncuyu nasıl görüyor?**
   - `NPCPerception.CheckSight` üç kontrol yapar: mesafe ≤ `viewDistance`, açı ≤ `viewAngle/2` ve gözden oyuncuya atılan `Physics.Linecast` duvara çarpmıyor (LOS).
   - Görülünce şüphe ölçeri dolar; %100'de Chase'e geçer.
3. **Duyma?**
   - `NoiseSystem.Emit` her sesi (adım, iniş, fırlatılan kutu, korna, tarayıcı) yarıçapıyla yayınlar.
   - `NoiseSystem.CanHear` mesafe ≤ yarıçap × duyma çarpanı kontrolü yapar (birim testli). Sentinel sesi duyunca Investigate'e geçer.
   - `AlertNetwork`, alarmı yakındaki diğer Sentinel'lere iletir.
4. **NPC neden takılmıyor?**
   - `NPCMotor.DetectStuck`: 1,5 sn hareket yoksa yeni hedef örnekler ve yolu yeniden hesaplar.
   - `UnstuckCount` sayacı F3 etiketinde görünür.
5. **Mender neyi farklı yapıyor?** Müttefiktir ve 5 durumu var: Idle, Follow, NavigateToFault, Repair, Recharge.
   - `EnergyNode.FaultRegistry` ile oyuncuya yakın arızayı bulur ve onu onarır.
   - Pil seviyesi düşünce şarja gider (`MenderStates.cs`).

### Oyuncu, kamera, fizik
6. **Neden CharacterController?** Merdiven ve rampa için `stepOffset` ve `slopeLimit` hazır gelir. Coyote time ve zıplama tamponu `PlayerController` içinde.
7. **Kamera duvardan neden geçmiyor?** Yürürken `CinemachineThirdPersonFollow.AvoidObstacles`, araçta `CinemachineDeoccluder` kullanılıyor. Oyuncu ve su katmanları bu kontrolden hariç tutuluyor.
8. **Fizik etkileşimleri?**
   - `EnergyCell` bir Rigidbody: alınır, fırlatılır; `EnergySocket` trigger'ına girince kilitlenir.
   - `MovingPlatform` kinematik çalışır ve üstündeki CharacterController'ı aynı miktarda taşır.
   - Araçlar `WheelCollider` kullanır.

### Mimari
9. **Sistemler birbirini nasıl bilmeden konuşuyor?**
   - ScriptableObject event kanalları (`Events/*ChannelSO`), C# event'leri ve `MissionEvents.Report(tip, id)`.
   - Örnek: ses kodu oyun koduna hiç dokunmaz; `GameAudioDirector` olayları dinleyip ses çalar.
10. **Dual World nasıl çalışıyor?**
    - `WorldStateManager` onarılan düğümleri ve bayrakları tutar (kayda yazılır).
    - `WorldCondition` saf veridir: bayrak, yasak bayrak, güç durumu ve en az düğüm sayısı (birim testli).
    - `WorldConditionActivator`, yüzeydeki ışıkları ve tramvayı yalnızca olay geldiğinde günceller.
11. **Kayıt sistemi güvenli mi?** `SaveManager` önce `.tmp` dosyasına yazar, sonra asıl dosyayı değiştirir; yazma yarıda kalırsa eski kayıt bozulmaz. JSON gidiş-dönüşü testli.
12. **Görevler veriden mi geliyor?** Evet: `MissionDefinition` (ScriptableObject) hedefleri tutar, `MissionManager` eşleştirir. Sırasız onarılan düğümler `MissionLogic.IsAlreadySatisfied` ile otomatik geçilir.

### UI, ses, performans
13. **HUD her kare mi güncelleniyor?** Hayır. Görev, sağlık ve hız olayla güncellenir. Kare başına çalışanlar yalnızca solan efektler ve 5 Hz'lik mesafe yazısı.
14. **3D ses?** `AudioManager` 16 sesli bir havuz kullanır; `Sfx.Play(id, pozisyon)` tek satırla çağrılır. Motor, korna, kıvılcım ve asansör döngüleri `spatialBlend = 1`.
15. **Performansı nasıl ölçtün?**
    - F2 göstergesi ProfilerRecorder ile draw call ve batch sayılarını okur. F10, 30 sn ölçüp CSV yazar (ortalama ve %1 düşük FPS); `FrameStats` birim testli.
    - Ayrıca Profiler ekran görüntüleri var (`Docs/BUILD.md` C bölümü).
16. **Hangi optimizasyonlar var?**
    - Static batching, SRP Batcher ve GPU instancing.
    - Nokta ışıklarda gölge yok; katman bazlı culling mesafeleri.
    - Kalite ön ayarları; kare başına bellek ayırmayan kod (otomatik lint ile kontrol edildi).
17. **Assetler nereden?** Dokular ve sesler projede Python ile üretildi (`tools/gen_textures.py`, `tools/gen_audio.py`, CC0). Hazır şablon yok (`Docs/ASSET_CREDITS.md`).
