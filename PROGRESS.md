# PROGRESS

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
