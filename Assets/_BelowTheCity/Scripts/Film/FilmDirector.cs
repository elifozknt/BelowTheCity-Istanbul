#if UNITY_EDITOR || BTC_FILM
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using BelowTheCity.AI;
using BelowTheCity.CameraSystem;
using BelowTheCity.Combat;
using BelowTheCity.Core;
using BelowTheCity.DevTools;
using BelowTheCity.Interaction;
using BelowTheCity.Missions;
using BelowTheCity.Player;
using BelowTheCity.Story;
using BelowTheCity.UI;
using BelowTheCity.World;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using Object = UnityEngine.Object;

namespace BelowTheCity.Film
{
    /// <summary>
    /// Plays short takes for the demo video by pressing the REAL keys on a virtual keyboard and mouse, and records them.
    /// Every system in the picture (AI, physics, missions, HUD) runs as in the game; between takes the player is only moved to the next place.
    /// Only in the special film build (Below The City > Film), which is the same game plus this tool.
    /// </summary>
    internal static partial class FilmDirector
    {
        private static readonly (string name, Func<IEnumerator> play)[] Takes =
        {
            ("01_menu", Take01Menu), ("02_garage", Take02Garage), ("03_drive", Take03Drive), ("04_fight", Take04Fight), ("05_people", Take05People),
            ("06_blackout", Take06Blackout), ("07_dragon", Take07Dragon), ("08_metro", Take08Metro), ("09_district", Take09District), ("10_finale", Take10Finale),
            ("11_measure", Take11Measure), ("12_caught", Take12Caught),
            // FilmFeatures.cs
            ("13_moves", Take13Moves), ("14_chase", Take14Chase), ("15_drone", Take15Drone), ("16_extras", Take16Extras), ("17_puzzle", Take17Puzzle),
            // FilmTrailer.cs
            ("18_city", Take18City), ("19_power", Take19Power), ("20_car", Take20Car), ("21_blast", Take21Blast), ("22_roof", Take22Roof),
            ("23_beast", Take23Beast), ("24_robot", Take24Robot), ("25_deep", Take25Deep), ("26_core", Take26Core),
            ("27_profile", Take27Profile),
            ("28_mission", Take28Mission)
        };

        private static string folder;

#if BTC_FILM && !UNITY_EDITOR
        /// <summary>BelowTheCity.exe -film 1,2,3 -filmdir folder</summary>
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void Hook()
        {
            var args = Environment.GetCommandLineArgs();
            int i = Array.IndexOf(args, "-film"), d = Array.IndexOf(args, "-filmdir");
            if (i < 0 || d < 0 || i + 1 >= args.Length || d + 1 >= args.Length) return;
            folder = args[d + 1];
            Application.runInBackground = true;
            BackUp();
            if (Array.IndexOf(args, "-trace") >= 0) StartTrace();   // development build only
            Application.quitting += () => { recorder.Stop(); Restore(); };
            Host.StartCoroutine(Shoot(args[i + 1].Split(',').Select(n => int.Parse(n) - 1).ToArray()));
        }
#endif

        // ---------------------------------------------------------------- the player's own save stays as it was

        private static bool oldFps;
        private static int oldLook;

        private static void BackUp()
        {
            oldFps = GameSettings.ShowFps;
            oldLook = PlayerPrefs.GetInt(WorldLook.PrefKey, 0);
            GameSettings.ShowFps = false;
            PlayerPrefs.SetInt(WorldLook.PrefKey, 0);
            foreach (var f in Directory.GetFiles(Application.persistentDataPath, "*.json"))
                if (!File.Exists(f + ".film")) File.Copy(f, f + ".film");
        }

        private static void Restore()
        {
            GameSettings.ShowFps = oldFps;
            PlayerPrefs.SetInt(WorldLook.PrefKey, oldLook);
            PlayerPrefs.Save();
            foreach (var f in Directory.GetFiles(Application.persistentDataPath, "*.film"))
            {
                File.Copy(f, f.Substring(0, f.Length - 5), true);
                File.Delete(f);
            }
        }

        // ---------------------------------------------------------------- virtual keyboard + mouse

        private static readonly FilmRecorder recorder = new FilmRecorder();
        private static readonly HashSet<Key> held = new HashSet<Key>();
        private static Keyboard keys;
        private static Mouse mouse;
        private static bool left, right;
        private static Func<Vector3> lookAt;
        private static float lookSpeed = 140f;
        private static float aimError = 180f;
        private static MonoBehaviour Host => GameManager.Instance;

        private static void TakeInput()
        {
            foreach (var d in InputSystem.devices.ToArray())
                if (d is Keyboard || d is Mouse || d is Pointer || d is Gamepad) InputSystem.DisableDevice(d);
            keys = InputSystem.AddDevice<Keyboard>("FilmKeyboard");
            mouse = InputSystem.AddDevice<Mouse>("FilmMouse");
            InputSystem.settings.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus;
        }

