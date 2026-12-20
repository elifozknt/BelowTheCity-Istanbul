using System;
using System.Collections.Generic;
using BelowTheCity.Combat;
using BelowTheCity.Core;
using UnityEngine;
using UnityEngine.AI;

namespace BelowTheCity.Missions
{
    /// <summary>
    /// PART 9: combat inside the story. Its content (gunmen, pursuit cars, barrels, pickups) exists only while the
    /// story is at one of <see cref="activeDuring"/> objectives of <see cref="missionId"/>; every activation starts
    /// fresh (so a restart from a checkpoint or a load replays the fight). When every gunman listed is down it
    /// reports ObjectiveType.Defeat with <see cref="defeatId"/> and plays a short slow-motion.
    /// </summary>
    public sealed class StoryEncounter : MonoBehaviour
    {
        [SerializeField] private string missionId = "m1_last_delivery";
        [Tooltip("Objective target ids during which the content is live.")]
        [SerializeField] private string[] activeDuring = new string[0];
        [Tooltip("At these objectives the pursuit cars give up and drive away.")]
        [SerializeField] private string[] retreatDuring = new string[0];
        [Tooltip("Reported as ObjectiveType.Defeat when all enemies below are down (empty = no report).")]
        [SerializeField] private string defeatId;
        [SerializeField] private GameObject[] content = new GameObject[0];
        [SerializeField] private string messageSender = "Karaköy Kargo — Şef";
        [TextArea, SerializeField] private string startMessage;
        [SerializeField] private bool slowMotionOnClear = true;

        private readonly List<EnemyBrain> enemies = new List<EnemyBrain>();
        private bool live, cleared, retreated;
        private float nextCheck;

        public bool IsLive => live;
        public int Remaining { get; private set; }
        public static event Action<StoryEncounter> Changed;

        /// <summary>PART 10.4: the encounter the HUD shows "KALAN SİLAHLI: n" for.</summary>
        public static StoryEncounter Current { get; private set; }
        public bool CountsKills => !string.IsNullOrEmpty(defeatId);

        /// <summary>Living gunmen (HUD markers for the last ones).</summary>
        public IReadOnlyList<EnemyBrain> Enemies => enemies;
        private NavMeshPath reachPath;
        private readonly Dictionary<EnemyBrain, float> unreachableSince = new Dictionary<EnemyBrain, float>();

        /// <summary>Can the courier walk to this enemy? (complete NavMesh path, not far above or below). Unit-tested rule.</summary>
        public static bool Reachable(bool pathComplete, float heightDifference) => pathComplete && Mathf.Abs(heightDifference) < 3.5f;
        private float lowSince = -1f;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics() => Changed = null;

        private void Awake()
        {
            foreach (var g in content)
                if (g != null) enemies.AddRange(g.GetComponentsInChildren<EnemyBrain>(true));
            SetContent(false);
        }

        private void OnEnable() => EnemyBrain.Killed += OnKilled;
        private void OnDisable() => EnemyBrain.Killed -= OnKilled;

        /// <summary>Pure rule (EditMode-tested): is the story at one of the listed objectives?</summary>
        public static bool ShouldBeLive(string activeMission, string currentTarget, string wantedMission, IList<string> during)
        {
            if (string.IsNullOrEmpty(activeMission) || activeMission != wantedMission || string.IsNullOrEmpty(currentTarget)) return false;
            foreach (var d in during) if (d == currentTarget) return true;
            return false;
        }

        private void Update()
        {
            if (Time.unscaledTime < nextCheck) return;
            nextCheck = Time.unscaledTime + 0.25f;
            var mm = MissionManager.Instance;
            string mission = mm != null && mm.ActiveMission != null ? mm.ActiveMission.missionId : null;
            string target = mm != null && mm.CurrentObjective != null ? mm.CurrentObjective.targetId : null;
            bool want = ShouldBeLive(mission, target, missionId, activeDuring);
            bool retreat = ShouldBeLive(mission, target, missionId, retreatDuring);
            if (want != live)
            {
                live = want;
                if (live) Begin(announce: !retreat); else { SetContent(false); if (Current == this) Current = null; }
                Changed?.Invoke(this);
            }
            if (live && retreat && !retreated)
            {
                retreated = true;
                foreach (var g in content)
                    if (g != null) foreach (var p in g.GetComponentsInChildren<PursuerCar>()) p.Retreat();
            }
        }

