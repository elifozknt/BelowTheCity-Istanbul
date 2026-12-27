#if UNITY_EDITOR || BTC_FILM
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using BelowTheCity.AI;
using BelowTheCity.Combat;
using BelowTheCity.Core;
using BelowTheCity.Interfaces;
using BelowTheCity.Player;
using BelowTheCity.Story;
using BelowTheCity.World;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using Object = UnityEngine.Object;

namespace BelowTheCity.Film
{
    /// <summary>
    /// Takes 18-26: shots for the trailer. The game runs as always; only the camera is moved by hand and the HUD is hidden.
    /// Take 27: a Unity Profiler recording (development build).
    /// </summary>
    internal static partial class FilmDirector
    {
        private struct Pose
        {
            public Vector3 At, Look;
            public float Fov;
            public Pose(Vector3 at, Vector3 look, float fov = 50f) { At = at; Look = look; Fov = fov; }
        }

        private static Func<Pose> cine;
        private static bool clean;
        private static readonly List<Canvas> hidden = new List<Canvas>();

        /// <summary>Called every frame by Hands().</summary>
        private static void PlaceCamera(Camera cam)
        {
            if (cam == null) return;
            var brain = cam.GetComponent("CinemachineBrain") as Behaviour;
            if (brain != null && brain.enabled != (cine == null)) brain.enabled = cine == null;
            if (clean)
                foreach (var c in Object.FindObjectsByType<Canvas>(FindObjectsInactive.Exclude, FindObjectsSortMode.None))
                    if (c.enabled && c.sortingOrder < 1000) { c.enabled = false; hidden.Add(c); }
            if (cine == null) return;
            Pose p;
            try { p = cine(); }
            catch (Exception e) { Debug.LogWarning("[BTC Film] camera lost its subject: " + e.Message); cine = null; return; }
            cam.transform.SetPositionAndRotation(p.At, Quaternion.LookRotation(p.Look - p.At));
            cam.fieldOfView = p.Fov;
        }

        private static void Clean(bool on)
        {
            clean = on;
            cine = null;
            if (!on)
            {
                foreach (var c in hidden) if (c != null) c.enabled = true;
                hidden.Clear();
                return;
            }
            foreach (var b in Object.FindObjectsByType<ObjectiveBeacon>(FindObjectsSortMode.None)) b.gameObject.SetActive(false);
        }

        /// <summary>One camera move. The number the function gets runs from 0 to 1.</summary>
        private static IEnumerator Shot(string name, float seconds, Func<float, Pose> move)
        {
            float t = 0f;
            Mark(name);
            cine = () => move(Mathf.Clamp01(t / seconds));
            while (t < seconds) { yield return null; t += Step; }
        }

        private static Vector3 V(float x, float y, float z) => new Vector3(x, y, z);
        private static Vector3 Mix(Vector3 a, Vector3 b, float t) => Vector3.LerpUnclamped(a, b, t);
        private static readonly Vector3 Tower = new Vector3(-25f, 20f, -9f);

        private static IEnumerator Take18City()
        {
            yield return Load(0, 5f);
            Clean(true);
            Roll("18_city");
            yield return Shot("sea", 5.5f, t => new Pose(Mix(V(42f, 26f, 165f), V(2f, 19f, 82f), t), Tower, 42f));
            yield return Shot("crane", 4.5f, t => new Pose(Mix(V(-22f, 1.6f, 44f), V(-24f, 10f, 34f), t), V(-25f, 15f, -9f), 52f));
            yield return Shot("roofs", 4.5f, t => new Pose(Mix(V(-78f, 34f, 34f), V(-50f, 27f, 22f), t), V(4f, 8f, -50f), 48f));
            yield return Shot("tower", 4.5f, t => new Pose(Tower + Quaternion.Euler(0f, 40f + t * 45f, 0f) * V(0f, 9f, 26f), Tower + V(0f, 1f, 0f), 50f));
        }

