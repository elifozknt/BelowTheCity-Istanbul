using System.Collections.Generic;
using BelowTheCity.Audio;
using BelowTheCity.Combat;
using BelowTheCity.Core;
using BelowTheCity.Missions;
using UnityEngine;

namespace BelowTheCity.SideJobs
{
    /// <summary>
    /// PART 8: runs one side job at a time next to the story missions. Listens to the same gameplay reports
    /// (zones, interactions) plus kills, package pickups and rams; owns the GPS while a job runs; restarts
    /// the job's objects on failure (time out / the van got away).
    /// </summary>
    public sealed class SideJobManager : MonoBehaviour
    {
        [SerializeField] private SideJob[] jobs = new SideJob[0];

        public static SideJobManager Instance { get; private set; }

        public SideJob Active { get; private set; }
        public int StepIndex { get; private set; }
        public int Progress { get; private set; }
        public float Remaining { get; private set; } = -1f;
        public JobStep CurrentStep => Active != null && StepIndex < Active.steps.Count ? Active.steps[StepIndex] : null;
        public IReadOnlyList<SideJob> Jobs => jobs;

        public event System.Action Changed;

        private void Awake()
        {
            Instance = this;
            foreach (var j in jobs) if (j != null) SetContent(j, false);
        }

        private void OnEnable()
        {
            MissionEvents.Reported += OnReported;
            EnemyBrain.Killed += OnKilled;
            Pickup.Collected += OnCollected;
            ChaseTarget.Rammed += OnRammed;
            ChaseTarget.Escaped += OnEscaped;
            MissionManager.MarkerOverride = MarkerPosition;
        }

        private void OnDisable()
        {
            MissionEvents.Reported -= OnReported;
            EnemyBrain.Killed -= OnKilled;
            Pickup.Collected -= OnCollected;
            ChaseTarget.Rammed -= OnRammed;
            ChaseTarget.Escaped -= OnEscaped;
            if (MissionManager.MarkerOverride == (System.Func<Vector3?>)MarkerPosition) MissionManager.MarkerOverride = null;
            if (Instance == this) Instance = null;
        }

        // ---------------------------------------------------------------- availability

        [Tooltip("Side jobs open when this mission is finished, so the first chapter has one thing to do at a time.")]
        [SerializeField] private string unlockMission = "m1_last_delivery";
        private bool unlocked;

        private bool ShouldUnlock => string.IsNullOrEmpty(unlockMission) || WorldStateManager.Instance == null ||
                                     WorldStateManager.Instance.Data.IsMissionCompleted(unlockMission);

        private void Start()
        {
            unlocked = ShouldUnlock;
            RefreshStarters();
        }

        private void RefreshStarters()
        {
            bool on = unlocked && Active == null;
            foreach (var j in jobs) if (j != null && j.starter != null) j.starter.SetVisible(on);
        }

        // ---------------------------------------------------------------- start / end

        public void StartJob(SideJob job)
        {
            if (job == null || Active != null) return;
            Active = job;
            StepIndex = 0;
            Progress = 0;
            ResetContent(job);
            SetContent(job, true);
            RefreshStarters();

            Remaining = job.timeLimit > 0f ? job.timeLimit : -1f;
            if (job.autoTime)
            {
                var route = new List<Vector3>();
                foreach (var s in job.steps) if (s.marker != null) route.Add(s.marker.position);
                Remaining = SideJobLogic.AutoTime(PlayerLocator.Position, route, job.autoTimeSpeed, job.autoTimeBonus);
            }
            GameNotifications.Message(job.title, job.briefing);
            GameNotifications.Toast($"YAN İŞ: {job.title}");
            Sfx.Play2D(SoundId.JobStart, 0.9f);
            BeginStep();
        }

        private void BeginStep()
        {
            var s = CurrentStep;
            if (s == null) { Complete(); return; }
            Progress = 0;
            foreach (var g in s.hide) if (g != null) g.SetActive(false);
            foreach (var g in s.show) if (g != null) g.SetActive(true);
            Changed?.Invoke();
        }

        private void Advance(int amount = 1)
        {
            var s = CurrentStep;
            if (s == null) return;
            Progress += amount;
            if (Progress < s.count) { Changed?.Invoke(); return; }
            StepIndex++;
            BeginStep();
        }

        private void Complete()
        {
            var job = Active;
            Active = null;
            Remaining = -1f;
            Reputation.Value += job.reward;
            GameNotifications.Toast($"İŞ TAMAM: {job.title}  +{job.reward} itibar");
            if (!string.IsNullOrEmpty(job.completeText)) GameNotifications.Message(job.title, job.completeText);
            Sfx.Play2D(SoundId.JobComplete, 1f);
            Invoke(nameof(HideFinished), 6f);
            finished = job;
            RefreshStarters();
            var w = PlayerLocator.Player != null ? PlayerLocator.Player.GetComponent<PlayerWeapon>() : null;
            if (w != null) w.AddAmmo(24);
            Changed?.Invoke();
        }

