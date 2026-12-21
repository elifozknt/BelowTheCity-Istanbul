# Oynanış videosu yönergesi (2–3 dakika)

Şartname kuralı: **videoda veya canlı demoda görünmeyen özellik puanlanmaz.**
Bu yönerge 3D şartnamesinin 10 maddesinin her birini en az bir kez ekrana getirir. Hedef süre: **~2:50**.

## Çekimden önce
1. **Exe'den çek, Editor'den değil.** `Builds/Windows/BelowTheCity.exe` (şartname: "standalone build").
2. Kayıt: oCam, OBS veya Win+G. **1080p, 60 FPS**, oyun sesi açık, mikrofon kapalı.
3. Ayarlar → Grafik: **Yüksek**. Pencereyi tam ekran yap.
4. **Exe'de bölümler sırayla açılır** (bölüm 1'i bitirince 2 açılır…). En kolay yol: oyunu baştan sona **bir kez oynarken sürekli kayıt al**, sonra aşağıdaki sahneleri kesip birleştir. Kurgu için Windows **Clipchamp** (hazır gelir) yeterli.
5. Her parçanın üstüne küçük bir altyazı koy: hangi şartname maddesini gösterdiği (aşağıdaki "Altyazı" sütunu).

## Sahne listesi
| # | Süre | Ekranda ne yap | Altyazı (şartname maddesi) |
|---|---|---|---|
| 1 | 0:00–0:12 | Exe açılır → ana menü. **Ayarlar**: ses kaydırıcılarını oynat, grafik kalitesini göster. Menüde klavyeyle bir iki adım gez. **STİL** panelinde bir görünüm (ör. Neon) ve silah kaplaması seç, **Gözlük: tak**'a bas. | UI & HUD — Audio: ses ayarı — Build |
| 2 | 0:12–0:25 | **Yeni Oyun** → bölüm başlık kartı, görev paneli, telefon mesajı. Bir kapıya/araca yaklaş: **[F] / [E] yazısı** dünyada belirir. | Core loop: net hedef — UI: world-space istem |
| 3 | 0:25–0:42 | Karakterle yürü → koş (Shift) → zıpla (Space) → eğil (X) → yuvarlan (C). Bir rampa/merdivenden çık. Kamerayı bir duvara doğru çevir: **kamera duvarın içine girmez**. | Player control & camera: Input System, zıplama, eğim, Cinemachine çarpışma — Animation: blend tree (idle/walk/run) |
| 4 | 0:42–0:58 | Araca bin (F), Karaköy'e sür, minimapte GPS çizgisi. **Korna (H)** → siviller kaçar. Bir duvara hafif çarp: sarsıntı + ses. | NPC: sivil React durumu — Physics — Audio: 3D motor sesi |
| 5 | 0:58–1:08 | Teslimat → **elektrik kesilir**, ışıklar söner. **F3**'e bas: NPC'lerin üstünde durum adları (Idle, Wander, React…) 2 sn görünsün. | NPC: durum makinesi (görünür kanıt) — Level: aydınlatma yol gösterir |
| 6 | 1:08–1:35 | **Metro (Station Zero):** robotun görüş konisi, **? → !** simgesi, alarm sesi. Kolon arkasına saklan (eğil). **Kutu fırlat** (E al, sol tık at) → robot sese gider. Bir kez **yakalan** → Game Over ekranı → **Devam** (kontrol noktası). | NPC: görüş konisi + Raycast + duyma + haber verme, Investigate/Chase/Search — Physics: fırlatma — Core loop: kaybetme + yeniden başlama |
| 7 | 1:35–1:55 | **Dövüş:** silahlı muhafızlara karşı. **T** ile silah menüsü → **1–5** ile silah değiştir (tabanca, tüfek, keskin nişancı, pompalı, makineli). Ateş et: isabet işareti, kıvılcım, ekran sarsıntısı. **B** ile yumruk: düşman geri savrulur. **V** odak (zaman yavaşlar), **G** el bombası. Düşman ölünce +25 itibar yazısı. | NPC: 2. düşman türü (Guard/Alert/Combat) — Animation: aksiyon durumları + VFX/hit feedback — UI: HUD event ile güncellenir |
| 8 | 1:55–2:05 | **K** → silah dükkânı: resimli kartlar, itibarla bir şey satın al (ör. Zırh). Zırh çubuğu HUD'da belirir. | UI: okunur menüler — Physics/Interaction: pickup |
| 9 | 2:05–2:25 | **District Zero:** Mender robotu uyandır, seni takip etsin. **Enerji hücresini** al ve yuvaya **fırlatarak** sok, **kolu** çek, köprü açılır. Mender hattı onarır (Repair). | NPC: 3. tür (dost robot, Follow/Navigate/Repair) — Physics: kol, hücre, hareketli platform — Level: farklı bölgeler |
| 10 | 2:25–2:42 | Çekirdek uyanır: patlama, ışık dalgası, şehir ışıkları geri gelir. Kamerayı yukarı çevir. | Animation & VFX — Post-processing (bloom) |
| 11 | 2:42–2:52 | Galata'da havai fişek, final müziği → **Zafer ekranı**. Son 3 saniyede **F2**: FPS göstergesi köşede görünsün. | Core loop: kazanma — Audio: müzik geçişi — Performance: stabil FPS |

## Kontrol listesi (kesimden sonra izle, hepsi var mı?)
- [ ] Ana menü, Ayarlar (ses + grafik), Duraklat (Esc), Game Over, Devam/Yeniden başla, Zafer
- [ ] 3 NPC türü: **sivil**, **Sentinel robot**, **Mender**; artı **silahlı muhafız**
- [ ] Robotun görüş konisi, ? / ! simgesi, saklanınca görmemesi, sese gitmesi
- [ ] F3 ile NPC durum adları
- [ ] Koş, zıpla, eğil, yuvarlan, yumruk; kamera duvara girmiyor
- [ ] En az 2 etkileşimli nesne: kapı/araç, fırlatılan kutu, enerji hücresi, kol, pickup
- [ ] HUD: can, zırh, cephane, yetenekler, görev paneli, minimap, dünya üstü [E] yazısı
- [ ] Efektler: isabet kıvılcımı, patlama, ekran sarsıntısı, bloom
- [ ] Müzik + 3D sesler (motor, robot alarmı, silah)
- [ ] F2 FPS göstergesi

## Ek kanıtlar (video dışında, teslimle birlikte)
- **Profiler ekran görüntüsü** ve **F10 ölçüm sonucu**: `Docs/ARKADAS_KURULUM.md` → bölüm 5.
- Demo soruları için: `Docs/DEMO_QA.md`.

## İpuçları
- Yükleme ekranlarını ve yürüyüş boşluklarını kes; video 3 dakikayı geçmesin.
- Filtre veya hız efekti ekleme; oyunun kendi görüntüsü yeterli.
- Bir sahne kötü çıkarsa sadece o parçayı tekrar çek; exe kaldığı bölümden **BÖLÜMLER** menüsüyle açılır.