        private static IEnumerator Take19Power()
        {
            yield return Load(0, 5f);
            var w = WorldStateManager.Instance;
            Clean(true);
            Roll("19_power");
            Host.StartCoroutine(After(1.2f, () => w.SetFlag(WorldFlags.PackageDelivered)));
            yield return Shot("cut", 7.5f, t => new Pose(Mix(V(24f, 34f, 84f), V(20f, 32f, 76f), t), V(-22f, 9f, -22f), 52f));
            var phone = GameObject.Find("PhoneBooth_2").transform;
            Put(phone.position + V(-1.2f, 0f, 3.4f), phone.position);
            yield return Shot("phone", 4f, t => new Pose(phone.position + Mix(V(3.4f, 0.7f, 6.4f), V(2.4f, 1f, 5f), t), phone.position + V(-0.4f, 1.5f, 0f), 46f));
            Host.StartCoroutine(After(1f, () => { for (int i = 0; i < CityDistricts.Count; i++) w.SetFlag(CityDistricts.FlagOf((CityDistrict)i)); }));
            yield return Shot("back", 6f, t => new Pose(Mix(V(20f, 32f, 76f), V(26f, 36f, 88f), t), V(-22f, 9f, -22f), 52f));
        }

        private static IEnumerator After(float seconds, Action what) { yield return Wait(seconds); what(); }

        private static IEnumerator Take20Car()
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
            var driving = Host.StartCoroutine(Guard(Drive(car, 60f, false)));
            yield return Wait(4f);
            Clean(true);
            Roll("20_car");
            Func<Vector3, Vector3> on = v => car.position + Quaternion.Euler(0f, car.eulerAngles.y, 0f) * v;
            yield return Shot("front", 4f, t => new Pose(on(Mix(V(1.9f, 0.55f, 5.2f), V(1.2f, 0.45f, 4.4f), t)), on(V(0f, 0.55f, 0f)), 58f));
            yield return Shot("side", 4f, t => new Pose(on(Mix(V(4.2f, 0.9f, 1.8f), V(4f, 0.8f, -0.8f), t)), on(V(0f, 0.6f, 0.2f)), 56f));
            yield return Shot("rear", 4f, t => new Pose(on(Mix(V(-0.9f, 0.75f, -5.4f), V(0.6f, 0.9f, -4.8f), t)), on(V(0f, 0.9f, 6f)), 68f));
            yield return Shot("wheel", 3f, t => new Pose(on(V(1.75f, 0.45f, -1.9f)), on(V(0.75f, 0.45f, 3f)), 62f));
            yield return Shot("driver", 3f, t => new Pose(on(V(0.75f, 1.35f, 2.1f)), on(V(0f, 0.95f, 0f)), 48f));
            Host.StopCoroutine(driving);
        }

        private static IEnumerator Take21Blast()
        {
            yield return Load(0, 5f);
            Skip("pier_ambush");   // the barrels stand on the pier from here on
            Player.GetComponent<PlayerHealth>().Invulnerable = true;
            foreach (var e in Object.FindObjectsByType<EnemyBrain>(FindObjectsSortMode.None)) e.gameObject.SetActive(false);   // only the picture: no shooting in this shot
            yield return Wait(1f);
            var barrels = Object.FindObjectsByType<ExplosiveBarrel>(FindObjectsSortMode.None);
            var first = barrels.OrderByDescending(b => barrels.Count(o => Vector3.Distance(o.transform.position, b.transform.position) < 9f)).ThenBy(b => Vector3.Distance(b.transform.position, V(-26f, 0f, 32f))).First();
            var group = barrels.Where(b => Vector3.Distance(b.transform.position, first.transform.position) < 9f).ToArray();
            Vector3 fire = group.Aggregate(Vector3.zero, (v, b) => v + b.transform.position) / group.Length;
            // the longest free line away from the barrels
            Vector3 best = Vector3.forward;
            float room = 0f;
            for (int i = 0; i < 24; i++)
            {
                Vector3 way = Quaternion.Euler(0f, i * 15f, 0f) * Vector3.forward;
                float free = Physics.SphereCast(fire + V(0f, 1.3f, 0f) + way * 2.5f, 0.6f, way, out var hit, 24f, ~0, QueryTriggerInteraction.Ignore) ? hit.distance : 24f;
                if (free > room) { room = free; best = way; }
            }
            Vector3 cross = Vector3.Cross(Vector3.up, best);
            Debug.Log($"[BTC Film] {group.Length} barrels at {fire}, room {room:0}");
            Put(fire + best * 6.5f, fire + best * 20f);
            Clean(true);
            cine = () => new Pose(At + best * 5f + V(0f, 0.9f, 0f) + cross * 0.8f, At + V(0f, 1.25f, 0f), 46f);
            yield return Wait(0.6f);
            Roll("21_blast");
            held.Add(Key.W);   // the camera is in front of him
            Host.StartCoroutine(After(1.1f, () => SlowMotion.Hold(0.35f)));
            Host.StartCoroutine(After(1.2f, () => { foreach (var b in group) b.GetComponent<IDamageable>().TakeDamage(500f, b.transform.position, null); }));
            yield return Shot("walk", 6f, t => new Pose(At + best * 5f + V(0f, 0.9f, 0f) + cross * Mathf.Lerp(0.9f, 0.2f, t), At + V(0f, 1.25f, 0f), 46f));
            SlowMotion.Release();
            held.Clear();
        }

