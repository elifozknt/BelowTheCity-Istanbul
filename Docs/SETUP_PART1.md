# PART 1 — Kurulum (Unity Editor'de yapılacaklar)

> Bu paket **Unity Editor açılmadan** hazırlandı. Kod sözdizimi kontrolünden geçti, ancak Unity'de henüz derlenmedi ve çalıştırılmadı. İlk açılışta Console'u kontrol et; hata görürsen `PROGRESS.md`'deki "Bilinen riskler" bölümüne bak.

## 1. Proje oluştur
1. Unity Hub → **New project** → Unity **6.3 LTS** → şablon **Universal 3D** (URP) → ad: `BelowTheCity`.
2. Projeyi kapat. Bu ZIP'in içeriğini (`Assets/_BelowTheCity`, `Docs/`, `README.md`, `PROGRESS.md`, `.gitignore`, `.gitattributes`, `.git/`) proje köküne kopyala. Kök klasörde `Assets/`, `Packages/`, `ProjectSettings/` ile yan yana durmalı.
3. Projeyi Unity Hub'dan aç.

## 2. Paketler (Window → Package Manager → Unity Registry)
| Paket | Not |
|---|---|
| Input System | Universal 3D şablonunda genelde yüklü gelir. Kurulumda "enable backends" sorarsa **Yes** de (Editor yeniden başlar). |
| Cinemachine (3.x) | Zorunlu. 2.x **kurma**: kod `Unity.Cinemachine` (v3) API'sini kullanır. |
| AI Navigation | PART 2 (NavMeshSurface) için, şimdiden kur. |
| ProBuilder | Rubrik "ProBuilder, Terrain veya modüler asset" diyor; PART 2'de sahne iyileştirmesinde kullanılacak. |
| Test Framework | Şablonda gelir (EditMode testleri için). |

**Project Settings → Player → Active Input Handling** = `Input System Package (New)` (veya `Both`).

## 3. TextMeshPro
**Window → TextMeshPro → Import TMP Essential Resources**. Kurulum aracı bu adım yapılmadan çalışmaz (dialog uyarır).

## 4. Audio Mixer (manuel, ~2 dk)
Unity, AudioMixer'ı koddan oluşturmak için herkese açık bir API sunmuyor.
1. `Assets/_BelowTheCity/Audio` → sağ tık → **Create → Audio Mixer** → ad: `BTC_Mixer`.
2. Audio Mixer penceresinde Master altına 3 grup ekle: `Music`, `SFX`, `Environment`.
3. Her grubun (Master dahil) Volume'üne sağ tık → **Expose to script**.
4. Exposed Parameters listesinde adları **tam olarak** şöyle değiştir: `MasterVolume`, `MusicVolume`, `SFXVolume`, `EnvironmentVolume`.
5. Kurulumu yeniden çalıştır (adım 5). Bootstrap prefab'i mixer'ı otomatik bağlar.

> Mixer yoksa oyun yine çalışır: Master ses `AudioListener.volume` üzerinden ayarlanır, diğer kaydırıcılar etkisiz kalır.

## 5. Tek tıkla kurulum
**Menü: Below The City → Part 1 → Run Full Setup**

Bu komut şunları oluşturur veya yeniler:
- Katmanlar: Player, Vehicle, Interactable, NPC, Water, Ground · Tag: Vehicle
- ScriptableObject'ler: `SO_PlayerMotor`, `SO_Vehicle_Van`, `SO_Vehicle_Taxi`, 4 event kanalı
- ~45 URP Lit **placeholder** materyal, gün batımı Skybox, Volume Profile (Bloom, ACES, Color Adjustments, White Balance, SMH, Vignette), Lighting Settings
- Prefab'ler: `Resources/BTC_Bootstrap`, `Player`, `Vehicle_DeliveryVan`, `Vehicle_Taxi`
- `AC_Player` Animator (Speed blend tree + Jump)
- Sahneler: `BTC_MainMenu`, `BTC_Istanbul` · Build Settings (0: MainMenu, 1: Istanbul)

Komut tekrar çalıştırılabilir. Sahneler her seferinde **sıfırdan** kurulur; elle yaptığın sahne düzenlemelerini ayrı prefab'lerde tut.

## 6. Işık bake
`BTC_Istanbul` açıkken: **Window → Rendering → Lighting → Generate Lighting** (GPU lightmapper; ilk bake birkaç dakika sürebilir). Reflection Probe'lar da bake edilir. Lightmap çıktıları `.gitignore`'da; her makinede yeniden bake edilir.

## 7. SSAO
Universal 3D şablonunun PC Renderer'ında Screen Space Ambient Occlusion genelde açık gelir. Kontrol: `Assets/Settings/PC_Renderer` (veya projedeki URP Renderer asset'i) → Renderer Features → **Screen Space Ambient Occlusion** yoksa **Add Renderer Feature** ile ekle.

## 8. Test
1. `BTC_Istanbul` → Play. Garajda başlarsın. **Öğrenci TODO'ları doldurulana kadar karakter yürümez ve araç hareket etmez.** Kamera dönüşü, pause menüsü ve ayarlar çalışır.
2. `Window → General → Test Runner → EditMode → Run All` (15 test).
3. `BTC_MainMenu` → Play → Yeni Oyun → İstanbul yüklenir.

Hızlı test için F5 kaydeder, F9 kayıttan devam eder (yalnızca Editor/Development build).
