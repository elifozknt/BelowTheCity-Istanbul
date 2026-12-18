using System;
using System.Collections.Generic;
using BelowTheCity.Combat;
using BelowTheCity.Core;
using UnityEngine;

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
        [Tooltip("Reported as ObjectiveType.Defeat when all enemies below are down (empty = no report).")]
        [SerializeField] private string defeatId;
        [SerializeField] private GameObject[] content = new GameObject[0];
        [SerializeField] private string messageSender = "Karaköy Kargo — Şef";
        [TextArea, SerializeField] private string startMessage;
        [SerializeField] private bool slowMotionOnClear = true;

        private readonly List<EnemyBrain> enemies = new List<EnemyBrain>();
        private bool live, cleared;
        private float nextCheck;

        public bool IsLive => live;
        public int Remaining { get; private set; }
        public static event Action<StoryEncounter> Changed;

        /// <summary>PART 10.4: the encounter the HUD shows "KALAN SİLAHLI: n" for.</summary>
        public static StoryEncounter Current { get; private set; }
        public bool CountsKills => !string.IsNullOrEmpty(defeatId);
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
            bool want = mm != null && ShouldBeLive(mm.ActiveMission != null ? mm.ActiveMission.missionId : null,
                mm.CurrentObjective != null ? mm.CurrentObjective.targetId : null, missionId, activeDuring);
            if (want == live) return;
            live = want;
            if (live) Begin(); else { SetContent(false); if (Current == this) Current = null; }
            Changed?.Invoke(this);
        }

        private void Begin()
        {
            cleared = false;
            liveSince = Time.time;
            lowSince = -1f;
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
            if (!string.IsNullOrEmpty(startMessage)) GameNotifications.Message(messageSender, startMessage);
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
                // stuck somewhere unreachable for 40 s: bring him near the courier, or count him as down
                if (lowSince > 0f && Time.time - lowSince > 40f && PlayerLocator.Exists &&
                    (e.transform.position - PlayerLocator.Position).sqrMagnitude > 35f * 35f)
                {
                    if (!e.BringTo(PlayerLocator.Position)) e.ForceKill();
                    lowSince = Time.time;   // give the moved one time to arrive
                }
            }
        }

        private float nextSafety;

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
            if (Remaining > 0) { GameNotifications.Toast($"Kalan silahlı: {Remaining}"); return; }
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
        }
    }
}
