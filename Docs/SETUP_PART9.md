# PART 9 — Daha çok aksiyon: 1. bölümde çatışma, kovalamaca, patlamalar

## 1. bölüm "Son Teslimat" artık böyle
1. **Kamyonete bin.**
2. **Kovalamaca:** garajdan çıkar çıkmaz iki siyah SUV peşine düşüyor. Sunroof'taki adam tüfekle ateş ediyor.
   - Kaç, ya da **araçtayken Sol tık** ile camdan ateş et.
   - Hızla çarparsan da hasar alıyorlar.
   - Yeterince hasar alan SUV patlıyor, takla atıp duruyor.
   - 5 dakikalık teslimat süresi hâlâ işliyor.
3. **İskelede pusu:** 5 silahlı adam bekliyor.
   - Arabadan in, **Sağ tık** ile nişan al, **Sol tık** ile ateş et.
   - **Kırmızı varilleri** vur: bir mermi sızdırıp yakar, iki mermi ya da bir patlama hemen patlatır.
   - Patlamalar zincirleme gidiyor, yakındaki adamları ve arabaları da etkiliyor.
4. **Paketi Kemal Usta'ya ver (E).**
5. **Takviye:** 5 adam ve bir SUV daha geliyor. Kemal Usta'yı koru.

**Ekstralar:**
- Son düşman düşünce **ağır çekim** oluyor. Tek patlamayla iki ya da daha fazla düşman düşerse de oluyor.
- Vurulunca nişangâhın çevresinde **kırmızı işaretler** çıkıyor ve ateşin geldiği yönü gösteriyor.
- Patlamalarda ateş topu, ışık parlaması, duman, kamera sarsıntısı ve yeni patlama sesi var.
- Yan işlerde de değişiklik var:
  - Galata Baskını'na ve İskele Savunması'na patlayıcı variller eklendi.
  - Kaçak Kamyonet işinde kamyoneti bir SUV koruyor.

## Kontroller
| Eylem | Klavye/Fare | Gamepad |
|---|---|---|
| Nişan / ateş / şarjör (yaya) | Sağ tık / Sol tık / R | LT / RT / B |
| **Araçtan ateş** | **Sol tık** (kamerayı fareyle hedefe çevir) | **RB** |

Araçta **R** hâlâ devrilen aracı düzeltir. Şarjör boşalınca kendiliğinden doluyor.

## Kurulum
1. **Unity'yi kapat.**
2. `BelowTheCity_PART9.zip` dosyasına sağ tıkla → **Tümünü ayıkla…** → hedefe `C:\temp\part9` yaz → **Ayıkla**.
   - İçinde tek bir klasör olacak: `_BelowTheCity`.
3. `C:\projeler\EG6-Istanbul\Assets\` klasöründeki `_BelowTheCity` klasörünün adını `ESKI_BelowTheCity_8` yap ve **masaüstüne** taşı.
4. `C:\temp\part9\_BelowTheCity` klasörünü `C:\projeler\EG6-Istanbul\Assets\` içine taşı.
5. Hocanın dosyalarını ya da haritayı eklediysen, eski klasörden yenisinde aynı yere taşı:
   - `Art\Characters\Teacher`
   - `Art\Animations\Mixamo`
   - `Map\istanbul.osm`
6. Unity'yi aç. "Input Actions" sorusu gelirse **Reimport** de.
7. **Below The City → Run Full Setup (All Parts)** komutunu çalıştır.
8. Ana menüde **Bölüm Seç → 1. Son Teslimat** ile başla.

## Hızlı test
| # | Ne yap | Ne görmelisin | ☐ |
|---|---|---|---|
| 1 | 1. bölümde kamyonete bin | Şef'ten mesaj; iki siyah SUV peşinde, sunroof'tan ateş ediliyor | ☐ |
| 2 | Sürerken Sol tık | Camdan mermi izi; SUV'a isabet edince kıvılcım ve göçük | ☐ |
| 3 | Bir SUV'u yeterince vur | Patlama, ateş topu, takla, "Takipçi araç imha edildi!" | ☐ |
| 4 | İskeleye var | "PUSU!" ve 5 silahlı adam; görev metni değişiyor | ☐ |
| 5 | Kırmızı varili iki kez vur | Büyük patlama; yakındaki adamlar düşüyor | ☐ |
| 6 | Sonuncuyu yen | Ağır çekim; görev "Kemal Usta'ya teslim et"e geçiyor | ☐ |
| 7 | Teslim et | Takviye dalgası + SUV; yenince bölüm bitiyor, 2. bölüm başlıyor | ☐ |
| 8 | Vurulurken etrafına bak | Kırmızı işaret ateşin geldiği yönü gösteriyor | ☐ |
| 9 | Çatışmada öl | Kontrol noktasından yeniden başlıyorsun, düşmanlar baştan geliyor | ☐ |

## PART 9.1 — Denge ayarı (oyuncu geri bildirimi: "2 adamdan sonra hemen ölüyorum")
- **Can:** 100 → **150**. Hasar almadan 3,5 sn geçince saniyede 15 can yenileniyor (siper alınca çabuk toparlanırsın).
- **Aynı anda en fazla 2 düşman ateş ediyor.** Diğerleri yer değiştirip sırasını bekliyor.
- **Düşman hasarı:** tabanca 9 → 6, tüfek 7 → 5.
- **Düşman isabeti:** yaklaşık %25 düşük.
- **1. bölümdeki düşman sayısı:** pusu 5 → **4**, takviye 5 → **4**. İskeleye 2 ilk yardım kutusu daha eklendi.
- **Ölüm ekranı:** vurulunca **VURULDUN**, düşünce ya da çarpışmada **AĞIR YARALANDIN** yazıyor. Robotlar yakalarsa **YAKALANDIN** kalıyor.
- **Düzeltme:** görev listesinde görünen `</alpha>` yazıları kaldırıldı.