        /// <summary>Every frame: send what is held, and turn the mouse towards what the shot looks at.</summary>
        private static IEnumerator Hands()
        {
            while (true)
            {
                Vector2 delta = Vector2.zero;
                var cam = Camera.main;
                PlaceCamera(cam);
                if (cine == null && lookAt != null && cam != null && Time.deltaTime > 0f)
                {
                    Vector3 e = cam.transform.eulerAngles, to = Quaternion.LookRotation(lookAt() - cam.transform.position).eulerAngles;
                    float yaw = Mathf.DeltaAngle(e.y, to.y), pitch = Mathf.DeltaAngle(e.x, to.x), most = lookSpeed * Time.deltaTime;
                    aimError = Mathf.Max(Mathf.Abs(yaw), Mathf.Abs(pitch));
                    float k = 0.12f * GameSettings.MouseSensitivity, ease = Mathf.Min(1f, 7f * Time.deltaTime);
                    delta = new Vector2(Mathf.Clamp(yaw * ease, -most, most), -Mathf.Clamp(pitch * ease, -most, most)) / k;
                }
                var m = new MouseState { delta = delta, position = new Vector2(Screen.width * 0.5f, Screen.height * 0.5f) };
                m = m.WithButton(MouseButton.Left, left).WithButton(MouseButton.Right, right);
                InputSystem.QueueStateEvent(mouse, m);
                InputSystem.QueueStateEvent(keys, new KeyboardState(held.ToArray()));
                yield return null;
            }
        }

        private static float Step => recorder.Running ? 1f / FilmRecorder.Fps : Mathf.Min(0.1f, Time.unscaledDeltaTime);

        private static IEnumerator Press(Key k, float seconds = 0.12f)
        {
            held.Add(k);
            yield return Wait(seconds);
            held.Remove(k);
            yield return Wait(0.07f);
        }

        private static IEnumerator Click(float seconds = 0.08f) { left = true; yield return Wait(seconds); left = false; yield return Wait(0.06f); }

        /// <summary>Game may be paused: counts frames of the film, not game time.</summary>
        private static IEnumerator Wait(float seconds)
        {
            if (!recorder.Running) { yield return new WaitForSecondsRealtime(seconds); yield break; }
            int frames = Mathf.Max(1, Mathf.RoundToInt(seconds * FilmRecorder.Fps));
            for (int i = 0; i < frames; i++) yield return null;
        }

        private static IEnumerator Until(Func<bool> done, float most)
        {
            float end = Time.realtimeSinceStartup + most;
            for (int i = 0; (recorder.Running ? i < most * FilmRecorder.Fps : Time.realtimeSinceStartup < end) && !done(); i++) yield return null;
        }

        private static void LookAt(Vector3 p, float speed = 140f) { lookAt = () => p; lookSpeed = speed; }
        private static void LookAt(Transform t, float height, float speed = 140f) { lookAt = () => t != null ? t.position + Vector3.up * height : Vector3.zero; lookSpeed = speed; }
        private static void Rest() { held.Clear(); left = right = false; lookAt = null; }

        // ---------------------------------------------------------------- player helpers

        private static PlayerController Player => PlayerLocator.Player != null ? PlayerLocator.Player.GetComponentInParent<PlayerController>() : null;
        private static Vector3 At => PlayerLocator.Position;
        private static T Find<T>() where T : Object => Object.FindFirstObjectByType<T>(FindObjectsInactive.Exclude);

        private static void Put(Vector3 p, Vector3 look)
        {
            if (NavMesh.SamplePosition(p, out var hit, 1.2f, NavMesh.AllAreas)) p = hit.position;
            Vector3 d = look - p;
            d.y = 0f;
            Player.Teleport(p + Vector3.up * 0.05f, Quaternion.LookRotation(d));
        }

        /// <summary>Walks with W along the NavMesh path, turning with the mouse.</summary>
        private static IEnumerator Walk(Vector3 target, float stop = 1f, bool run = false, float most = 12f)
        {
            var path = new NavMeshPath();
            int corner = 1;
            float again = 0f;
            for (float t = 0f; t < most && GameManager.Instance.State == GameState.Playing; t += Step)
            {
                Vector3 flat = target - At;
                flat.y = 0f;
                if (flat.magnitude < stop) break;
                again -= Time.deltaTime;
                if (again <= 0f)
                {
                    again = 0.6f;
                    corner = 1;
                    Vector3 from = NavMesh.SamplePosition(At, out var a, 2f, NavMesh.AllAreas) ? a.position : At, to = NavMesh.SamplePosition(target, out var b, 3f, NavMesh.AllAreas) ? b.position : target;
                    NavMesh.CalculatePath(from, to, NavMesh.AllAreas, path);
                }
                Vector3 next = path.corners.Length > 1 ? path.corners[Mathf.Min(corner, path.corners.Length - 1)] : target;
                Vector3 step = next - At;
                step.y = 0f;
                if (step.magnitude < 0.8f && corner < path.corners.Length - 1) { corner++; continue; }
                Vector3 far = At + step.normalized * 12f + Vector3.up * 1.3f;
                LookAt(far, 170f);
                float off = Mathf.Abs(Mathf.DeltaAngle(Camera.main.transform.eulerAngles.y, Quaternion.LookRotation(step).eulerAngles.y));
                if (off < 40f) held.Add(Key.W); else held.Remove(Key.W);
                if (run && off < 25f) held.Add(Key.LeftShift); else held.Remove(Key.LeftShift);
                yield return null;
            }
            held.Remove(Key.W);
            held.Remove(Key.LeftShift);
        }