        private static IEnumerator Take22Roof()
        {
            yield return Load(0, 5f);
            Player.GetComponent<PlayerHealth>().Invulnerable = true;
            if (!Shops(-42f, out var wall, out float roof)) yield break;
            Put(V(-44f, roof + 0.2f, wall.z - 3f), V(20f, roof, wall.z - 3f));
            Clean(true);
            cine = () => new Pose(At + V(2.5f, 1.2f, 9.5f), At + V(1.2f, 1.1f, 0f), 50f);
            yield return Wait(0.6f);
            Roll("22_roof");
            held.Add(Key.W); held.Add(Key.LeftShift);
            var jumps = Host.StartCoroutine(RoofJumps(roof));
            yield return Shot("run", 5.5f, t => new Pose(At + V(Mathf.Lerp(3f, 1f, t), 1.2f, 9.5f), At + V(1.2f, 1.1f, 0f), 50f));
            Host.StopCoroutine(jumps);
            held.Clear();
            // glide towards the sea, camera in front
            if (Shops(-14f, out wall, out roof))
            {
                Put(V(-14f, roof + 0.1f, wall.z - 4f), V(-14f, roof, 60f));
                cine = () => new Pose(At + V(2f, -0.6f, 7f), At + V(0f, 1.2f, 0f), 52f);
                yield return Wait(0.3f);
                held.Add(Key.W); held.Add(Key.LeftShift);
                float edge = wall.z - 1f;
                Host.StartCoroutine(After(0.1f, null, edge));
                yield return Shot("glide", 6f, t => new Pose(At + V(Mathf.Lerp(3f, -1f, t), -0.8f, 7f), At + V(0f, 1.3f, 0f), 52f));
                held.Clear();
            }
            // the hook, seen from the side
            Clean(true);
            Put(V(-26f, 0.2f, wall.z + 12f), V(-26f, 0f, wall.z));
            cine = null;
            LookAt(V(-26f, roof - 0.7f, wall.z), 300f);
            yield return Wait(1f);
            Mark("hook");
            yield return Press(Key.Z);
            yield return Wait(2f);
        }

        private static IEnumerator After(float wait, object _, float edge)
        {
            yield return Wait(wait);
            yield return Until(() => At.z > edge, 4f);
            yield return Press(Key.Space);
            yield return Wait(0.2f);
            yield return Press(Key.Space);
            yield return Wait(0.35f);
            held.Add(Key.Space);
        }

        private static IEnumerator RoofJumps(float roof)
        {
            while (true)
            {
                Vector3 ahead = At + V(1.6f, 1f, 0f);
                bool gap = !Physics.Raycast(ahead, Vector3.down, out var h, 30f, ~0, QueryTriggerInteraction.Ignore) || h.point.y < At.y - 1f || Physics.Raycast(At + V(0f, 0.6f, 0f), Vector3.right, 1.7f, ~0, QueryTriggerInteraction.Ignore);
                if (gap)
                {
                    yield return Press(Key.Space);
                    yield return Wait(0.22f);
                    yield return Press(Key.Space);
                    yield return Wait(0.5f);
                }
                yield return null;
            }
        }