        private void Begin(bool announce)
        {
            cleared = retreated = false;
            liveSince = Time.time;
            lowSince = -1f;
            unreachableSince.Clear();
            if (CountsKills) Current = this;
            foreach (var g in content)
            {
                if (g == null) continue;
                foreach (var e in g.GetComponentsInChildren<EnemyBrain>(true)) Safe(e.ResetEnemy, e);
                foreach (var p in g.GetComponentsInChildren<PursuerCar>(true)) Safe(p.ResetPursuer, p);
                foreach (var b in g.GetComponentsInChildren<ExplosiveBarrel>(true)) Safe(b.ResetBarrel, b);
                foreach (var p in g.GetComponentsInChildren<Pickup>(true)) Safe(p.ResetPickup, p);
                foreach (var d in g.GetComponentsInChildren<SignalDrone>(true)) Safe(d.ResetDrone, d);
            }
            SetContent(true);
            Remaining = CountAlive();
            if (announce && !string.IsNullOrEmpty(startMessage)) GameNotifications.Message(messageSender, startMessage);
            if (Remaining == 0 && !string.IsNullOrEmpty(defeatId)) Clear();   // nothing to fight: never block the story
        }

        private float liveSince;

        /// <summary>One broken object must never stop the story: log it and carry on.</summary>
        private static void Safe(Action reset, UnityEngine.Object who)
        {
            try { reset(); }
            catch (Exception ex) { Debug.LogException(ex, who); }
        }

        private void LateUpdate()
        {
            if (!live || cleared || string.IsNullOrEmpty(defeatId) || Time.unscaledTime < nextSafety) return;
            nextSafety = Time.unscaledTime + 1f;
            Remaining = CountAlive();
            if (Remaining <= 2 && lowSince < 0f) lowSince = Time.time;
            foreach (var e in enemies)
            {
                if (e == null || !e.IsAlive) continue;
                if (e.transform.position.y < -40f) { e.ForceKill(); continue; }      // fell out of the world: counts as down
                if (Remaining <= 2 && Time.time - liveSince > 20f) e.Hunt();         // the last ones come to you
                // PART 10.5: on a roof / behind a wall with no way to him for 8 s -> bring him down near the courier
                if (lowSince > 0f && PlayerLocator.Exists)
                {
                    bool reach = IsReachable(e);
                    if (reach) unreachableSince.Remove(e);
                    else if (!unreachableSince.ContainsKey(e)) unreachableSince[e] = Time.time;
                    bool stuck = !reach && Time.time - unreachableSince[e] > 8f;
                    bool tooLong = Time.time - lowSince > 40f && (e.transform.position - PlayerLocator.Position).sqrMagnitude > 35f * 35f;
                    if (stuck || tooLong)
                    {
                        if (!e.BringTo(PlayerLocator.Position)) e.ForceKill();
                        unreachableSince.Remove(e);
                        lowSince = Time.time;   // give the moved one time to arrive
                    }
                }
            }
        }

        private float nextSafety;

        private bool IsReachable(EnemyBrain e)
        {
            if (reachPath == null) reachPath = new NavMeshPath();
            Vector3 me = PlayerLocator.Position;
            bool complete = NavMesh.SamplePosition(me, out var a, 3f, NavMesh.AllAreas) &&
                            NavMesh.SamplePosition(e.transform.position, out var b, 3f, NavMesh.AllAreas) &&
                            NavMesh.CalculatePath(a.position, b.position, NavMesh.AllAreas, reachPath) &&
                            reachPath.status == NavMeshPathStatus.PathComplete;
            return Reachable(complete, e.transform.position.y - me.y);
        }

        private void SetContent(bool on)
        {
            foreach (var g in content) if (g != null && g.activeSelf != on) g.SetActive(on);
        }

        private int CountAlive()
        {
            int n = 0;
            foreach (var e in enemies) if (e != null && e.IsAlive) n++;
            return n;
        }

        private void OnKilled(EnemyBrain e)
        {
            if (!live || cleared || !enemies.Contains(e)) return;
            Remaining = CountAlive();
            Changed?.Invoke(this);
            if (string.IsNullOrEmpty(defeatId)) return;
            if (Remaining > 0) return;   // the HUD counter shows how many are left
            Clear();
        }

        private void Clear()
        {
            cleared = true;
            if (Current == this) Current = null;
            foreach (var g in content)   // the area is won: SUVs stop chasing and shooting
                if (g != null) foreach (var p in g.GetComponentsInChildren<PursuerCar>()) p.Disengage();
            if (slowMotionOnClear) SlowMotion.Trigger(0.25f, 1.1f);
            MissionEvents.Report(ObjectiveType.Defeat, defeatId);
            if (MissionManager.Instance != null) MissionManager.Instance.SaveAfterFight(missionId, defeatId);
        }
    }
}
