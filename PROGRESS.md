# PROGRESS

## PART 1 — Foundation & Istanbul · 7 Aralık 2026 · ✅ Kod teslim edildi / ⏳ Unity doğrulaması bekliyor

### Tamamlanan
- Mimari: 3 asmdef, Bootstrap servisleri, `GameStateMachine` (test edilebilir), event kanalları, interface'ler.
- Input System asset'i (Global/Player/Vehicle haritaları, klavye + gamepad).
- Kamera: on-foot ThirdPersonFollow (engelden kaçınma) + araç kamerası (Deoccluder), mod geçişi.
- Oyuncu ve araç **iskeletleri** ve plumbing'i: yer değiştirme, mod geçişi, HUD event'i, motor sesi, tekerlek görselleri.
- Menüler: Ana Menü, Ayarlar (4 ses kanalı, hassasiyet, Y ters, tam ekran), Emeği Geçenler, Pause, Game Over/Victory.
- Save/Load (JSON, atomik yazma), sahne geçişi (fade), WorldState (Dual World altyapısı).
- Editör otomasyonu: tek tıkla katmanlar, ~45 placeholder PBR materyal, skybox, post-processing, lighting settings, prefab'ler, iki sahne, build settings, Mixamo klip atayıcı.
- İstanbul sahnesi (greybox): Karaköy sahili, iskele, vapur, Galata tepesi (rampa ve merdiven) ve kule, Taksim ve metro girişi, garaj, 5 bina bloğu, neon Türkçe tabelalar, tramvay, sokak lambaları, uzak silüet, jenerik asma köprü, sınırlar, ışık ve yansıma probları.
- 15 EditMode testi, belgeler.

### Öğrencide bekleyen (PART 2'ye geçmeden önce)
- [ ] `TODO(STUDENT)` 1–5 PlayerController · A–D VehicleController · E Vehicle · F–H VehicleEnterExit
- [ ] Mixamo karakter ve klipler (STUDENT_GUIDE §4)
- [ ] BTC_Mixer (SETUP §4), ışık bake (SETUP §6)
- [ ] TEST_REPORT smoke test tablosunu doldur
- [ ] Her TODO grubu için kendi commit'in

### Bilinen riskler (ilk derlemede kontrol et)
1. **Cinemachine 3 alan adları:** Kamera ayarları `SerializedObject` yoluyla yapılıyor; adı bulunamayan alan derleme hatası vermez, kurulum sırasında Console'a `[BTC Setup] ... Set it manually` uyarısı yazar. Bu durumda CM_OnFoot → Third Person Follow → *Avoid Obstacles* ayarlarını elle aç.
2. **Paket sürümleri:** Kod Cinemachine 3.x, Input System 1.x, URP 17.x ve Unity 6 TMP (ugui 2.x) API'lerini kullanıyor. Cinemachine 2.x kurulursa derlenmez.
3. **Active Input Handling** eski Input Manager'a ayarlıysa input çalışmaz.
4. TMP Essentials içe aktarılmadıysa kurulum durur (bilinçli olarak).
5. TODO'lar doldurulana kadar 1–3 "field is never used" uyarısı normaldir.

### Kaldığım nokta / sonraki adım
**PART 2 — Living City:** NavMeshSurface bake, Civilian ve Sentinel NPC'leri (öğrencinin yazacağı FSM'ler için mimari, `NPCStateMachine` arayüzü, `NPCPerception` şablon ve debug Gizmo altyapısı), ScriptableObject görev sistemi (`MissionManager`, Görev 1–3), minimap ve tam ekran harita, GPS rota çizgisi, telefon terminali, raycast etkileşimi ve world-space istemler, checkpoint'ler, metro geçişi.
