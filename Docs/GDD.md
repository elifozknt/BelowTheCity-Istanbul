# GDD — Below The City: İstanbul (taslak v0.3, PART 3)

**Slogan:** Every city has another city beneath it.
**Tür:** Third-person açık bölge keşif, araç sürüşü, gizlilik ve bulmaca macerası · tek oyunculu · 5–10 dk (ders teslimi)
**Ton:** Merak uyandırıcı ve sinematik; korku değil. Gün batımı İstanbul'u ↔ turkuaz-altın ışıklı yeraltı teknoloji şehri.

## Hikâye
Kurye Deniz, mesainin son teslimatında üzerinde adres olmayan bir paket alır. Paket bilinmeyen bir telefon sinyaliyle titreşir. Sinyal Galata'dan Taksim'e uzanır ve hiçbir haritada olmayan bir metro istasyonuna, Station Zero'ya çıkar. Tarihi sarnıçların altında, şehrin enerjisini yüzyıllardır taşıyan unutulmuş bir şehir uyumaktadır: District Zero.

## Dünyalar
| Yer üstü — Cinematic Istanbul | Yer altı — District Zero |
|---|---|
| ~210×150 m oynanabilir alan: Karaköy sahili ve iskele, Galata tepesi (rampa ve merdiven), Taksim Meydanı ve metro, garaj | Terk edilmiş metro → sarnıç → endüstriyel tesis → gizli şehir → enerji çekirdeği |
| Pembe/mor/turuncu gün batımı, neon Türkçe tabelalar, ıslak asfalt, vapur, tramvay | Turkuaz/altın/elektrik mavisi, hareketli platformlar, köprüler, robotlar |

## Özgün mekanik: Dual World Energy System
Yer altında onarılan her enerji hattı yüzeyi değiştirir: sokak ışıkları ve neonlar yanar, tramvay hareket eder, metro kapıları açılır, sivil NPC'ler farklı rutinlere geçer, yeni görevler açılır. Durum sahneler arasında korunur ve kaydedilir.

## Görevler
| # | Görev | Bölge | Rubrikteki karşılığı |
|---|---|---|---|
| 1 | The Last Delivery: kamyonetle teslimat, GPS rotası | Garaj → Karaköy | Araç fiziği, HUD, GPS |
| 2 | Unknown Signal: Galata'da sinyal tarama | Galata | Raycast etkileşimi, tarayıcı |
| 3 | Station Zero: metro ve gizli geçit | Taksim metro | Trigger, sahne geçişi |
| 4 | Machines Below: Sentinel'lerden kaçış, düğüm onarımı, Mender eşliği | District Zero | NPC AI (25 puan), fizik objeleri |
| 5 | Wake the City: çekirdeği etkinleştir | Çekirdek → yüzey | Victory, Dual World |

**Kaybetme:** Sentinel yakalarsa veya sağlık biterse Game Over olur ve oyun son kontrol noktasından devam eder.
**Kazanma:** Çekirdek etkinleşir ve İstanbul yeniden aydınlanır.

## NPC türleri
- **Civilian:** Idle, Wander, Observe, React, Return, Interact. Tehlikeye tepki verir ve kaçar.
- **Sentinel:** Idle, Patrol, Investigate, Chase, Capture, Search, Return. Görüş konisi, LOS ve duyma kullanır, diğer Sentinel'leri alarma geçirir.
- **Mender:** Idle, Follow, NavigateToFault, Repair, Recharge. Müttefiktir, pil ile çalışır.
- **Sentinel (District Zero):** çekirdek muhafızları Offline başlar; 2 hat onarılınca güvenlik açılır.

## District Zero akışı (Görev 4–5)
Varış → Mender'i uyandır → 3 hat (sırası serbest): batı (hücre + köprü kolu), doğu (Mender onarır, Sentinel'lerden kaçın), kuzey (asansör + konsol) → bariyer kalkar → çekirdek → ışık dalgası → yüzey asansörü → İstanbul'da havai fişek → Victory.

## Kontroller
Klavye: WASD hareket, fare kamera, Shift koşma, Space zıplama, F araca binme/inme, E etkileşim, Q tarayıcı, Tab telefon, M harita, Esc duraklatma.
Araçta: W/S gaz/fren-geri, A/D direksiyon, Space el freni, H korna, F inme.
Gamepad: sol çubuk/sağ çubuk, A zıplama, Y binme/inme, X etkileşim, RT/LT gaz/fren, B el freni, Start duraklatma.
