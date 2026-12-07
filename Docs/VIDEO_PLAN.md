# Oynanış videosu planı (2–3 dakika)

Rubrik kuralı: **videoda görünmeyen özellik puanlanmaz.** Bu plan her kriteri en az bir kez ekranda gösterir. Toplam ~2:50.

**Kayıt ayarları:**
- OBS veya Windows Game Bar (Win+G) kullan, 1080p 60 FPS.
- Kayıt **build** üzerinden yapılmalı, Editor'den değil (rubrik 10a). Kalite Yüksek.
- F2 göstergesi yalnızca 0:00–0:10 ve 2:30 sahnelerinde açık olsun.

| Zaman | Sahne / eylem | Gösterilen kriter | İpucu |
|---|---|---|---|
| 0:00–0:10 | Build'i aç, ana menü. Ayarlar: ses kaydırıcısı, grafik kalitesi, F2. | 3b menüler, 8b ses ayarı, 10a build | Menüde gezinmeyi bir kez gamepad veya klavyeyle yap (6c). |
| 0:10–0:25 | Yeni Oyun → garaj, telefon mesajı, görev paneli. Kamyonete yürü (F istemi). | 3c net hedef, 6a HUD, 6b world-space istem | Kamerayı duvara yaklaştır; kırpılmadığını göster (2c). |
| 0:25–0:45 | Kamyonetle Karaköy'e sür; GPS çizgisi minimapte. Korna (H) → vatandaşlar kaçar. | 5a araç fiziği, 1 Civilian React, 8a 3D motor sesi | Bir duvara hafifçe çarp: kamera sarsıntısı ve metal sesi (7b). |
| 0:45–0:55 | Kemal Usta'ya E → teslim. **Elektrik kesilir:** lambalar ve neonlar söner, tramvay durur. | Dual World (özgün mekanik), 1 Civilian Interact | F3'e basıp NPC durum etiketlerini 2 saniye göster (1b). |
| 0:55–1:10 | Galata: Q ile sinyal tarama, rampa ve merdiven. | 2b hareket, 5a raycast, 4 seviye | Zıplama ve koşma da görünsün. |
| 1:10–1:35 | Metro: Sentinel görüş konisi, ?→! simgesi ve alarm sesi. Kolon arkasına saklan, kutu fırlat → robot sese gider. | 1c görüş+LOS+duyma, 1b Investigate/Chase/Search, 5b fırlatma | Bir kez yakalan: Game Over → kontrol noktasından devam (3c kaybetme). |
| 1:35–2:05 | District Zero: Mender'ı uyandır. Hücreyi al, köprü kolunu çek, hücreyi yuvaya at. | 3. NPC türü (Mender), 5 fizik bulmacası, 7b kıvılcım VFX | Hücreyi **fırlatarak** yuvaya sok; bu fizik olarak daha etkileyici. |
| 2:05–2:20 | Doğu adası: Mender düğümü onarır. Asansör → üst konsol. 2 hat onarılınca güvenlik devreye girer. | Mender NavigateToFault/Repair, hareketli platform | Asansör sesi ve onarım çanı duyulsun. |
| 2:20–2:35 | Bariyer kalkar → çekirdek konsolu: halkalar hızlanır, patlama, şehir ışıkları dalga hâlinde yanar. | 7b VFX + kamera sarsıntısı, 7c post-processing | Kamerayı yukarı çevir; ışık dalgası görünsün. |
| 2:35–2:50 | Yüzey asansörü → Galata'da havai fişekler, final müziği → Victory ekranı. | 3c kazanma, 8a müzik geçişi | Son 2 saniyede F2: FPS değeri görünsün (10b). |

**Kurgu notları:** Yükleme ekranlarını kes. Hız çizgisi veya filtre ekleme, rubrik "ölçülü post-processing" istiyor. Altyazıyla her bölümün kriterini kısa bir etiketle yaz (ör. "NPC & AI: Sentinel FSM").
