using BelowTheCity.Core;
using BelowTheCity.World;
using System.Collections.Generic;
using BelowTheCity.Player;
using BelowTheCity.Story;
using UnityEditor;
using UnityEngine;

namespace BelowTheCity.EditorTools
{
    /// <summary>PART 16: shortcuts for testing the dark city in Play mode (Editor only, not in the build).</summary>
    internal static class StoryTestMenu
    {
        private const string Cut = "Below The City/Dev/Play mode: Cut the power", Run = "Below The City/Dev/Play mode: Start the 3 generators";

        private static bool Ready => EditorApplication.isPlaying && WorldStateManager.Instance != null;

        [MenuItem(Cut, priority = 210)]
        private static void CutPower() => WorldStateManager.Instance.SetFlag(WorldFlags.PackageDelivered);

        [MenuItem(Run, priority = 211)]
        private static void StartGenerators()
        {
            for (int i = 0; i < CityDistricts.Count; i++) WorldStateManager.Instance.SetFlag(CityDistricts.FlagOf((CityDistrict)i));
        }

        private const string Next = "Below The City/Dev/Play mode: Next story place %#j", Fly = "Below The City/Dev/Play mode: Go to the dragon", Last = "Below The City/Dev/Play mode: Last scene";
        private static int place;

        /// <summary>Puts the player in front of the phones, generators, parts, writings ... one after the other.</summary>
        [MenuItem(Next, priority = 212)]
        private static void NextPlace()
        {
            var kerem = GameObject.Find("Finale/Kerem");
            if (kerem != null) { Stand(kerem.transform, 4f); return; }
            var all = new List<Component>();
            all.AddRange(Object.FindObjectsByType<PhoneBooth>(FindObjectsSortMode.InstanceID));
            all.AddRange(Object.FindObjectsByType<BackupGenerator>(FindObjectsSortMode.InstanceID));
            all.AddRange(Object.FindObjectsByType<GeneratorPart>(FindObjectsSortMode.InstanceID));
            all.AddRange(Object.FindObjectsByType<KeremTrace>(FindObjectsSortMode.InstanceID));
            all.AddRange(Object.FindObjectsByType<HiddenWriting>(FindObjectsSortMode.InstanceID));
            if (all.Count == 0) return;
            var target = all[place++ % all.Count];
            Debug.Log("[BTC Test] " + place + "/" + all.Count + "  " + target.GetType().Name + "  " + target.name + "  " + target.transform.position);
            Stand(target.transform, 3.5f);
        }

        /// <summary>Core awake + power back, then the city again: Kerem at the tower, the dragon above.</summary>
        [MenuItem(Last, priority = 214)]
        private static void LastScene()
        {
            var w = WorldStateManager.Instance;
            foreach (var flag in new[] { WorldFlags.PackageDelivered, WorldFlags.SignalTraced, WorldFlags.StationZeroFound, WorldFlags.CoreActivated }) w.SetFlag(flag);
            for (int i = 0; i < w.EnergyNodesRequired; i++) w.RepairEnergyNode("test." + i);
            UnityEngine.SceneManagement.SceneManager.LoadScene(UnityEngine.SceneManagement.SceneManager.GetActiveScene().name);
        }

        [MenuItem(Fly, priority = 213)]
        private static void ToDragon()
        {
            var dragon = Object.FindFirstObjectByType<DragonMount>();
            if (dragon != null) Stand(dragon.transform, 4f);
        }

        /// <summary>First free spot around the target, looking at it.</summary>
        private static void Stand(Transform target, float distance)
        {
            var player = PlayerLocator.Player != null ? PlayerLocator.Player.GetComponentInParent<PlayerController>() : null;
            if (player == null) return;
            foreach (float angle in new[] { 0f, 180f, 90f, 270f, 45f, 315f, 135f, 225f })
            {
                Vector3 p = target.position + Quaternion.Euler(0f, target.eulerAngles.y + angle, 0f) * Vector3.forward * distance + Vector3.up * 1.6f;
                if (Physics.CheckSphere(p, 0.4f, ~0, QueryTriggerInteraction.Ignore)) continue;
                if (!Physics.Raycast(p, Vector3.down, out var ground, 4f, ~0, QueryTriggerInteraction.Ignore)) continue;
                if (Mathf.Abs(ground.point.y - target.position.y) > 0.6f) continue;   // not into the water or off the roof
                Vector3 look = target.position - ground.point;
                look.y = 0f;
                player.Teleport(ground.point + Vector3.up * 0.1f, Quaternion.LookRotation(look));
                return;
            }
            if (distance > 1.2f) { Stand(target, distance - 0.8f); return; }
            Debug.LogWarning("[BTC Test] No free place beside " + target.name);
        }

        [MenuItem(Next, true)] private static bool CanNext() => Ready;
        private const string Tune = "Below The City/Dev/Play mode: Name the music %#m";

        [MenuItem(Tune, priority = 215)]
        private static void NameTheMusic()
        {
            var clip = BelowTheCity.Audio.AudioManager.Instance != null ? BelowTheCity.Audio.AudioManager.Instance.CurrentMusic : null;
            Debug.Log("[BTC Test] Music: " + (clip != null ? clip.name : "none"));
        }

        [MenuItem(Tune, true)] private static bool CanName() => Ready;
        [MenuItem(Last, true)] private static bool CanLast() => Ready;
        [MenuItem(Fly, true)] private static bool CanFly() => Ready;
        [MenuItem(Cut, true)] private static bool CanCut() => Ready;
        [MenuItem(Run, true)] private static bool CanStart() => Ready;
    }
}
