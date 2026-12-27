#if UNITY_EDITOR || BTC_FILM
using System.Collections;
using System.Linq;
using BelowTheCity.Abilities;
using BelowTheCity.Combat;
using BelowTheCity.Core;
using BelowTheCity.Interaction;
using BelowTheCity.Missions;
using BelowTheCity.Player;
using BelowTheCity.SideJobs;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using Object = UnityEngine.Object;

namespace BelowTheCity.Film
{
    /// <summary>Takes 13-17: the features that the first ten takes do not show. With the HUD, as the player sees them.</summary>
    internal static partial class FilmDirector
    {
        /// <summary>Front wall and roof of the shop row in Karaköy, measured in the scene.</summary>
        private static bool Shops(float x, out Vector3 wall, out float roof)
        {
            wall = default;
            roof = 0f;
            if (!Physics.Raycast(new Vector3(x, 1.8f, 21f), Vector3.back, out var w, 40f, ~0, QueryTriggerInteraction.Ignore)) return false;
            wall = w.point;
            if (!Physics.Raycast(new Vector3(x, 40f, w.point.z - 2f), Vector3.down, out var r, 60f, ~0, QueryTriggerInteraction.Ignore)) return false;
            roof = r.point.y;
            return true;
        }

        /// <summary>Stands in front of something with a free view of it.</summary>
        private static void StandAt(Transform what, float distance)
        {
            for (int i = 0; i < 16; i++)
            {
                Vector3 p = what.position + Quaternion.Euler(0f, i * 22.5f, 0f) * what.forward * distance;
                if (!NavMesh.SamplePosition(p, out var hit, 0.8f, NavMesh.AllAreas) || Vector3.Distance(Flat(hit.position), Flat(p)) > 0.5f) continue;
                if (Physics.Linecast(hit.position + Vector3.up * 1.4f, what.position + Vector3.up * 0.7f, out var block, ~0, QueryTriggerInteraction.Ignore)
                    && !block.transform.IsChildOf(what) && Vector3.Distance(block.point, what.position) > 1f) continue;
                Put(hit.position, what.position);
                return;
            }
            Debug.LogWarning("[BTC Film] no free place at " + what.name);
            Put(what.position + what.forward * distance, what.position);
        }

        private static IEnumerator Take13Moves()
        {
            yield return Load(0, 5f);
            Player.GetComponent<PlayerHealth>().Invulnerable = true;
            Put(new Vector3(-8f, 0.2f, 34f), new Vector3(-60f, 0f, 34f));
            LookAt(new Vector3(-60f, 1.6f, 33f), 300f);
            yield return Wait(1f);
            Roll("13_moves");
            // crouch, roll, punch
            yield return Press(Key.X);
            held.Add(Key.W);
            yield return Wait(1.8f);
            held.Clear();
            yield return Press(Key.X);
            held.Add(Key.W);
            yield return Wait(0.5f);
            yield return Press(Key.C);
            yield return Wait(0.9f);
            held.Clear();
            yield return Press(Key.B);
            yield return Wait(0.45f);
            yield return Press(Key.B);
            yield return Wait(0.6f);
            Mark("hook");
            if (Shops(-26f, out var wall, out float roof))
            {
                Put(new Vector3(-26f, 0.2f, wall.z + 12f), new Vector3(-26f, 0f, wall.z));
                LookAt(new Vector3(-26f, roof - 0.7f, wall.z), 300f);
                yield return Wait(1f);
                yield return Press(Key.Z);
                yield return Wait(2f);
                Mark("glide");
                Put(new Vector3(-26f, roof + 0.1f, wall.z - 5f), new Vector3(-26f, roof, wall.z + 30f));
                LookAt(new Vector3(-26f, roof + 1f, wall.z + 40f), 300f);
                yield return Wait(0.8f);
                held.Add(Key.W); held.Add(Key.LeftShift);
                yield return Until(() => At.z > wall.z - 1.2f, 3f);
                yield return Press(Key.Space);
                yield return Wait(0.25f);
                yield return Press(Key.Space);
                yield return Wait(0.35f);
                held.Add(Key.Space);
                yield return Wait(3f);
                held.Clear();
                Mark("slam");
                Put(new Vector3(-26f, roof + 0.1f, wall.z - 3f), new Vector3(-26f, roof, wall.z + 30f));
                LookAt(new Vector3(-26f, 0f, wall.z + 14f), 300f);
                yield return Wait(0.6f);
                held.Add(Key.W); held.Add(Key.LeftShift);
                yield return Until(() => At.z > wall.z - 0.6f, 3f);
                yield return Press(Key.Space);
                yield return Wait(0.3f);
                yield return Press(Key.X);
                held.Clear();
                yield return Wait(1.4f);
            }
            Mark("echo");
            yield return Press(Key.H);
            yield return Wait(2f);
            Mark("looks");
            LookAt(At + new Vector3(-10f, 3f, 12f), 200f);
            for (int i = 0; i < 5; i++) { yield return Press(Key.L); yield return Wait(0.6f); }
            Mark("map");
            yield return Press(Key.M);
            yield return Wait(1.8f);
            yield return Press(Key.M);
            yield return Wait(0.3f);
            Mark("phone");
            yield return Press(Key.Tab);
            yield return Wait(1.8f);
            yield return Press(Key.Tab);
            Mark("scan");
            yield return Press(Key.Q);
            yield return Wait(1.8f);
        }