        /// <summary>Aims with the right button and shoots at the nearest armed enemy; strafes a little and reloads.</summary>
        private static IEnumerator Fight(float seconds, float range = 45f)
        {
            var gun = Player.GetComponent<PlayerWeapon>();
            var health = Player.GetComponent<PlayerHealth>();
            float turn = 0f, shot = 0f;
            for (float t = 0f; t < seconds && GameManager.Instance.State == GameState.Playing; t += Step)
            {
                var foe = Object.FindObjectsByType<EnemyBrain>(FindObjectsSortMode.None).Where(e => e.IsAlive).Select(e => e.transform)
                    .Concat(Object.FindObjectsByType<SentinelBrain>(FindObjectsSortMode.None).Where(s => s.IsPowered && !s.IsStunned).Select(s => s.transform))
                    .Where(f => Vector3.Distance(f.position, At) < range && Sees(f.position + Vector3.up * 1.3f)).OrderBy(f => Vector3.Distance(f.position, At)).FirstOrDefault();
                if (health.Current < 60f) health.Heal(40f);
                if (foe == null) { right = left = false; yield return null; continue; }
                LookAt(foe, 1.3f, 220f);
                right = true;
                turn -= Time.deltaTime;
                if (turn <= 0f) { turn = 1.3f; bool a = held.Remove(Key.A); held.Remove(Key.D); held.Add(a ? Key.D : Key.A); }
                shot -= Time.deltaTime;
                left = aimError < Mathf.Max(2.2f, 22f / Vector3.Distance(foe.position, At)) && shot < 0f && shot > -0.1f;
                if (shot < -0.1f) shot = 0.16f;
                if (gun.Magazine == 0 && !gun.IsReloading) { left = false; yield return Press(Key.R); }
                yield return null;
            }
            Rest();
        }

        private static bool Sees(Vector3 p)
        {
            var cam = Camera.main.transform.position;
            return !Physics.Linecast(At + Vector3.up * 1.5f, p, out var hit, ~0, QueryTriggerInteraction.Ignore) || hit.collider.GetComponentInParent<EnemyBrain>() != null || hit.collider.GetComponentInParent<SentinelBrain>() != null || Vector3.Distance(hit.point, p) < 0.8f || cam == p;
        }

        /// <summary>Looks at it, waits until the game offers it (the "E" prompt), presses E.</summary>
        private static IEnumerator Use(Transform what, float height, float most = 3f)
        {
            LookAt(what, height, 200f);
            var hands = Player.GetComponent<PlayerInteractor>();
            bool Ready() => hands.Focused is Component c && (c.transform == what || c.transform.IsChildOf(what) || what.IsChildOf(c.transform));
            yield return Until(Ready, most);
            if (!Ready()) Debug.LogWarning("[BTC Film] not in reach: " + what.name);
            yield return Wait(0.35f);
            yield return Press(Key.E);
        }

        // ---------------------------------------------------------------- menu helpers (keyboard only)

        private static Selectable Item(string name) => Object.FindObjectsByType<Selectable>(FindObjectsInactive.Exclude, FindObjectsSortMode.InstanceID).FirstOrDefault(b => b.name == name && b.IsInteractable());

        private static IEnumerator Choose(string name, float before = 0.6f, float after = 0.6f)
        {
            var b = Item(name);
            if (b == null) { Debug.LogWarning("[BTC Film] no button " + name); yield break; }
            EventSystem.current.SetSelectedGameObject(b.gameObject);
            yield return Wait(before);
            yield return Press(Key.Enter);
            yield return Wait(after);
        }

        private static IEnumerator Load(int chapter, float settle = 1.2f)
        {
            GameManager.Instance.StartChapter(chapter);
            yield return Wait(0.5f);
            yield return Until(() => GameManager.Instance.State == GameState.Playing && Player != null, 40f);
            yield return Wait(settle);
        }

        private static void Skip(string untilTarget)
        {
            for (int i = 0; i < 12; i++)
            {
                var o = MissionManager.Instance.CurrentObjective;
                if (o == null || o.targetId == untilTarget) return;
                MissionEvents.Report(o.type, o.targetId, true);
            }
        }

        private static void Roll(string name) { if (trace == null) recorder.Start(Host, Path.Combine(folder, name)); }

        // ---------------------------------------------------------------- pipeline list for ShaderWarmup

        private static UnityEngine.Experimental.Rendering.GraphicsStateCollection trace;