        private static IEnumerator Take23Beast()
        {
            yield return Load(0, 1f);
            var w = WorldStateManager.Instance;
            w.SetFlag(WorldFlags.PackageDelivered);
            var dragon = Find<DragonMount>();
            var d = dragon.transform;
            Put(d.position + d.right * 6.5f + d.forward * 5.5f, d.position);
            LookAt(d, 2.2f, 200f);
            yield return Wait(6f);
            Clean(true);
            Func<Vector3, Vector3> on = v => d.position + Quaternion.Euler(0f, d.eulerAngles.y, 0f) * v;
            Roll("23_beast");
            Host.StartCoroutine(After(1.5f, () => { for (int i = 0; i < CityDistricts.Count; i++) w.SetFlag(CityDistricts.FlagOf((CityDistrict)i)); }));
            yield return Shot("wake", 5f, t => new Pose(on(Mix(V(2.6f, 1.6f, 8.6f), V(2f, 1.9f, 7.4f), t)), on(V(0f, 3.1f, 2.6f)), 48f));
            recorder.Stop();
            Clean(false);
            LookAt(d, 2f, 300f);
            yield return Walk(d.position, 3.6f, false, 4f);
            yield return Press(Key.F);
            lookAt = null;
            yield return Wait(0.6f);
            Clean(true);
            Roll("23_flight");
            held.Add(Key.Space);
            var flying = Host.StartCoroutine(Guard(FlyRings(dragon, 1, 10)));
            yield return Shot("takeoff", 3.5f, t => new Pose(on(Mix(V(5.5f, 1.2f, 7.5f), V(6f, 0.6f, 9f), t)), on(V(0f, 2.6f, 0.5f)), 54f));
            for (int n = 0; n < w.EnergyNodesRequired; n++) w.RepairEnergyNode("node_" + (char)('A' + n));   // the power comes back while he flies
            yield return Shot("front", 5f, t => new Pose(on(Mix(V(4.4f, 4.2f, 6.4f), V(2.8f, 4f, 5.6f), t)), on(V(0f, 3f, 0.3f)), 50f));
            yield return Shot("side", 5f, t => new Pose(on(Mix(V(7.4f, 4.6f, 2.5f), V(7f, 4.2f, -1.5f), t)), on(V(0f, 2.9f, 0.4f)), 50f));
            yield return Shot("rider", 4f, t => new Pose(on(Mix(V(2.3f, 4.6f, 2.9f), V(1.9f, 4.4f, 2.6f), t)), on(V(0f, 3.5f, 0f)), 46f));
            yield return Shot("behind", 5f, t => new Pose(on(Mix(V(1.4f, 5f, -6.4f), V(-1f, 4.6f, -5.6f), t)), on(V(0f, 3.2f, 3f)), 58f));
            Vector3 stand = d.position + Quaternion.Euler(0f, d.eulerAngles.y, 0f) * V(7f, 1f, 42f);
            yield return Shot("pass", 4f, t => new Pose(stand, d.position + V(0f, 2.6f, 0f), 46f));
            Host.StartCoroutine(Press(Key.E));
            yield return Shot("breath", 4f, t => new Pose(on(Mix(V(6.4f, 3.6f, 8.6f), V(5.4f, 3.4f, 7.6f), t)), on(V(0f, 3f, 3.2f)), 56f));
            yield return Shot("wide", 6f, t => new Pose(on(Mix(V(-15f, 8f, -9f), V(-12f, 7f, 6f), t)), on(V(0f, 2.4f, 0f)), 50f));
            if (flying != null) Host.StopCoroutine(flying);
        }

        private static IEnumerator Take24Robot()
        {
            yield return LoadMetro();
            var robot = Object.FindObjectsByType<SentinelBrain>(FindObjectsSortMode.None).OrderBy(s => Vector3.Distance(s.transform.position, At)).First().transform;
            Clean(true);
            Func<Vector3, Vector3> on = v => robot.position + Quaternion.Euler(0f, robot.eulerAngles.y, 0f) * v;
            Roll("24_robot");
            yield return Shot("patrol", 5f, t => new Pose(on(Mix(V(1.4f, 0.8f, 5.4f), V(0.5f, 1f, 3f), t)), on(V(0f, 1.25f, 0f)), 44f));
            recorder.Stop();
            Vector3 f = Flat(robot.forward).normalized;
            Player.GetComponent<PlayerHealth>().Invulnerable = true;
            Put(robot.position + f * 12f, robot.position + f * 30f);
            cine = () => new Pose(At + f * 4.6f + V(0f, 1f, 0f), At + V(0f, 1.2f, 0f), 50f);
            yield return Until(() => robot.GetComponent<SentinelBrain>().IsHostile, 10f);
            Roll("24_chase");
            held.Add(Key.W); held.Add(Key.LeftShift);
            Vector3 s = Vector3.Cross(Vector3.up, f);
            yield return Shot("run", 4.5f, t => new Pose(At + f * 4.6f + V(0f, 0.9f, 0f) + s * Mathf.Lerp(1.2f, 0.6f, t), At + V(0f, 1.2f, 0f), 50f));
            held.Clear();
            yield return Shot("red", 3f, t => new Pose(on(Mix(V(-0.9f, 0.7f, 4f), V(-0.3f, 0.9f, 2.6f), t)), on(V(0f, 1.3f, 0f)), 46f));
        }

