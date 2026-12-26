using BelowTheCity.Abilities;
using BelowTheCity.Input;
using BelowTheCity.Player;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

namespace BelowTheCity.EditorTools
{
    /// <summary>PART 15: puts ExplorerMoves on the player prefab and the "Kerem'in Son Gecesi" case into Istanbul.</summary>
    internal static class AdventureBuilder
    {
        public static void PlayerPrefab(Material fabric, Material ropeMaterial)
        {
            const string path = BTCPaths.Prefabs + "/Player.prefab";
            var root = PrefabUtility.LoadPrefabContents(path);
            try
            {
                var old = root.transform.Find("ExplorerGear");
                if (old != null) Object.DestroyImmediate(old.gameObject);
                var gear = EditorUtil.Empty("ExplorerGear", root.transform).transform;

                // glider: a light canopy above the courier, only visible while gliding (clothes and hair untouched)
                var glider = EditorUtil.Empty("Glider", gear, new Vector3(0f, 2.45f, 0f));
                for (int i = -2; i <= 2; i++)
                    EditorUtil.Box("Panel", glider.transform, new Vector3(i * 0.62f, -Mathf.Abs(i) * 0.12f, 0f), new Vector3(0.64f, 0.03f, 1.1f), fabric, false,
                        Quaternion.Euler(0f, 0f, -i * 13f));
                foreach (float x in new[] { -0.9f, 0.9f })
                    EditorUtil.Box("Line", glider.transform, new Vector3(x * 0.62f, -0.55f, 0f), new Vector3(0.015f, 1.1f, 0.015f), ropeMaterial, false,
                        Quaternion.Euler(0f, 0f, x > 0f ? -38f : 38f));
                glider.SetActive(false);

                var rope = EditorUtil.Empty("Rope", gear).AddComponent<LineRenderer>();
                rope.sharedMaterial = ropeMaterial;
                rope.positionCount = 2;
                rope.useWorldSpace = true;
                rope.startWidth = rope.endWidth = 0.035f;
                rope.shadowCastingMode = ShadowCastingMode.Off;
                rope.enabled = false;

                // PART 16: torch
                var beam = EditorUtil.Empty("Torch", gear, new Vector3(0.28f, 1.45f, 0.3f)).AddComponent<Light>();
                beam.type = LightType.Spot;
                beam.color = new Color(1f, 0.94f, 0.82f);
                beam.range = 40f;
                beam.spotAngle = 62f;
                beam.innerSpotAngle = 30f;
                beam.intensity = 60f;
                beam.shadows = LightShadows.Soft;
                beam.enabled = false;
                var torch = EditorUtil.GetOrAdd<BelowTheCity.Story.Flashlight>(root);
                EditorUtil.SetRef(torch, "beam", beam);

                var moves = EditorUtil.GetOrAdd<ExplorerMoves>(root);
                EditorUtil.SetRef(moves, "input", root.GetComponentInChildren<PlayerInputReader>(true));
                EditorUtil.SetRef(moves, "controller", root.GetComponent<PlayerController>());
                EditorUtil.SetRef(moves, "health", root.GetComponent<PlayerHealth>());
                EditorUtil.SetRef(moves, "gliderVisual", glider);
                EditorUtil.SetRef(moves, "rope", rope);
                EditorUtil.SetRef(root.GetComponent<PlayerHealth>(), "explorer", moves);
                RaceCarBuilder.Scarf(root);   // PART 17
                PrefabUtility.SaveAsPrefabAsset(root, path);
            }
            finally { PrefabUtility.UnloadPrefabContents(root); }
        }