        private static void StartTrace()
        {
            trace = new UnityEngine.Experimental.Rendering.GraphicsStateCollection();
            Debug.Log("[BTC Film] tracing pipelines: " + trace.BeginTrace());
        }

        private static void SaveTrace()
        {
            if (trace == null) return;
            trace.EndTrace();
            bool ok = trace.SaveToFile(Path.Combine(folder, "BTC_Pipelines.graphicsstate"));
            Debug.Log($"[BTC Film] pipelines traced: {trace.totalGraphicsStateCount}, saved {ok}");
        }

        // ================================================================ takes

        private static IEnumerator Shoot(int[] list)
        {
            TakeInput();
            var hands = Host.StartCoroutine(Hands());
            yield return Wait(1f);
            foreach (int i in list)
            {
                Rest();
                Clean(false);
                NPCDebugLabel.GlobalVisible = false;
                Debug.Log("[BTC Film] take " + Takes[i].name);
                yield return Guard(Takes[i].play());
                recorder.Stop();
                Rest();
                yield return Wait(0.5f);
            }
            Host.StopCoroutine(hands);
            SaveTrace();
            Debug.Log("[BTC Film] ALL DONE");
            Application.Quit();
        }

        /// <summary>One broken take must not stop the others.</summary>
        private static IEnumerator Guard(IEnumerator take)
        {
            var stack = new Stack<IEnumerator>();
            stack.Push(take);
            while (stack.Count > 0)
            {
                object now;
                try
                {
                    if (!stack.Peek().MoveNext()) { stack.Pop(); continue; }
                    now = stack.Peek().Current;
                }
                catch (Exception e) { Debug.LogException(e); yield break; }
                if (now is IEnumerator inner) stack.Push(inner); else yield return now;
            }
        }

        private static IEnumerator Take01Menu()
        {
            Roll("01_menu");
            yield return Wait(2f);
            yield return Choose("Settings", 0.5f, 0.6f);
            var slider = Object.FindObjectsByType<Slider>(FindObjectsInactive.Exclude, FindObjectsSortMode.InstanceID).OrderByDescending(s => s.transform.position.y).ThenBy(s => s.transform.position.x).First();
            EventSystem.current.SetSelectedGameObject(slider.gameObject);
            for (int i = 0; i < 4; i++) yield return Press(Key.LeftArrow, 0.1f);
            for (int i = 0; i < 4; i++) yield return Press(Key.RightArrow, 0.1f);
            yield return Wait(0.4f);
            yield return Choose("Back", 0.3f, 0.4f);
            yield return Choose("Look3", 0.4f, 1.4f);
            yield return Choose("Look0", 0.3f, 0.5f);
            yield return Choose("NewGame", 0.6f, 0.8f);
        }

        private static IEnumerator Take02Garage()
        {
            yield return Load(0, 0.1f);
            Roll("02_garage");
            yield return Wait(3.2f);
            yield return Walk(new Vector3(-88.5f, 0.2f, -70f), 1.2f);
            yield return Walk(new Vector3(-92f, 0.2f, -92f), 1.5f, true);
            held.Add(Key.W); held.Add(Key.LeftShift);
            LookAt(new Vector3(-78f, 1.5f, -84f), 260f);
            yield return Wait(0.7f);
            yield return Press(Key.Space);
            yield return Wait(0.25f);
            yield return Press(Key.Space);
            yield return Wait(0.9f);
            yield return Press(Key.C);
            yield return Wait(0.6f);
            held.Clear();
            yield return Press(Key.X);
            held.Add(Key.W);
            yield return Wait(1.2f);
            held.Clear();
            yield return Press(Key.X);
            // back against a shop front: the camera must not go through it
            Vector3 street = new Vector3(-26f, 1.6f, 20f);
            if (Physics.Raycast(street, Vector3.back, out var wall, 40f, ~0, QueryTriggerInteraction.Ignore))
            {
                Vector3 n = Flat(wall.normal).normalized, along = Vector3.Cross(Vector3.up, n), foot = wall.point - Vector3.up * 1.5f + n * 0.7f;
                Put(foot, foot + along * 5f);
                LookAt(foot + along * 20f + n * 4f + Vector3.up * 1.5f, 200f);
                yield return Wait(1.2f);
                LookAt(foot + n * 20f + Vector3.up * 1.5f, 70f);
                yield return Wait(2.4f);
                LookAt(foot - along * 20f + n * 4f + Vector3.up * 1.5f, 70f);
                yield return Wait(2f);
            }
            // up the ramp to the Galata square
            var path = new NavMeshPath();
            if (NavMesh.SamplePosition(new Vector3(-34f, 2.5f, -5f), out var top, 4f, NavMesh.AllAreas) && NavMesh.SamplePosition(new Vector3(-26f, 0.2f, 20f), out var low, 4f, NavMesh.AllAreas)
                && NavMesh.CalculatePath(low.position, top.position, NavMesh.AllAreas, path))
            {
                var c = path.corners;
                for (int i = 0; i + 1 < c.Length; i++)
                {
                    if (c[i + 1].y - c[i].y < 0.8f) continue;
                    Vector3 d = Flat(c[i + 1] - c[i]).normalized;
                    Put(c[i] - d * 2f, c[i + 1]);
                    LookAt(c[i + 1] + d * 10f + Vector3.up * 1.3f, 300f);
                    yield return Wait(1f);
                    yield return Walk(c[i + 1] + d * 2f, 0.8f, false, 5f);
                    yield return Wait(0.5f);
                    break;
                }
            }
        }

