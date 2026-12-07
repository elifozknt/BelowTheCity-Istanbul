# TEST_REPORT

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