        private static IEnumerator Take14Chase()
        {
            yield return Load(0, 4.5f);
            Skip("delivery_van");
            var car = GameObject.Find("Vehicle_DeliveryVan").transform;
            Put(car.position + new Vector3(-3.4f, 0f, 2.2f), car.position);
            LookAt(car, 0.7f);
            yield return Wait(1f);
            yield return Press(Key.F);
            yield return Wait(0.6f);
            lookAt = null;
            Skip("pier_dropoff");
            Player.GetComponent<PlayerHealth>().Invulnerable = true;
            var driving = Host.StartCoroutine(Guard(Drive(car, 60f, false)));
            yield return Until(() => Object.FindObjectsByType<PursuerCar>(FindObjectsSortMode.None).Any(p => p.Engaged && Vector3.Distance(p.transform.position, car.position) < 30f), 40f);
            Roll("14_chase");
            for (float t = 0f; t < 13f; t += Step)
            {
                var foe = Object.FindObjectsByType<PursuerCar>(FindObjectsSortMode.None).Where(p => p.Engaged && !p.IsWrecked).OrderBy(p => Vector3.Distance(p.transform.position, car.position)).FirstOrDefault();
                if (foe != null && t > 1.5f) { LookAt(foe.transform, 1f, 200f); left = aimError < 6f; } else { lookAt = null; left = false; }
                yield return null;
            }
            Host.StopCoroutine(driving);
        }

        private static IEnumerator Take15Drone()
        {
            yield return Load(1, 4.5f);
            Skip("drone_down");
            yield return Wait(1f);
            Player.GetComponent<PlayerHealth>().Invulnerable = true;
            var drone = Find<SignalDrone>();
            if (drone == null) { Debug.LogWarning("[BTC Film] no drone"); yield break; }
            var d = drone.transform;
            for (int i = 0; i < 12; i++)   // it hovers above the street: find the ground around it
            {
                Vector3 p = Flat(d.position) + Quaternion.Euler(0f, i * 30f, 0f) * Vector3.forward * 15f;
                if (!NavMesh.SamplePosition(p, out var hit, 3f, NavMesh.AllAreas) || Physics.Linecast(hit.position + Vector3.up * 1.6f, d.position, out var block, ~0, QueryTriggerInteraction.Ignore) && !block.transform.IsChildOf(d)) continue;
                Put(hit.position, d.position);
                break;
            }
            LookAt(d, 0f, 260f);
            yield return Wait(0.8f);
            Roll("15_drone");
            yield return Press(Key.Digit5);
            yield return Wait(0.4f);
            for (float t = 0f; t < 11f && !drone.Down; t += Step)
            {
                LookAt(d, 0f, 260f);
                right = true;
                Set(Key.W, Vector3.Distance(d.position, At) > 14f);
                left = aimError < 2.5f && Mathf.Repeat(t, 0.24f) < 0.12f;
                if (Player.GetComponent<PlayerWeapon>().Magazine == 0) { left = false; yield return Press(Key.R); }
                yield return null;
            }
            Rest();
            LookAt(d, 0f, 260f);
            yield return Wait(3f);
        }