        private static IEnumerator Take03Drive()
        {
            yield return Load(0, 4.5f);
            Skip("delivery_van");
            var car = GameObject.Find("Vehicle_DeliveryVan").transform;
            Put(car.position + new Vector3(-3.4f, 0f, 2.2f), car.position);
            LookAt(car, 0.7f);
            yield return Wait(1f);
            Roll("03_drive");
            yield return Wait(1.2f);
            yield return Press(Key.F);
            yield return Wait(0.8f);
            lookAt = null;
            yield return Drive(car, 32f);
        }

        /// <summary>Follows the GPS line with W A S D, brakes and steers around whatever is in the way.</summary>
        private static IEnumerator Drive(Transform car, float seconds, bool horn = true)
        {
            var body = car.GetComponent<Rigidbody>();
            float still = 0f, back = 0f;
            for (float t = 0f; t < seconds; t += Step)
            {
                var gps = GPSRoute.Active;
                Vector3 aim = car.position + car.forward * 10f;
                if (gps != null && gps.HasPath)
                    foreach (var c in gps.Corners)
                        if (Vector3.Distance(Flat(c), Flat(car.position)) > 9f && Vector3.Dot(c - car.position, car.forward) > -12f) { aim = c; break; }
                float kmh = body.linearVelocity.magnitude * 3.6f;
                Vector3 way = Flat(aim - car.position).normalized;
                float ahead = 8f + kmh * 0.22f;
                bool close = Blocked(car, Flat(car.forward).normalized, ahead);
                if (close || Blocked(car, way, Mathf.Min(ahead, Vector3.Distance(aim, car.position))))
                    foreach (float turn in new[] { 14f, -14f, 26f, -26f, 40f, -40f })
                        if (!Blocked(car, Quaternion.Euler(0f, turn, 0f) * way, ahead)) { way = Quaternion.Euler(0f, turn, 0f) * way; break; }
                float angle = Vector3.SignedAngle(Flat(car.forward), way, Vector3.up);
                still = kmh < 4f && t > 2f ? still + Step : 0f;
                if (still > 0.9f) { back = 1.7f; still = 0f; }
                back -= Step;
                bool reverse = back > 0f;
                if (reverse) angle = -angle;
                Set(Key.A, angle < -4f);
                Set(Key.D, angle > 4f);
                float want = Mathf.Abs(angle) > 30f ? 24f : Mathf.Abs(angle) > 12f || close ? 38f : 80f;
                Set(Key.W, !reverse && kmh < want);
                Set(Key.S, reverse || kmh > want + 12f);
                if (horn && t > 9f && t < 9f + Step) Host.StartCoroutine(Press(Key.H, 0.4f));
                yield return null;
            }
        }

        /// <summary>Another car, a person or a wall in the way?</summary>
        private static bool Blocked(Transform car, Vector3 way, float far)
        {
            foreach (var h in Physics.SphereCastAll(car.position + Vector3.up * 1.3f, 1.1f, way, far, ~0, QueryTriggerInteraction.Ignore))
                if (!h.collider.transform.IsChildOf(car) && h.normal.y < 0.6f && h.distance > 0f) return true;
            return false;
        }

        private static Vector3 Flat(Vector3 v) => new Vector3(v.x, 0f, v.z);
        private static void Set(Key k, bool on) { if (on) held.Add(k); else held.Remove(k); }

        private static IEnumerator Take04Fight()
        {
            yield return Load(0, 4.5f);
            Skip("pier_ambush");
            Put(new Vector3(-26f, 0.2f, 29f), new Vector3(-44f, 0f, 22f));
            LookAt(new Vector3(-44f, 1.4f, 22f));
            yield return Wait(1f);
            Roll("04_fight");
            yield return Press(Key.T);
            yield return Wait(0.8f);
            yield return Press(Key.Digit5);
            yield return Wait(0.5f);
            yield return Fight(9f);
            yield return Wait(0.6f);
            Skip("pier_reinforcements");
            yield return Wait(1.5f);
            yield return Press(Key.Digit4);
            yield return Press(Key.V);
            yield return Fight(7f);
            yield return Press(Key.G);
            yield return Fight(6f);
            yield return Press(Key.K);
            yield return Wait(2f);
        }

