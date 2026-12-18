# PART 10 — Karakter yetenekleri, erzak sandıkları, okunaklı harita ve görev paneli
(PART 9.1 denge ayarlarını da içerir.)

## Yeni yetenekler
| Tuş | Gamepad | Yetenek | Ne yapar |
|---|---|---|---|
| **C** / Sol Ctrl | R3 | **Kaçış** | Gittiğin yöne hızlı atılma (tuşa basmazsan geri sıçrar). Atılma sırasında mermi işlemez. 2,2 sn bekleme süresi var. |
| **V** | D-pad sol | **Odak** | Zaman yavaşlar (ağır çekim), dolum çubuğu bitene kadar sürer. Düşman indirmek ve kafadan vurmak çubuğu doldurur. Tekrar V'ye basınca kapanır. |
| **G** | LB | **El bombası** | Kameranın baktığı yöne fırlatılır. 2,2 sn sonra patlar, varilleri de patlatır. Başlangıçta 2 tane var, en fazla 6 taşınır. |
| **1 / 2** | D-pad sağ | **Silah değiştir** | 1 tabanca, 2 tüfek. Tüfek tam otomatik ve güçlü; erzak sandığından çıkar. |
| — | — | **Adrenalin** (pasif) | Her düşman indirdiğinde 12 can geri gelir. |
| — | — | **Zırh** | Sandıklardan gelir. Gelen hasarın %70'ini zırh karşılar, sağlık çubuğunun üstünde mavi çubuk olarak görünür. |

Alt ortada yetenek çubuğu var: Kaçış doluluğu, Odak çubuğu ve el bombası sayısı.

## Erzak sandıkları ("kutu açılımı")
- Şehirde 11 mavi **erzak sandığı** ve 2 **altın sandık** var. Haritada mavi noktalarla görünüyorlar.
- Sandığa gidip **E**'ye bas: kapak açılır, ışık patlar, ekranda **ödül şeridi** döner ve bir karta durur.
- **Sıradan (%60):** mermi, 1 el bombası, zırh, ilk yardım.
- **Nadir (%30):** çok mermi, 2 el bombası, büyük zırh, odak dolumu.
- **Efsanevi (%10):** **TÜFEK**, **altın mermi** (+%25 hasar, kalıcı), **tam donanım**, +150 itibar.
- Altın sandıktan sıradan ödül çıkmaz.
- Açtığın **ikinci sandık tüfeği garanti** veriyor (tüfeğin yoksa).
- Sandıklar 5 dakika sonra yeniden doluyor.

## Mini harita artık okunaklı
- Harita, kurulum sırasında sahneden **sokak haritası olarak çiziliyor**: açık gri yollar, mor kenarlı binalar, mavi deniz ve kıyı çizgisi, yeşil parklar. Gece karanlığında çamurlu görünmüyor.
- Kenarda **K (kuzey)** işareti dönüyor.
- Hedef harita dışındaysa kenarda **sarı ok** onu gösteriyor. Altta **"HEDEF 240 m"** yazıyor.
- **Araçtayken harita otomatik uzaklaşıyor**, sonraki dönemeçleri görüyorsun.
- **M** ile açılan büyük harita da aynı çizimi kullanıyor.

## Görev paneli (sol üst) artık okunaklı
- Daha koyu ve geniş bir panel, solda turkuaz şerit var.
- Yazılar büyüdü (23 pt).
- Şu anki adım beyaz, kalın ve büyük. Biten adımlar yeşil. Sıradakiler açık gri; artık soluk ya da üstü çizili değil.
- Alt satırdaki uzun kontrol yazısı 35 sn sonra kayboluyor. **F1** ile yeniden görünür.

