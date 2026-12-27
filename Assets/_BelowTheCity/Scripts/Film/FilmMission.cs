#if UNITY_EDITOR || BTC_FILM
using System.Collections;
using BelowTheCity.Core;
using BelowTheCity.Missions;
using BelowTheCity.Interaction;
using BelowTheCity.Story;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using Object = UnityEngine.Object;

namespace BelowTheCity.Film
{
    /// <summary>Take 28 checks PART 20 in the running game: every step of the dragon mission with the real keys, then the short way into the metro.</summary>
    internal static partial class FilmDirector
    {
        private static void LogStep(string when)
        {
            var m = MissionManager.Instance;
            var o = m.CurrentObjective;
            string text = o == null ? "-" : ObjectiveGuide.TryGet(o.targetId, out var guide, out _) && guide != null ? guide : o.description;
            Debug.Log($"[BTC Film] step {when} | {m.ObjectiveIndex + 1} | {(o == null ? "-" : o.targetId)} | {text} | marker {(m.TryGetMarkerPosition(out var p) ? p.ToString("0.0") : "none")}");
        }

        private static IEnumerator Take28Mission()
        {
            yield return Load(2, 1.5f);
            Roll("28_mission");
            yield return Wait(2f);
            LogStep("start");

            var valve = GameObject.Find("Generator_Taksim").transform;
            Vector3 wheel = default;
            foreach (var part in Object.FindObjectsByType<GeneratorPart>(FindObjectsSortMode.None))
                if (!part.IsBattery) wheel = part.transform.position;

            Put(valve.position + valve.forward * 2f, valve.position);
            yield return Use(valve, 0.9f);
            yield return Wait(0.3f);
            LogStep("valve open");
            float from = Time.time;
            yield return Walk(wheel, 1.6f, true, 16f);
            Debug.Log($"[BTC Film] step ran to the valve in {Time.time - from:0.0} s");
            foreach (var part in Object.FindObjectsByType<GeneratorPart>(FindObjectsSortMode.None))
                if (!part.IsBattery) yield return Use(part.transform, 1f);
            yield return Wait(1.5f);
            LogStep("taksim runs");

            var galata = GameObject.Find("Generator_Galata").transform;
            Put(galata.position + new Vector3(-1.9f, 0.1f, 0.4f), galata.position);
            yield return Wait(0.5f);
            LogStep("on the roof");
            yield return Use(galata, 0.9f);
            yield return Wait(1.5f);
            LogStep("galata runs");

            foreach (var part in Object.FindObjectsByType<GeneratorPart>(FindObjectsSortMode.None))
            {
                if (!part.IsBattery) continue;
                Put(part.transform.position + new Vector3(0f, 0f, -2f), part.transform.position);
                yield return Wait(1f);
                LogStep("on the pier");
                yield return Use(part.transform, 0.4f);
                yield return Wait(1f);
                LogStep("battery taken");
            }

            var karakoy = GameObject.Find("Generator_Karakoy").transform;
            Put(karakoy.position + karakoy.forward * 2f, karakoy.position);
            yield return Use(karakoy, 0.9f);
            yield return Wait(4f);
            LogStep("dragon awake");

            var dragon = Find<DragonMount>().transform;
            Put(dragon.position + dragon.right * 5f, dragon.position);
            yield return Walk(dragon.position, 3.6f, false, 4f);
            yield return Press(Key.F);
            yield return Wait(1f);
            LogStep("on the dragon");
            held.Add(Key.Space);
            yield return Wait(2f);
            held.Clear();
            LogStep("took off");
            yield return Wait(2f);

            // the short way: a new chapter 3, straight into the metro
            yield return Load(2, 1.5f);
            LogStep("start again");
            SpawnPoint.PendingId = "metro_from_taksim";
            GameManager.Instance.TravelTo(SceneIds.Metro);
            yield return Wait(0.6f);
            yield return Until(() => GameManager.Instance.State == GameState.Playing && SceneManager.GetActiveScene().name == SceneIds.Metro && Player != null, 40f);
            yield return Wait(1.5f);
            LogStep("in the metro");
        }
    }
}
#endif