        private static IEnumerator Take05People()
        {
            yield return Load(0, 1f);
            var folk = Object.FindObjectsByType<CivilianBrain>(FindObjectsSortMode.None);
            // the busiest corner; filmed from the sea side, houses behind
            var mid = folk.OrderByDescending(a => folk.Count(b => Vector3.Distance(a.transform.position, b.transform.position) < 11f)).First();
            var near = folk.Where(f => Vector3.Distance(f.transform.position, mid.transform.position) < 11f).ToArray();
            Vector3 centre = near.Aggregate(Vector3.zero, (v, f) => v + f.transform.position) / near.Length;
            Put(centre + new Vector3(0f, 0f, 5.5f), centre);
            LookAt(centre + Vector3.up * 1.1f);
            yield return Wait(4f);
            CivilianBrain Closest() => folk.OrderBy(f => Vector3.Distance(f.transform.position, At)).First();
            Roll("05_people");
            yield return Wait(0.8f);
            yield return Press(Key.F3);
            var who = Closest();
            LookAt(who.transform, 1.2f, 90f);
            yield return Wait(2.5f);
            for (int i = 0; i < 6 && Vector3.Distance(who.transform.position, At) > 2.2f; i++) yield return Walk(who.transform.position, 1.9f, false, 1f);
            yield return Use(who.transform, 1.3f, 1.5f);
            yield return Wait(2.6f);
            LookAt(At + Vector3.up * 9f + Player.transform.forward * 12f, 120f);
            yield return Wait(0.6f);
            yield return Click();
            yield return Click();
            yield return Click();
            // they run away: follow this one
            yield return Wait(0.5f);
            for (int i = 0; i < 4; i++) yield return Walk(who.transform.position, 3f, true, 1f);
            LookAt(who.transform, 1f, 200f);
            yield return Wait(2f);
            yield return Press(Key.F3);
        }

        private static IEnumerator Take06Blackout()
        {
            yield return Load(0, 1f);
            var w = WorldStateManager.Instance;
            Put(new Vector3(-24f, 0.2f, 31.5f), new Vector3(-26f, 0f, 0f));
            LookAt(new Vector3(-26f, 7f, 0f), 200f);
            yield return Wait(1.5f);
            Roll("06_blackout");
            yield return Wait(1.6f);
            w.SetFlag(WorldFlags.PackageDelivered);
            yield return Wait(6f);
            var phone = GameObject.Find("PhoneBooth_2").transform;
            yield return Walk(phone.position, 1.7f, false, 6f);
            LookAt(phone, 1.3f);
            yield return Wait(0.8f);
            yield return Press(Key.E);
            yield return Wait(6f);
            var writing = Object.FindObjectsByType<HiddenWriting>(FindObjectsSortMode.None).OrderBy(h => Vector3.Distance(h.transform.position, At)).First().transform;
            Vector3 front = writing.position + Vector3.Scale(At - writing.position, new Vector3(1f, 0f, 1f)).normalized * 6f;
            Put(new Vector3(front.x, 0.2f, front.z), writing.position);
            LookAt(writing, 0f);
            yield return Wait(4f);
            var gen = GameObject.Find("Generator_Karakoy").transform;
            w.SetFlag(BackupGenerator.BatteryFlag);
            Put(gen.position + new Vector3(-1f, 0f, 5f), gen.position);
            LookAt(gen, 0.9f);
            yield return Wait(0.6f);
            yield return Walk(gen.position, 2f, false, 4f);
            LookAt(gen, 0.9f);
            yield return Wait(0.3f);
            yield return Press(Key.E);
            LookAt(new Vector3(-30f, 9f, -5f), 60f);
            yield return Wait(5f);
        }

        private static IEnumerator Take07Dragon()
        {
            yield return Load(0, 1f);
            var w = WorldStateManager.Instance;
            w.SetFlag(WorldFlags.PackageDelivered);
            var dragon = Find<DragonMount>();
            var d = dragon.transform;
            Put(d.position + d.right * 6.5f + d.forward * 5.5f, d.position);
            LookAt(d, 2.2f, 200f);
            yield return Wait(6f);
            Roll("07_dragon");
            yield return Wait(1.2f);
            for (int i = 0; i < CityDistricts.Count; i++) w.SetFlag(CityDistricts.FlagOf((CityDistrict)i));
            yield return Wait(4f);
            yield return Walk(d.position, 3.6f, false, 4f);
            yield return Press(Key.F);
            lookAt = null;
            yield return Wait(1f);
            held.Add(Key.Space);
            yield return Wait(1.2f);
            yield return FlyRings(dragon, 1, 5);
            held.Clear();
            yield return Wait(1f);
        }

