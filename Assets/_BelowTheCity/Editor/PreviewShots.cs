using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace BelowTheCity.EditorTools
{
    /// <summary>Saves still pictures of the PART 13-14 additions to ArtSource/shots (scenes are not changed).</summary>
    internal static class PreviewShots
    {
        private static readonly (string scene, string name, Vector3 from, Vector3 at)[] Shots =
        {
            (BTCPaths.IstanbulScene, "01_simit", new Vector3(-34f, 2.0f, 23.5f), new Vector3(-37.8f, 1.2f, 29f)),
            (BTCPaths.IstanbulScene, "02_sahil", new Vector3(-8f, 2.4f, 27f), new Vector3(0f, 0.9f, 35f)),
            (BTCPaths.IstanbulScene, "03_galata", new Vector3(-40f, 4.2f, -22.5f), new Vector3(-24f, 7.5f, 2f)),
            (BTCPaths.IstanbulScene, "04_cayci", new Vector3(-29.5f, 4.1f, -9.5f), new Vector3(-34.6f, 3.3f, -5.3f)),
            (BTCPaths.IstanbulScene, "05_taksim", new Vector3(49f, 2.3f, -56f), new Vector3(43f, 1.6f, -65f)),
            (BTCPaths.IstanbulScene, "06_manav", new Vector3(38f, 2.0f, -85.5f), new Vector3(34.4f, 1.3f, -91.2f)),
            (BTCPaths.IstanbulScene, "07_cadde", new Vector3(10f, 3.2f, -30f), new Vector3(24f, 7f, 10f)),
            (BTCPaths.IstanbulScene, "08_kuleler", new Vector3(66f, 2.6f, 8f), new Vector3(82f, 14f, -30f)),
            (BTCPaths.IstanbulScene, "09_apartman", new Vector3(-57f, 2.6f, -48f), new Vector3(-44f, 7f, -78f)),
            (BTCPaths.IstanbulScene, "10_araba", new Vector3(34.5f, 1.7f, 21.5f), new Vector3(30f, 0.7f, 16.5f)),
            (BTCPaths.IstanbulScene, "13_ejderha", new Vector3(34f, 2.6f, -67f), new Vector3(25f, 2.4f, -77f)),
            (BTCPaths.IstanbulScene, "14_tramvay", new Vector3(16.5f, 2.2f, -86f), new Vector3(10f, 1.9f, -96f)),
            (BTCPaths.IstanbulScene, "15_telefon", new Vector3(-23.5f, 1.9f, 24.8f), new Vector3(-26f, 1.3f, 28.5f)),
            (BTCPaths.IstanbulScene, "16_jenerator", new Vector3(-44.6f, 2f, 30.4f), new Vector3(-48f, 0.8f, 33f)),
            (BTCPaths.MetroScene, "11_sarnic", new Vector3(4.5f, -1.6f, 154.5f), new Vector3(4.6f, -3f, 168f)),
            (BTCPaths.DistrictZeroScene, "12_tas", new Vector3(-5.6f, 1.9f, -2.6f), new Vector3(-10.6f, 1.3f, 0f))
        };

        [MenuItem("Below The City/Extras/Save Preview Shots", priority = 61)]
        private static void Save()
        {
            if (EditorApplication.isPlaying) { Debug.LogWarning("[BTC Extras] Stop Play mode first."); return; }
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            const string folder = "ArtSource/shots";
            Directory.CreateDirectory(folder);
            RemoveLeftovers();
            // DontSave: opening a scene unloads unreferenced textures otherwise
            var texture = new RenderTexture(1280, 720, 24, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB) { hideFlags = HideFlags.HideAndDontSave };
            var image = new Texture2D(1280, 720, TextureFormat.RGB24, false) { hideFlags = HideFlags.HideAndDontSave };
            string open = null;
            foreach (var shot in Shots)
            {
                if (open != shot.scene) { EditorSceneManager.OpenScene(shot.scene); open = shot.scene; }
                var go = new GameObject("PreviewCamera") { hideFlags = HideFlags.HideAndDontSave };
                var cam = go.AddComponent<Camera>();
                if (Camera.main != null) cam.CopyFrom(Camera.main);
                cam.fieldOfView = 55f;
                cam.targetTexture = texture;
                cam.GetUniversalAdditionalCameraData().renderPostProcessing = true;
                go.transform.SetPositionAndRotation(shot.from, Quaternion.LookRotation(shot.at - shot.from));
                cam.Render();
                RenderTexture.active = texture;
                image.ReadPixels(new Rect(0, 0, 1280, 720), 0, 0);
                image.Apply();
                RenderTexture.active = null;
                File.WriteAllBytes($"{folder}/{shot.name}.jpg", image.EncodeToJPG(88));
                cam.targetTexture = null;
                Object.DestroyImmediate(go);
            }
            Object.DestroyImmediate(texture);
            Object.DestroyImmediate(image);
            EditorSceneManager.OpenScene(BTCPaths.IstanbulScene);
            Debug.Log("[BTC Extras] Preview shots saved to " + folder);
        }

        /// <summary>A hidden camera survives scene changes, so one left by an interrupted run is removed first.</summary>
        private static void RemoveLeftovers()
        {
            foreach (var c in Resources.FindObjectsOfTypeAll<Camera>())
                if (c.name == "PreviewCamera") Object.DestroyImmediate(c.gameObject);
        }
    }
}
