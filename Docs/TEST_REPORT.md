# TEST_REPORT

## PART 1 — 7 Aralık 2026

### Gerçekten yapılanlar
| Test | Araç | Sonuç |
|---|---|---|
| 52 C# dosyasının sözdizimi ayrıştırması | tree-sitter C# grammar (Unity dışında) | ✅ 0 sözdizimi hatası |
| `BTC_Controls.inputactions` JSON geçerliliği ve harita/aksiyon adları | Python `json` | ✅ 3 harita, 16 aksiyon, 54 binding |

### Yapılmayanlar (Unity Editor gerekli)
| Test | Neden yapılmadı | Nasıl yapılacak |
|---|---|---|
| Unity derlemesi (tip/API kontrolü) | Bu ortamda Unity yok | Projeyi aç → Console'da 0 hata |
| 15 EditMode birim testi | Unity Test Runner gerekli | Window → General → Test Runner → EditMode → Run All |
| Kurulum menüsünün çalışması | Unity gerekli | SETUP_PART1.md §5 |
| Play Mode smoke test | Unity gerekli | Aşağıdaki liste |
| Standalone build | PART 4 | — |

> Sözdizimi kontrolü tip hatalarını, yanlış API adlarını veya Unity paket sürüm farklarını **yakalamaz**. En riskli noktalar `PROGRESS.md` → "Bilinen riskler" bölümünde listelendi.

### Manuel smoke test listesi (Unity'de ilk açılışta doldur)
| # | Adım | Beklenen | Sonuç |
|---|---|---|---|
| 1 | Projeyi aç | Console'da 0 hata (13 TODO kaynaklı "unused field" uyarısı olabilir) | ☐ |
| 2 | Run Full Setup | İki sahne + prefab'ler oluşur, uyarı satırlarını not et | ☐ |
| 3 | Test Runner EditMode | 15/15 yeşil | ☐ |
| 4 | BTC_Istanbul → Play | Garajda doğ, fareyle kamera döner, imleç kilitli | ☐ |
| 5 | Esc | Pause menüsü, zaman durur, imleç serbest; Devam Et çalışır | ☐ |
| 6 | Pause → Ayarlar | Kaydırıcılar çalışır, Geri pause'a döner | ☐ |
| 7 | Kamerayla garaj duvarına yaslan | Kamera duvardan geçmez | ☐ |
| 8 | Vapur ve tramvay | Rotalarında hareket ederler | ☐ |
| 9 | F5 → biraz bekle → F9 | Aynı noktaya yüklenir | ☐ |
| 10 | BTC_MainMenu → Play | Menü, gün batımı arka planı; Yeni Oyun → İstanbul fade ile yüklenir | ☐ |
| 11 | Ana Menü → Emeği Geçenler | Credits.txt görünür | ☐ |
| 12 | Gamepad ile menüler | Seçim vurgusu görünür, tüm butonlara ulaşılır | ☐ |
| 13 | Öğrenci TODO 1–5 sonrası | STUDENT_GUIDE §1 kabul testleri | ☐ |
| 14 | Öğrenci TODO A–H sonrası | STUDENT_GUIDE §2–3 kabul testleri, HUD hız gösterir | ☐ |
| 15 | Stats penceresi (Game view) | FPS ve batch sayısını not et (PART 4 karşılaştırması için) | ☐ |
