# PART 5 — Gerçekçi kurye, bölümler, yön tarifi, final kaçışı

![Kurye önizlemesi](images/courier_preview.png)
*Blender render'ı. Pozlar, Unity'nin Generic rig kurallarıyla hesaplandı (`tools/compilecheck/audit/anim_binding_check.py`).*

## Ne değişti?
| Konu | Ayrıntı |
|---|---|
| **Ana karakter** | Microsoft Rocketbox `Male_Adult_04` (MIT): kıvırcık saç, sakal, siyah ceket, beyaz tişört, siyah kot, beyaz ayakkabı. Kırmızı kart askısı + kart ve saçın üstünde güneş gözlüğü eklendi. |
| **Animasyonlar** | Durma, yürüme, hızlı yürüme, koşu, hızlı koşu (hıza göre karışım), havada, **araç kullanma (oturma)**, telefon, sevinç. |
| **Sürücü** | Kurye artık araçta görünüyor. Cam şeffaf, koltuk ve direksiyon var; araca binince oturma pozuna geçiyor. |
| **Bölümler** | Ana menü → **BÖLÜMLER**: 5 bölüm. Bir bölümü bitirince sonraki açılır. Her bölüm sinematik bir başlık kartıyla başlar. |
| **Adım adım görev** | Sol üstte görev listesi: biten adımlar üstü çizili, şimdiki adım vurgulu, sıradaki soluk. |
| **Yön tarifi** | Haritanın altında navigasyon gibi çalışır: "120 m sonra SAĞA dön", "Düz devam et — hedef 340 m", "Geri dön". Ok işareti dönüş yönünü gösterir. |
| **Heyecan** | Bölüm 1: paketi **5 dakikada** teslim et. Bölüm 5: çekirdek kararsız, **150 saniyede** yüzey asansörüne koş (kırmızı alarm ışıkları, siren, sarsıntı). Süre biterse Game Over olur ve sebebi ekranda yazar. |

## Kurulum
1. Unity'yi kapat. ZIP'teki `Assets\_BelowTheCity` klasörünü `C:\projeler\EG6-Istanbul\Assets\` içine yapıştır ve **"Hedefteki dosyaları değiştir"** de.
   - Yeni klasörler: `Art\Characters\Courier` (model + dokular) ve `Art\Animations\Rocketbox` (10 animasyon).
2. Unity'yi aç. İlk içe aktarma birkaç dakika sürebilir.
3. **Below The City → Run Full Setup (All Parts)** → **Build**. Kurulum sırasında:
   - model Generic rig olarak ayarlanır, kök kemik `Bip01` seçilir;
   - URP malzemeleri modele bağlanır;
   - `AC_Courier` animatörü kurulur;
   - araçlar yeniden üretilir.
4. **Below The City → Build → Validate Project** → 0 error.

## Yer altını hemen görmek için
Bölümler sen bitirdikçe açılıyor. Hemen denemek istersen:
- **Below The City → Dev → Unlock All Chapters** → Play → ana menü → **BÖLÜMLER → 4. Makinelerin Altında**.
- Kilitleri geri kapatmak için: **Dev → Lock Chapters (fresh player)**.

## Bölümler
| # | Bölüm | Nerede başlar | Öne çıkan |
|---|---|---|---|
| 1 | Son Teslimat | Garaj | Süreli teslimat (5 dk), araç sürme, yön tarifi |
| 2 | Bilinmeyen Sinyal | Karaköy İskelesi | Elektrik kesintisi, sinyal tarama |
| 3 | Station Zero | Taksim metro çıkışı | Gizlilik, Sentinel'ler |
| 4 | Makinelerin Altında | District Zero varış | Mender, 3 enerji hattı, köprü, asansör |
| 5 | Şehri Uyandır | Çekirdek meydanı | Çekirdek, 150 sn kaçış, havai fişekli final |

## Sorun olursa
| Belirti | Çözüm |
|---|---|
| Karakter kapsül olarak kaldı | Console'da `Courier model not found` uyarısı var mı bak. `Art/Characters/Courier/Courier_Rocketbox_M04.fbx` yerinde olmalı; sonra Full Setup'ı tekrar çalıştır. |
| Karakter yürürken ileri kayıp geri sıçrıyor | Model'in Inspector → Animation sekmesinde Root Node `Bip01` olmalı. `RootBonePin` bileşeni bunu zaten engelliyor; sorun sürerse ekran görüntüsü gönder. |
| Saç kutu gibi görünüyor | `M_Courier_Hair` malzemesinde **Alpha Clipping** açık olmalı (kurulum açıyor). |
| Araçta karakter havada ya da gömülü | `Player → DriverModeSwitcher → Seated Visual Offset` değerinin Y'sini ±0,05 değiştir. |
