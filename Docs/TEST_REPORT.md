# TEST_REPORT

## PART 3 — 7 Aralık 2026

### Gerçekten yapılanlar (Unity dışında)
| Test | Araç | Sonuç |
|---|---|---|
| 124 C# dosyasının sözdizimi | tree-sitter C# | ✅ 0 hata |
| MonoBehaviour / SO sınıf adı = dosya adı | Python | ✅ |
| Editörün bağladığı 170 serialized alan adı runtime'da var mı | Python regex | ✅ (yalnızca Cinemachine/TagManager alanları dışarıda, beklenen) |
| PART 3 saf mantığı (`WorldCondition`, `MissionLogic`) gerçek derleme + çalıştırma | Mono `mcs` + küçük NUnit taklidi, Unity'siz | ✅ 9/10. 10. test (`Clone`) Unity'nin `JsonUtility`'sine ihtiyaç duyduğu için orada çalışmadı; Unity Test Runner'da çalıştırılmalı |

### Yapılmayanlar (Unity Editor gerekli)
Derleme, 35 EditMode testi, NavMesh bake (3 sahne), oynanış, build.

### Manuel oynanış testi (PART 3)
| # | Adım | Beklenen | ☐ |
|---|---|---|---|
| 1 | Görev 1'i bitir, Galata'ya bak | Lambalar ve neonlar sönük, tramvay durmuş, vatandaşlar kesintiden bahsediyor | ☐ |
| 2 | Metro sarnıcının sonundaki kapı | Görev 3 öncesi "mühürlü", sonra District Zero yüklenir | ☐ |
| 3 | Mender'e E | Uyanır, takip eder; tekrar E → bekler | ☐ |
| 4 | Hücreyi al, kolu çek, köprüden geç, yuvaya koy | node_A onarılır; güç hattı yanar; görev hedefi ilerler | ☐ |
| 5 | Doğu adasına Mender ile git | Mender arızaya gider, onarım kıvılcımı, node_B onarılır | ☐ |
| 6 | 2 hat onarılınca | "Güvenlik sistemi yeniden başlatıldı"; çekirdek muhafızları devriyeye başlar | ☐ |
| 7 | Asansör → üst kat konsolu | node_C; bariyer kalkar | ☐ |
| 8 | Hücreyi sıra gelmeden fırlatarak onar | Görev hedefi sırası gelince otomatik geçilir | ☐ |
| 9 | Çekirdek konsolu | Halkalar hızlanır, patlama, şehir ışıkları dalga hâlinde yanar | ☐ |
| 10 | Yüzey asansörü | Galata'da doğ; havai fişekler; ~6 sn sonra Victory | ☐ |
| 11 | Uçuruma düş | Game Over → son DZ kontrol noktası | ☐ |
| 12 | Kaydet (F5), ana menü, Devam | Onarılan düğümler, köprü ve çekirdek durumu korunur | ☐ |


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