        private static IEnumerator Take16Extras()
        {
            yield return Load(0, 5f);
            var crate = Object.FindObjectsByType<SupplyCrate>(FindObjectsSortMode.None).OrderBy(c => Vector3.Distance(c.transform.position, new Vector3(-24f, 0f, 30f))).First().transform;
            StandAt(crate, 2f);
            LookAt(crate, 0.5f, 300f);
            yield return Wait(1f);
            Roll("16_extras");
            Mark("crate");
            yield return Use(crate, 0.5f);
            yield return Wait(3.6f);
            var vendor = Object.FindObjectsByType<StreetVendor>(FindObjectsSortMode.None).OrderBy(c => Vector3.Distance(c.transform.position, At)).First().transform;
            StandAt(vendor, 2.1f);
            LookAt(vendor, 1.3f, 300f);
            yield return Wait(0.8f);
            Mark("vendor");
            yield return Use(vendor, 1.3f);
            yield return Wait(2.6f);
            var log = Object.FindObjectsByType<LostCourierLog>(FindObjectsSortMode.None).OrderBy(c => Vector3.Distance(c.transform.position, At)).First().transform;
            StandAt(log, 1.9f);
            LookAt(log, 0.2f, 300f);
            yield return Wait(0.8f);
            Mark("log");
            yield return Use(log, 0.2f);
            yield return Wait(2.6f);
            var job = Object.FindObjectsByType<SideJobStarter>(FindObjectsSortMode.None).OrderBy(c => c.Job != null && c.Job.jobId == "race" ? 0 : 1).First().transform;
            StandAt(job, 1.4f);
            LookAt(job, 1f, 300f);
            yield return Wait(0.8f);
            Mark("job");
            yield return Use(job, 1f);
            yield return Wait(3f);
            Mark("shop");
            yield return Press(Key.K);
            yield return Wait(2.4f);
        }

        private static IEnumerator Take17Puzzle()
        {
            yield return LoadMetro();
            var stones = Object.FindObjectsByType<SymbolStone>(FindObjectsSortMode.None);
            if (stones.Length == 0) { Debug.LogWarning("[BTC Film] no stones"); yield break; }
            var s = stones[0].transform;
            StandAt(s, 2.4f);
            LookAt(s, 0.8f, 300f);
            yield return Wait(1f);
            Roll("17_puzzle");
            yield return Wait(0.6f);
            foreach (var stone in stones.OrderBy(x => Vector3.Distance(x.transform.position, s.position)).Take(2))
            {
                yield return Walk(stone.transform.position, 1.9f, false, 4f);
                yield return Use(stone.transform, 0.8f, 1.5f);
                yield return Wait(0.9f);
            }
        }

        private static IEnumerator LoadMetro()
        {
            yield return Load(2, 0.6f);
            SpawnPoint.PendingId = "metro_from_taksim";
            GameManager.Instance.TravelTo(SceneIds.Metro);
            yield return Wait(0.6f);
            yield return Until(() => GameManager.Instance.State == GameState.Playing && SceneManager.GetActiveScene().name == SceneIds.Metro && Player != null, 40f);
            yield return Wait(5f);
        }

        /// <summary>Writes into the log where in the clip something starts (for the edit).</summary>
        private static void Mark(string what) => Debug.Log($"[BTC Film] mark {what} at {recorder.Seconds:0.00}");
    }
}
#endif