        private SideJob finished;
        private void HideFinished() { if (finished != null && finished != Active) SetContent(finished, false); finished = null; }

        public void Fail(string reason)
        {
            var job = Active;
            if (job == null) return;
            Active = null;
            Remaining = -1f;
            GameNotifications.Toast($"İŞ BAŞARISIZ: {reason}");
            Sfx.Play2D(SoundId.JobFail, 1f);
            SetContent(job, false);
            RefreshStarters();
            Changed?.Invoke();
        }

        private static void SetContent(SideJob job, bool on)
        {
            foreach (var g in job.content) if (g != null) g.SetActive(on && !StartsHidden(job, g));
        }

        /// <summary>Objects a step shows are hidden until that step begins.</summary>
        private static bool StartsHidden(SideJob job, GameObject g)
        {
            foreach (var s in job.steps) foreach (var x in s.show) if (x == g) return true;
            return false;
        }

        private static void ResetContent(SideJob job)
        {
            foreach (var g in job.content)
            {
                if (g == null) continue;
                foreach (var e in g.GetComponentsInChildren<EnemyBrain>(true)) e.ResetEnemy();
                foreach (var p in g.GetComponentsInChildren<Pickup>(true)) p.ResetPickup();
                foreach (var c in g.GetComponentsInChildren<ChaseTarget>(true)) c.ResetChase();
                foreach (var p in g.GetComponentsInChildren<PursuerCar>(true)) p.ResetPursuer();      // PART 9
                foreach (var b in g.GetComponentsInChildren<ExplosiveBarrel>(true)) b.ResetBarrel();
            }
        }

        // ---------------------------------------------------------------- reports

        private void OnReported(ObjectiveType type, string id, bool inVehicle)
        {
            var s = CurrentStep;
            if (s == null) return;
            var t = type == ObjectiveType.ReachLocation ? JobStepType.GoTo : type == ObjectiveType.Interact ? JobStepType.Interact : (JobStepType)(-1);
            string vid = PlayerLocator.IsDriving ? PlayerLocator.Vehicle.VehicleId : null;
            if (SideJobLogic.Matches(s, t, id, inVehicle, vid)) Advance();
            else if (t == JobStepType.GoTo && s.type == JobStepType.GoTo && s.targetId == id && !string.IsNullOrEmpty(s.vehicleId) && vid != s.vehicleId)
                GameNotifications.Toast("Bu iş için doğru araçla gel.");
        }

        private void OnKilled(EnemyBrain e)
        {
            var s = CurrentStep;
            if (s != null && s.type == JobStepType.KillGroup && s.targetId == e.GroupId) Advance();
        }

        private void OnCollected(Pickup p)
        {
            var s = CurrentStep;
            if (s != null && s.type == JobStepType.Collect && p.Kind == PickupKind.Package && s.targetId == p.GroupId) Advance();
        }

        private void OnRammed(ChaseTarget c)
        {
            var s = CurrentStep;
            if (s != null && s.type == JobStepType.Ram && s.targetId == c.TargetId) Advance();
        }

        private void OnEscaped(ChaseTarget c)
        {
            var s = CurrentStep;
            if (s != null && s.type == JobStepType.Ram && s.targetId == c.TargetId) Fail("Kamyonet kaçtı.");
        }

        private void Update()
        {
            if (!unlocked && ShouldUnlock)
            {
                unlocked = true;
                RefreshStarters();
                GameNotifications.Toast("Yan işler açıldı. Haritada (M) sarı simgelere bak.");
            }
            if (Active == null || Remaining < 0f) return;
            if (GameManager.Instance != null && GameManager.Instance.State != GameState.Playing) return;
            Remaining -= Time.deltaTime;
            if (Remaining <= 0f) Fail("Süre doldu.");
        }

        // ---------------------------------------------------------------- GPS

        private Vector3? MarkerPosition()
        {
            var s = CurrentStep;
            if (s == null) return null;
            if (s.marker != null && s.marker.gameObject.activeInHierarchy) return s.marker.position;
            Vector3 me = PlayerLocator.Position;
            float best = float.MaxValue;
            Vector3? result = null;
            foreach (var g in Active.content)
            {
                if (g == null || !g.activeInHierarchy) continue;
                if (s.type == JobStepType.KillGroup)
                    foreach (var e in g.GetComponentsInChildren<EnemyBrain>())
                        if (e.IsAlive && e.GroupId == s.targetId) Consider(e.transform.position + Vector3.up * 2f);
                if (s.type == JobStepType.Collect)
                    foreach (var p in g.GetComponentsInChildren<Pickup>())
                        if (p.Available && p.GroupId == s.targetId) Consider(p.transform.position + Vector3.up);
                if (s.type == JobStepType.Ram)
                    foreach (var c in g.GetComponentsInChildren<ChaseTarget>())
                        if (c.TargetId == s.targetId) Consider(c.transform.position + Vector3.up * 2.5f);
            }
            return result;

            void Consider(Vector3 p)
            {
                float d = (p - me).sqrMagnitude;
                if (d < best) { best = d; result = p; }
            }
        }
    }
}