        /// <summary>Flies the dragon through the rings of light with the keys.</summary>
        private static IEnumerator FlyRings(DragonMount dragon, int first, int last)
        {
            var d = dragon.transform;
            for (int ring = first; ring <= last; ring++)
            {
                var target = GameObject.Find("DragonQuest")?.transform.Find("Ring_" + ring);
                if (target == null) break;
                for (float t = 0f; t < 14f; t += Step)
                {
                    Vector3 to = target.position - (d.position + Vector3.up * 1.6f);
                    if (!target.gameObject.activeSelf || to.magnitude < 6f) break;
                    float angle = Vector3.SignedAngle(Flat(d.forward), Flat(to), Vector3.up);
                    float climb = to.y / Mathf.Max(1f, Flat(to).magnitude / Mathf.Max(8f, dragon.Speed));   // metres a second needed
                    Set(Key.A, angle < -5f);
                    Set(Key.D, angle > 5f);
                    Set(Key.W, Mathf.Abs(angle) < 30f);
                    Set(Key.S, Mathf.Abs(angle) > 75f);
                    Set(Key.Space, climb > 2f);
                    Set(Key.C, climb < -2.5f);
                    yield return null;
                }
                if (ring == 3) Host.StartCoroutine(Press(Key.E));
            }
        }

        private static IEnumerator Take08Metro()
        {
            yield return Load(2, 0.6f);
            SpawnPoint.PendingId = "metro_from_taksim";
            GameManager.Instance.TravelTo(SceneIds.Metro);
            yield return Wait(0.6f);
            yield return Until(() => GameManager.Instance.State == GameState.Playing && SceneManager.GetActiveScene().name == SceneIds.Metro && Player != null, 40f);
            yield return Wait(1.2f);
            Put(new Vector3(0f, 0.1f, 24.6f), new Vector3(0f, 0f, 40f));
            LookAt(new Vector3(0f, 1.4f, 28f));
            yield return Wait(1f);
            Roll("08_metro");
            yield return Walk(new Vector3(0f, 0f, 26.2f), 0.4f, false, 2f);
            yield return Use(GameObject.Find("ServiceDoor").transform, 1.4f);
            yield return Wait(1.6f);
            yield return Press(Key.X);
            yield return Walk(new Vector3(0.6f, 0f, 37f), 1f, false, 9f);
            var can = Object.FindObjectsByType<Throwable>(FindObjectsSortMode.None).OrderBy(c => Vector3.Distance(c.transform.position, At)).First().transform;
            var robot = Object.FindObjectsByType<SentinelBrain>(FindObjectsSortMode.None).OrderBy(s => Vector3.Distance(s.transform.position, At)).First();
            yield return Press(Key.F3);
            yield return Walk(can.position, 1.6f, false, 5f);
            yield return Use(can, 0f);
            // crouched, along the wall, until the robot is close enough to hear the box
            for (float t = 0f; t < 16f && !robot.IsHostile && Vector3.Distance(robot.transform.position, At) > 17f; t += Step)
                yield return Walk(new Vector3(8.2f, 0f, Mathf.Min(robot.transform.position.z - 15f, At.z + 4f)), 0.5f, false, 0.5f);
            LookAt(robot.transform, 1.2f);
            yield return Wait(1f);
            // throw it beside the robot: it walks to the noise
            if (Player.GetComponent<PlayerInteractor>().Held != null)
            {
                LookAt(robot.transform.position + new Vector3(-4f, 2.2f, 0f), 200f);
                yield return Wait(0.5f);
                yield return Click();
            }
            LookAt(robot.transform, 1.2f);
            yield return Until(() => robot.IsAlert, 4f);
            yield return Wait(4f);
            yield return Press(Key.X);
        }

        /// <summary>In front of the robot: seen, chased, caught, Game Over, restart.</summary>
        private static IEnumerator Take12Caught()
        {
            yield return Load(2, 0.6f);
            SpawnPoint.PendingId = "metro_from_taksim";
            GameManager.Instance.TravelTo(SceneIds.Metro);
            yield return Wait(0.6f);
            yield return Until(() => GameManager.Instance.State == GameState.Playing && SceneManager.GetActiveScene().name == SceneIds.Metro && Player != null, 40f);
            yield return Wait(6f);
            var robot = Object.FindObjectsByType<SentinelBrain>(FindObjectsSortMode.None).OrderBy(s => Vector3.Distance(s.transform.position, At)).First();
            Roll("12_caught");
            NPCDebugLabel.GlobalVisible = true;
            Vector3 f = Flat(robot.transform.forward).normalized;
            Put(robot.transform.position + f * 12f, robot.transform.position);
            LookAt(robot.transform, 1.2f, 300f);
            yield return Until(() => robot.IsHostile, 12f);
            // run away, but not fast enough
            for (float t = 0f; t < 25f && GameManager.Instance.State == GameState.Playing; t += Step)
            {
                Set(Key.S, t > 0.6f && t < 2.2f);
                yield return null;
            }
            held.Clear();
            yield return Wait(2f);
            yield return Choose("Restart", 0.8f, 0.5f);
            yield return Until(() => GameManager.Instance.State == GameState.Playing, 25f);
            yield return Wait(2f);
        }

