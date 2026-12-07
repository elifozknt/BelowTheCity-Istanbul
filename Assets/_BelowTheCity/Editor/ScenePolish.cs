using BelowTheCity.Audio;
using BelowTheCity.Core;
using BelowTheCity.World;
using Unity.Cinemachine;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace BelowTheCity.EditorTools
{
    /// <summary>
    /// PART 4 pass run by every scene builder just before saving: soundtrack + ambience rules, 3D loops on
    /// sparks and lifts, firework audio, camera-shake listeners, animated water, and a light/culling budget.
    /// Kept in one place so the Part 1-3 builders stay unchanged apart from one call.
    /// </summary>
    internal static class ScenePolish
    {
        public static void Apply(BTCAssets a)
        {
            var scene = SceneManager.GetActiveScene();
            var systems = GameObject.Find("--- SYSTEMS ---");
            var parent = systems != null ? systems.transform : null;

            AddSceneAudio(scene.name, parent);
            AddImpulseListeners();
            AddLoops(a);
            AnimateWater(a);
            int shadowsOff = LightBudget();
            CameraCulling();

            Debug.Log($"[BTC Setup] Polish '{scene.name}': audio, impulse listeners, loops, water, {shadowsOff} point/spot shadows disabled.");
        }

        // ---------------------------------------------------------------- audio

        private static void AddSceneAudio(string sceneName, Transform parent)
        {
            var go = EditorUtil.Empty("SceneAudio", parent);
            var audio = go.AddComponent<SceneAudio>();
            var so = new SerializedObject(audio);
            var rules = so.FindProperty("rules");

            void Rule(int i, string requiredFlag, PowerRequirement power, MusicId music, AmbienceId ambience)
            {
                rules.InsertArrayElementAtIndex(i);
                var r = rules.GetArrayElementAtIndex(i);
                r.FindPropertyRelative("when.requiredFlag").stringValue = requiredFlag ?? "";
                r.FindPropertyRelative("when.forbiddenFlag").stringValue = "";
                r.FindPropertyRelative("when.surfacePower").enumValueIndex = (int)power;
                r.FindPropertyRelative("when.minEnergyNodes").intValue = 0;
                r.FindPropertyRelative("music").enumValueIndex = (int)music;
                r.FindPropertyRelative("ambience").enumValueIndex = (int)ambience;
            }

            MusicId music = MusicId.Istanbul;
            AmbienceId ambience = AmbienceId.City;
            rules.arraySize = 0;
            if (sceneName == SceneIds.Istanbul)
            {
                Rule(0, WorldFlags.CoreActivated, PowerRequirement.Any, MusicId.Finale, AmbienceId.Sea);
                Rule(1, WorldFlags.PackageDelivered, PowerRequirement.PowerOff, MusicId.Metro, AmbienceId.Sea); // blackout
            }
            else if (sceneName == SceneIds.Metro)
            {
                music = MusicId.Metro; ambience = AmbienceId.Metro;
            }
            else if (sceneName == SceneIds.DistrictZero)
            {
                music = MusicId.DistrictZero; ambience = AmbienceId.DistrictZero;
                Rule(0, WorldFlags.CoreActivated, PowerRequirement.Any, MusicId.Finale, AmbienceId.DistrictZero);
            }
            so.FindProperty("defaultMusic").enumValueIndex = (int)music;
            so.FindProperty("defaultAmbience").enumValueIndex = (int)ambience;
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        private static AudioSource Loop3D(GameObject go, AudioClip clip, float volume, float maxDistance)
        {
            var src = go.GetComponent<AudioSource>();
            if (src == null) src = go.AddComponent<AudioSource>();
            src.clip = clip;
            src.loop = true;
            src.playOnAwake = false;
            src.spatialBlend = 1f;
            src.volume = volume;
            src.minDistance = 2f;
            src.maxDistance = maxDistance;
            src.rolloffMode = AudioRolloffMode.Linear;
            src.dopplerLevel = 0f;
            return src;
        }

        private static void AddLoops(BTCAssets a)
        {
            if (a.AudioLib == null) return;
            foreach (var ps in Object.FindObjectsByType<ParticleSystem>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            {
                if (ps.name != "FaultSparks" || a.AudioLib.sparkLoop == null) continue;
                Loop3D(ps.gameObject, a.AudioLib.sparkLoop, 0.6f, 18f);
                EditorUtil.SetRef(EditorUtil.GetOrAdd<LoopWhileParticles>(ps.gameObject), "particles", ps);
            }
            foreach (var p in Object.FindObjectsByType<MovingPlatform>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            {
                if (a.AudioLib.elevatorLoop == null) continue;
                EditorUtil.SetRef(p, "motorAudio", Loop3D(p.gameObject, a.AudioLib.elevatorLoop, 0.7f, 20f));
            }
            var party = GameObject.Find("CityAwake_Celebration");
            if (party == null)
                foreach (var t in Object.FindObjectsByType<Transform>(FindObjectsInactive.Include, FindObjectsSortMode.None))
                    if (t.name == "CityAwake_Celebration") { party = t.gameObject; break; }
            if (party != null) EditorUtil.GetOrAdd<FireworkAudio>(party);
        }

        // ---------------------------------------------------------------- camera

        private static void AddImpulseListeners()
        {
            foreach (var cam in Object.FindObjectsByType<CinemachineCamera>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            {
                var l = EditorUtil.GetOrAdd<CinemachineImpulseListener>(cam.gameObject);
                l.ChannelMask = 1;       // set explicitly: Reset() is not guaranteed for script-added components
                l.Gain = 1f;
                l.UseCameraSpace = true;
                EditorUtility.SetDirty(l);
            }
        }

        /// <summary>Small/far objects stop rendering early (layer cull distances) - cheap and invisible in play.</summary>
        private static void CameraCulling()
        {
            var main = Camera.main;
            if (main == null) return;
            var d = new float[32];
            int npc = EditorUtil.Layer("NPC"), interactable = EditorUtil.Layer("Interactable");
            if (npc > 0) d[npc] = 140f;
            if (interactable > 0) d[interactable] = 90f;
            main.layerCullDistances = d;
            main.layerCullSpherical = true;
        }

        // ---------------------------------------------------------------- water + lights

        private static void AnimateWater(BTCAssets a)
        {
            var water = a.M("Water");
            if (water == null) return;
            foreach (var r in Object.FindObjectsByType<MeshRenderer>(FindObjectsInactive.Include, FindObjectsSortMode.None))
                if (r.sharedMaterial == water) EditorUtil.GetOrAdd<SurfaceScroll>(r.gameObject);
        }

        /// <summary>
        /// URP renders additional-light shadows into a shared atlas: every shadowed point light costs six views.
        /// Only lights named "...Key..." or directional lights keep shadows.
        /// </summary>
        private static int LightBudget()
        {
            int changed = 0;
            foreach (var l in Object.FindObjectsByType<Light>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            {
                if (l.type == LightType.Directional || l.name.Contains("Key")) continue;
                if (l.shadows == LightShadows.None) continue;
                l.shadows = LightShadows.None;
                changed++;
            }
            return changed;
        }
    }
}