        public static void Case(Transform root, System.Func<string, Vector3, Vector3> ground, Material ghost)
        {
            Echo(root, ghost, 1, ground("Pier", new Vector3(-54f, 0.15f, 38f)), 160f,
                "Kerem: 'Paketi veren adam adını söylemedi. Eldivenindeki mürekkep lekesi hâlâ ıslaktı.'");
            Echo(root, ghost, 2, ground("Galata", new Vector3(-41f, 2.5f, -21f)), 45f,
                "Kerem: 'Biri peşimde. Durunca duruyor ama cebindeki saat tik tak etmeyi bırakmıyor.'");
            Echo(root, ghost, 3, ground("Taksim", new Vector3(48.5f, 0.15f, -88f)), 200f,
                "Kerem: 'Peronda makiniste sordum, adamı tanımadı. Demiryolundan biri değil bu.'");
            Echo(root, ghost, 4, Roof(ground("Galata", new Vector3(-22f, 0.15f, 10f))), 0f,
                "Kerem: 'Çatıdan izledim. Devriye geçerken saklandı. Polis olsa saklanmazdı.'");
            Echo(root, ghost, 5, ground("Pier", new Vector3(-20f, 0.15f, 59f)), 180f,
                "Kerem: 'Paketi kapmaya çalıştı, kaçarken kartını düşürdü. Üstünde tek kelime: Antika.'");

            Suspect(root, ground("Galata", new Vector3(-14f, 2.5f, -21f)), 330f, "Female_Adult_09", "Makinist Suzan", false,
                "O gece son seferdeydim. Ellerim hep gres yağı, kâğıt kalem tutmam.",
                "Ben mi? Kerem perona gelip bana o adamı sordu. Ben sadece treni bekliyordum.");
            Suspect(root, ground("Galata", new Vector3(-17f, 2.5f, -22f)), 0f, "Business_Male_02", "Komiser Vedat", false,
                "O dosya kapandı. Devriyemi yaptım, raporumu yazdım. Kurcalama.",
                "Beni mi suçluyorsun? O gece o sokaktan geçen devriye bendim. Saklanan bendim diyemezsin.");
            Suspect(root, ground("Galata", new Vector3(-20f, 2.5f, -21f)), 30f, "Male_Adult_10", "Mahir Bey", true,
                "Eski şeyleri severim: kurmalı saatler, el yazmaları. Mürekkep insanın eline siniyor işte.",
                "On yıldır bu tik takı taşıyorum. Paketi satacaktım, kapı Kerem'i içeri aldı. Al, bu onun anahtarı.");
        }

        /// <summary>The highest walkable surface above a point (the echo that needs the hook).</summary>
        private static Vector3 Roof(Vector3 p) =>
            Physics.Raycast(p + Vector3.up * 40f, Vector3.down, out var hit, 60f, ~0, QueryTriggerInteraction.Ignore) ? hit.point : p;

        private static void Echo(Transform root, Material ghost, int number, Vector3 position, float yaw, string text)
        {
            var go = EditorUtil.Empty("Echo_" + number, root, position);
            go.transform.rotation = Quaternion.Euler(0f, yaw, 0f);
            var show = EditorUtil.Empty("Ghost", go.transform);
            var person = CityRefresh.Body("Male_Adult_02", show.transform);
            if (person != null)
                foreach (var r in person.GetComponentsInChildren<Renderer>(true))
                {
                    var mats = r.sharedMaterials;
                    for (int i = 0; i < mats.Length; i++) mats[i] = ghost;
                    r.sharedMaterials = mats;
                    r.shadowCastingMode = ShadowCastingMode.Off;
                }
            EditorUtil.Cylinder("Beam", show.transform, new Vector3(0f, 2.4f, 0f), 0.06f, 22f, ghost, false);
            var light = EditorUtil.Empty("Light", show.transform, new Vector3(0f, 1.4f, 0.6f)).AddComponent<Light>();
            light.type = LightType.Point;
            light.color = new Color(0.3f, 0.95f, 0.9f);
            light.range = 6f;
            light.intensity = 3f;
            show.SetActive(false);

            var trigger = go.AddComponent<CapsuleCollider>();
            trigger.isTrigger = true;
            trigger.center = new Vector3(0f, 0.95f, 0f);
            trigger.height = 1.9f;
            trigger.radius = 0.5f;
            go.layer = EditorUtil.Layer("Interactable");
            var echo = go.AddComponent<EchoMemory>();
            EditorUtil.SetInt(echo, "echoNumber", number);
            EditorUtil.SetString(echo, "memory", text);
            EditorUtil.SetRef(echo, "ghost", show);
        }

        private static void Suspect(Transform root, Vector3 position, float yaw, string model, string name, bool guilty, string alibi, string answer)
        {
            var go = EditorUtil.Empty("Suspect_" + name, root, position);
            go.transform.rotation = Quaternion.Euler(0f, yaw, 0f);
            CityRefresh.Body(model, go.transform);
            var c = go.AddComponent<CapsuleCollider>();
            c.center = new Vector3(0f, 0.9f, 0f);
            c.height = 1.8f;
            c.radius = 0.28f;
            EditorUtil.SetLayerRecursive(go, EditorUtil.Layer("Interactable"));
            var s = go.AddComponent<CaseSuspect>();
            EditorUtil.SetString(s, "suspectName", name);
            EditorUtil.SetString(s, "alibi", alibi);
            EditorUtil.SetString(s, "answer", answer);
            EditorUtil.SetBool(s, "guilty", guilty);
        }
    }
}