        private static IEnumerator Take09District()
        {
            yield return Load(3, 1.2f);
            var mender = Find<MenderBrain>();
            Put(new Vector3(2.5f, 0f, -1f), mender.transform.position);
            LookAt(mender.transform, 0.8f);
            yield return Wait(0.8f);
            Roll("09_district");
            yield return Wait(1f);
            yield return Walk(mender.transform.position, 2f, false, 6f);
            yield return Use(mender.transform, 0.8f);
            yield return Wait(3f);
            yield return Press(Key.F3);
            yield return Walk(new Vector3(0f, 0f, 14f), 1.5f, true, 6f);
            LookAt(mender.transform, 0.8f);
            yield return Wait(2f);
            // lever -> bridge
            var lever = GameObject.Find("BridgeLever").transform;
            Put(new Vector3(-17f, 0f, 39.4f), lever.position);
            LookAt(lever, 1f);
            yield return Wait(0.8f);
            yield return Press(Key.E);
            LookAt(new Vector3(-27f, 0f, 48f), 90f);
            yield return Wait(4f);
            // cell -> socket
            var cell = Find<EnergyCell>().transform;
            Put(cell.position + new Vector3(0f, -1.4f, -2.2f), cell.position);
            LookAt(cell, 0f);
            yield return Wait(0.8f);
            yield return Press(Key.E);
            yield return Wait(0.6f);
            Put(new Vector3(-40f, 0f, 45f), new Vector3(-48f, 0f, 47f));
            yield return Walk(new Vector3(-48f, 0f, 44.6f), 0.9f, false, 6f);
            LookAt(new Vector3(-48f, 1.4f, 46.7f));
            yield return Wait(0.5f);
            yield return Press(Key.E);
            yield return Wait(3.5f);
            // Mender repairs the east line while the guards attack
            var agent = mender.GetComponent<NavMeshAgent>();
            agent.Warp(new Vector3(40f, 0f, 45f));
            Put(new Vector3(43f, 0f, 40.5f), new Vector3(48f, 0f, 48f));
            LookAt(mender.transform, 0.8f);
            yield return Wait(2f);
            yield return Fight(12f, 30f);
            // lift -> north console
            Put(new Vector3(16f, 0f, 72f), new Vector3(0f, 8f, 88f));
            LookAt(new Vector3(0f, 9f, 88f));
            yield return Wait(6.2f);
            yield return Walk(new Vector3(0f, 8f, 85.6f), 1.2f, true, 8f);
            LookAt(new Vector3(0f, 9f, 88f));
            yield return Wait(0.3f);
            yield return Press(Key.E);
            yield return Wait(3f);
        }

        private static IEnumerator Take10Finale()
        {
            yield return Load(4, 1.2f);
            Player.GetComponent<PlayerHealth>().Invulnerable = true;
            LookAt(new Vector3(0f, 7f, 48f), 60f);
            yield return Wait(0.5f);
            Roll("10_finale");
            yield return Wait(1f);
            yield return Walk(new Vector3(0f, 0f, 40f), 0.9f, true, 6f);
            LookAt(new Vector3(0f, 1.3f, 41.6f));
            yield return Wait(0.3f);
            yield return Press(Key.E);
            LookAt(new Vector3(0f, 10f, 48f), 60f);
            yield return Wait(5f);
            yield return Walk(new Vector3(14f, 0f, 26f), 0.4f, true, 12f);
            yield return Until(() => SceneManager.GetActiveScene().name == SceneIds.Istanbul && GameManager.Instance.State == GameState.Playing && Player != null, 30f);
            Rest();
            yield return Wait(1f);
            var kerem = GameObject.Find("Finale/Kerem");
            if (kerem != null)
            {
                yield return Walk(kerem.transform.position, 2.6f, false, 5f);
                LookAt(kerem.transform, 1.4f);
                yield return Wait(2f);
            }
            var dragon = Find<DragonMount>();
            LookAt(dragon.transform, 1f, 90f);
            yield return Until(() => GameManager.Instance.State == GameState.Victory, 20f);
            Rest();
            yield return Wait(5f);
        }

        /// <summary>No film: the game's own F10 measurement (30 s, CSV) in each world, at normal speed.</summary>
        private static IEnumerator Take11Measure()
        {
            foreach (int chapter in new[] { 0, 2, 3, 0 })
            {
                yield return Load(chapter, 0f);
                yield return new WaitForSecondsRealtime(4f);
                Player.GetComponent<PlayerHealth>().Invulnerable = true;
                held.Add(Key.F10);
                yield return new WaitForSecondsRealtime(0.2f);
                held.Clear();
                Vector3 home = At;
                float end = Time.realtimeSinceStartup + 34f;
                while (Time.realtimeSinceStartup < end)
                {
                    float a = Time.realtimeSinceStartup * 0.5f;
                    LookAt(At + new Vector3(Mathf.Sin(a), 0.1f, Mathf.Cos(a)) * 12f, 90f);
                    Set(Key.W, true);
                    int gc = GC.CollectionCount(0);
                    yield return null;
                    if (Time.unscaledDeltaTime > 0.03f)
                        Debug.Log($"[BTC Film] long frame {Time.unscaledDeltaTime * 1000f:0} ms, {34f - (end - Time.realtimeSinceStartup):0.0} s after F10, GC {GC.CollectionCount(0) - gc}");
                }
                held.Clear();
            }
        }
    }
}
#endif