## Kurulum (bir öncekiyle aynı)
1. **Unity'yi kapat.**
2. `BelowTheCity_PART10.zip` dosyasına sağ tıkla → **Tümünü ayıkla** → hedefe `C:\temp\part10` yaz.
3. `Assets` içindeki `_BelowTheCity` klasörünün adını `ESKI_BelowTheCity_9` yap ve **masaüstüne** taşı.
4. `C:\temp\part10\_BelowTheCity` klasörünü `C:\projeler\EG6-Istanbul\Assets\` içine taşı.
5. Hocanın dosyalarını ya da haritayı eklediysen eski klasörden yenisine taşı: `Art\Characters\Teacher`, `Art\Animations\Mixamo`, `Map\istanbul.osm`.
6. Unity'yi aç. **Input Actions** sorusu gelirse **Reimport** de (yeni tuşlar eklendi).
7. **Below The City → Run Full Setup (All Parts)** komutunu çalıştır. Harita çizimi birkaç saniye sürer; konsolda "minimap baked" yazar.

## Hızlı test
| # | Ne yap | Ne görmelisin | ☐ |
|---|---|---|---|
| 1 | Oyuna gir | Sağ üstte net sokak haritası, kenarda K, altında "HEDEF … m" | ☐ |
| 2 | Arabaya bin | Harita yavaşça uzaklaşıyor | ☐ |
| 3 | Sol üstteki panele bak | Büyük beyaz yazı, yeşil biten adımlar, `</alpha>` yok | ☐ |
| 4 | Garajın önündeki mavi sandıkta **E** | Kapak açılıyor, şerit dönüp bir ödülde duruyor | ☐ |
| 5 | İkinci sandığı aç | Efsanevi **TÜFEK**; **2** ile tüfeğe geç | ☐ |
| 6 | Çatışmada **C** | Hızlı atılma, o an mermi işlemiyor | ☐ |
| 7 | **V** | Ağır çekim ve mavi ekran tonu; çubuk azalıyor | ☐ |
| 8 | **G** varillerin yanına | El bombası yanıp sönüyor ve patlıyor; variller zincirleme patlıyor | ☐ |

## PART 10.1 — Düzeltmeler (oyuncu geri bildirimi)
- **Takviye dalgası başlamıyor, oyun tıkanıyordu → düzeltildi.**
  - Sebep: başta gizli duran SUV'un hasar sistemi (`VehicleDamage`) henüz hazır değilken sıfırlanmaya çalışılıyordu ve hata (NullReferenceException) veriyordu. Bu yüzden takviye adamları, SUV ve **kırmızı variller hiç ortaya çıkmıyordu**.
  - Aynı hata girişteki **SUV kovalamacasını** da engelliyordu; o da artık çalışıyor.
  - Ek güvenlik: bir nesne sıfırlanırken hata verse bile çatışma yine başlıyor. Son 2 düşman 20 sn sonra sana doğru geliyor, saklanıp oyunu kilitleyemiyorlar. Haritadan düşen bir düşman ölmüş sayılıyor.
- **"Adamlar ne kadar sıksan da ölmüyor" → isabet kolaylaştırıldı.**
  - Tabancanın kalçadan saçılması 3,5° → 1,6° oldu, nişanlıyken 0,8° → 0,35°.
  - Gövde vuruş alanı genişledi.
  - **Nişan yardımı:** nişangâh bir düşmanın üstündeyken saçılma %65 azalıyor.
  - Düşmanların başında **kırmızı can çubuğu** var: vurduğunu görüyorsun.
  - Not: sokaktaki **siviller** (silahsız vatandaşlar) bilerek vurulamıyor. Silah sesini duyunca kaçıyorlar.
- **Erkeklere kız adı yazıyordu → düzeltildi.** İsim artık karakterin modeline göre seçiliyor.

## PART 10.2 — Bölüm 2 artık aksiyonlu ("Bilinmeyen Sinyal")
Üç sinyali tek tek taramak yerine:
1. **Sinyali tara (Q):** Galata kafelerinin önünde. Tarayınca sinyalin **bir dronda** olduğu anlaşılıyor.
2. **DRON KOVALAMACASI (3,5 dk):**
   - Dron sokakların ~7 m üstünden şehrin içine kaçıyor; aşağıya projektör tutuyor, sana tüfekle ateş ediyor.
   - Yaklaştıkça hızlanıyor, uzak kalırsan seni bekliyor.
   - Peşinde bir SUV de var.
   - **Yayayken nişan alıp vur** ya da **araçtan Sol tık ile camdan ateş et**.
   - Dron düşünce ağır çekim oluyor; duman çıkararak yere çakılıyor.
3. **Hafıza çekirdeğini al (E):** dronun düştüğü yerde. İşaretçi düştüğü yeri gösteriyor.
4. **GALATA KUŞATMASI:** kulenin önünde 5 silahlı adam ve 1 SUV var. Meydanın ortasında 4 patlayıcı varil, kenarlarda can ve mermi var.
5. **Kulenin dibindeki sinyal kaynağına git.** Bölüm 3 açılıyor.

Bölüm 2 artık 5 adım. Toplam: **5 bölüm, 21 hikâye adımı** ve 6 yan iş.

## PART 10.3 — SUV'lar ve sunroof'taki adamlar
- **Sunroof'taki silahlı adam artık vurulabiliyor.** Gövdesinde vuruş alanı var ve oraya isabet SUV'a **4 kat hasar** veriyor: tabancayla 2 isabet SUV'u patlatır. Önceden adamın vuruş alanı yoktu, mermi içinden geçiyordu.
- SUV canı 260 → 180.
- **SUV'lar artık garajda doğmuyor.** Bölüm 1'de Galata yolunda park hâlinde bekliyorlar. Araçla 65 m'ye yaklaşınca ya da onlara ateş edince peşine düşüyorlar, en geç 25 sn sonra yola çıkıyorlar. Garajda sıkıştırılma bitti.

## PART 10.4 — Galata kuşatmasında takılma
- **Kuşatmadaki SUV kaldırıldı.** Meydanın altındaki yolda kalıp aşağıdan ateş ediyordu ve nereden vurulduğun anlaşılmıyordu.
- Bir çatışma kazanılınca o bölgedeki **bütün SUV'lar takibi ve ateşi bırakıyor**.
- **"KALAN SİLAHLI: n"** yazısı ekranın üst ortasında, çatışma bitene kadar görünüyor.
- **Ölen düşmanların harita işareti kayboluyor.** Haritada sadece yaşayanlar kalıyor.
- **Takılan düşman:** son 1–2 düşmana 40 sn boyunca ulaşamazsan, ulaşamadığın yerde kalmış olan düşman görüş alanının dışında, 15–20 m yakınına getiriliyor. Getirilemezse ölmüş sayılıyor. Çatışma artık kilitlenemiyor.
- **Mermi 0/0'da kalmıyor.**
  - Tüfek boşalınca tabancaya geçiyorsun.
  - Tabanca tamamen boşalınca 4 sn içinde 12 mermilik yedek şarjör çıkıyor.
  - Düşmanların mermi bırakma ihtimali %80. Kuşatmaya 2 mermi kutusu daha eklendi.

## PART 10.5 — Son düşman çatıda kalıyordu
- Son 1–2 düşmana **yürüyerek ulaşılamıyorsa** (çatıda, sana göre 3,5 m'den yüksek ya da alçakta, ya da yol yoksa) **8 sn sonra** yakınına indiriliyor.
- Son 3 düşmanın yeri ekranda **kırmızı işaretle ve mesafesiyle** görünüyor. Ekran dışındaysa işaret ekranın kenarında duruyor.
