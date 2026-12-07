# compilecheck — Unity'siz gerçek derleme ve test

Bu klasör, projeyi Unity Editor olmadan **gerçek C# derleyicisiyle (Roslyn, C# 9 — Unity 6 ile aynı dil sürümü)** derlemek ve EditMode testlerini **NUnit** ile çalıştırmak için kullanılır. Amaç, kod Unity'ye girmeden önce derleme hatalarını ve yanlış API kullanımlarını yakalamak.

| Dosya | Ne yapar |
|---|---|
| `build.sh` | Unity API stub'larını derler. Ardından `Scripts`'i iki kez derler: oyuncu build'i gibi, sonra `UNITY_EDITOR` ile. Sonra `Editor` ve `Tests` derlenir (asmdef ayrımıyla aynı) ve 55 test çalıştırılır. |
| `stubs/Engine`, `stubs/Editor` | Projenin kullandığı UnityEngine / UnityEditor / paket API'lerinin elle yazılmış imzaları. Matematik tipleri (`Vector3`, `Mathf`, `Quaternion`) ve `JsonUtility` gerçekten çalışır, böylece mantık testleri gerçek sonuç üretir. |
| `audit/Audit.cs` | Roslyn semantic model ile kodun kullandığı **her** Unity API sembolünü listeler. |
| `audit/verify_api.py` | Bu listeyi Unity'nin gerçek C# kaynaklarıyla karşılaştırır. Kaynaklar: UnityCsReference 6000.3, InputSystem, Cinemachine 3, Graphics 6000.3, uGUI+TMP, NavMeshComponents. Böylece stub'lara uydurma bir API girmediği doğrulanır. |
| `audit/Lint.cs` | Unity'ye özgü hataları arar: `UnityEngine.Object` üzerinde `?.` / `??`, yanlış yazılmış `OnTriggerEnter` gibi mesaj imzaları, string ile `StartCoroutine`. |
| `audit/anim_binding_check.py` | Rocketbox kliplerini modele Unity Generic kurallarıyla uygular ve sonucu render eder (assimp JSON çıktısı gerekir). |
| `audit/PerfLint.cs` | `Update`, `LateUpdate`, `OnGUI` ve `Tick` içinde her karede yapılan bellek ayırma, `GetComponent`/`Find`, LINQ ve string birleştirme işlemlerini bulur. |

Kurulum (Ubuntu 24.04): `sudo apt install dotnet-sdk-8.0 mono-mcs nunit-console libnunit-cil-dev`

Çalıştırma (repo kökünden): `tools/compilecheck/build.sh`

Sınırlar:
- Stub'lar, sahne, prefab ve asset bağlantılarını doğrulayamaz.
- Unity'nin çalışma zamanı davranışını test edemez.
- Shader derlemesini kontrol edemez.

Bunlar için Unity'de `Below The City → Build → Validate Project` menüsü ve `Docs/TEST_REPORT.md` içindeki manuel oynanış listesi kullanılır.