        private static IEnumerator Take25Deep()
        {
            yield return Load(3, 5f);
            Player.GetComponent<PlayerHealth>().Invulnerable = true;
            var mender = Find<MenderBrain>().transform;
            Clean(true);
            Roll("25_deep");
            yield return Shot("world", 6f, t => new Pose(Mix(V(-8f, 34f, -34f), V(4f, 17f, 4f), t), V(0f, 5f, 60f), 58f));
            yield return Shot("low", 4f, t => new Pose(Mix(V(-14f, 1.2f, 10f), V(-6f, 1.4f, 16f), t), V(0f, 8f, 50f), 58f));
            Put(V(0f, 0.1f, 2f), V(0f, 0f, 60f));
            cine = () => new Pose(At + V(0.9f, 0.8f, -3.4f), At + V(0f, 2.2f, 8f), 60f);
            yield return Wait(0.2f);
            held.Add(Key.W); held.Add(Key.LeftShift);
            yield return Shot("runner", 3f, t => new Pose(At + V(0.9f, 0.8f, -3.4f), At + V(0f, 2.2f, 8f), 60f));
            held.Clear();
            yield return Shot("mender", 3.5f, t => new Pose(mender.position + mender.rotation * Mix(V(1.5f, 0.9f, 3f), V(1f, 1f, 2.2f), t), mender.position + V(0f, 0.8f, 0f), 46f));
        }

        private static IEnumerator Take26Core()
        {
            yield return Load(4, 5f);
            Player.GetComponent<PlayerHealth>().Invulnerable = true;
            Put(V(0f, 0.1f, 39.8f), V(0f, 0f, 48f));
            LookAt(V(0f, 1.3f, 41.6f), 300f);
            yield return Wait(1.2f);
            Clean(true);
            cine = null;
            Roll("26_core");
            yield return Press(Key.E);
            yield return Shot("core", 6f, t => new Pose(Mix(V(5f, 1.6f, 27f), V(3f, 3f, 31f), t), V(0f, 8f, 48f), 60f));
            recorder.Stop();
            Clean(false);
            Rest();
            yield return Walk(new Vector3(14f, 0f, 26f), 0.4f, true, 14f);
            yield return Until(() => SceneManager.GetActiveScene().name == SceneIds.Istanbul && GameManager.Instance.State == GameState.Playing && Player != null, 40f);
            yield return Wait(0.8f);
            Clean(true);
            Roll("26_finale");
            yield return Shot("tower", 6f, t => new Pose(Tower + Quaternion.Euler(0f, 20f + t * 30f, 0f) * V(0f, 2f, 40f), Tower + V(0f, 1f, 0f), 54f));
            yield return Shot("sea", 5f, t => new Pose(Mix(V(14f, 30f, -52f), V(6f, 34f, -46f), t), V(-12f, 24f, 60f), 60f));
        }

        /// <summary>Development build: eight seconds of normal play in three worlds as Unity Profiler recordings (.raw).</summary>
        private static IEnumerator Take27Profile()
        {
            foreach (int chapter in new[] { 0, 2, 3 })
            {
                yield return Load(chapter, 0f);
                yield return new WaitForSecondsRealtime(8f);
                Player.GetComponent<PlayerHealth>().Invulnerable = true;
                UnityEngine.Profiling.Profiler.logFile = Path.Combine(folder, "profile_chapter" + (chapter + 1));
                UnityEngine.Profiling.Profiler.enableBinaryLog = true;
                UnityEngine.Profiling.Profiler.enabled = true;
                float end = Time.realtimeSinceStartup + 6f;
                while (Time.realtimeSinceStartup < end)
                {
                    float a = Time.realtimeSinceStartup * 0.5f;
                    LookAt(At + new Vector3(Mathf.Sin(a), 0.1f, Mathf.Cos(a)) * 12f, 90f);
                    Set(Key.W, true);
                    yield return null;
                }
                UnityEngine.Profiling.Profiler.enabled = false;
                UnityEngine.Profiling.Profiler.logFile = "";
                held.Clear();
            }
        }
    }
}
#endif
