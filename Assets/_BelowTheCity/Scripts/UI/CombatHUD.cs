using BelowTheCity.Combat;
using BelowTheCity.Core;
using BelowTheCity.SideJobs;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace BelowTheCity.UI
{
    /// <summary>
    /// PART 8: crosshair (opens with spread, hidden while driving), ammo "12 / 60", hit marker (red X on kill),
    /// and the side-job panel (title, current step with progress, countdown, reputation stars).
    /// </summary>
    public sealed class CombatHUD : MonoBehaviour
    {
        [SerializeField] private PlayerWeapon weapon;
        [SerializeField] private RectTransform crosshair;
        [SerializeField] private Image[] crosshairBars = new Image[0];
        [SerializeField] private Graphic hitMarker;
        [SerializeField] private TMP_Text ammo;
        [SerializeField] private GameObject jobRoot;
        [SerializeField] private TMP_Text jobTitle;
        [SerializeField] private TMP_Text jobStep;
        [SerializeField] private TMP_Text jobTimer;
        [SerializeField] private TMP_Text reputation;
        [SerializeField] private TMP_Text remainingText;   // PART 10.4: "KALAN SİLAHLI: n"
        [SerializeField] private GameObject remainingRoot;
        private int lastRemaining = -1;
        [SerializeField] private RectTransform[] enemyMarkers = new RectTransform[0];   // PART 10.5: where the last ones are
        [SerializeField] private TMP_Text[] enemyMarkerTexts = new TMP_Text[0];

        private float hitUntil;
        private bool lastKill;
        private int lastRep = -1;
        private float repUntil = -1f;
        private int lastMag = -1, lastReserve = -1, lastProgress = -1, lastSecond = -1;
        private bool lastReloading;
        private (Vector2 min, Vector2 max)? ammoBase;
        private JobStep lastStep;

        private void OnEnable()
        {
            if (weapon != null) weapon.HitConfirmed += OnHit;
        }

        private void OnDisable()
        {
            if (weapon != null) weapon.HitConfirmed -= OnHit;
        }

        /// <summary>When 3 or fewer gunmen are left, red markers (clamped to the screen edge) show each of them.</summary>
        private void EnemyMarkers(BelowTheCity.Missions.StoryEncounter enc, int remaining)
        {
            int used = 0;
            var cam = Camera.main;
            if (enc != null && remaining > 0 && remaining <= 3 && cam != null)
            {
                var canvasRt = transform as RectTransform;
                foreach (var e in enc.Enemies)
                {
                    if (used >= enemyMarkers.Length) break;
                    if (e == null || !e.IsAlive || !e.gameObject.activeInHierarchy) continue;
                    Vector3 world = e.transform.position + Vector3.up * 2.4f;
                    Vector3 vp = cam.WorldToViewportPoint(world);
                    if (vp.z < 0f) { vp.x = 1f - vp.x; vp.y = 0f; }   // behind: pin to the bottom edge
                    vp.x = Mathf.Clamp(vp.x, 0.04f, 0.96f);
                    vp.y = Mathf.Clamp(vp.y, 0.2f, 0.74f);   // clear of health, ammo, task and timer
                    var m = enemyMarkers[used];
                    if (!m.gameObject.activeSelf) m.gameObject.SetActive(true);
                    Vector2 size = canvasRt != null ? canvasRt.rect.size : new Vector2(1920f, 1080f);
                    m.anchoredPosition = new Vector2((vp.x - 0.5f) * size.x, (vp.y - 0.5f) * size.y);
                    if (used < enemyMarkerTexts.Length && enemyMarkerTexts[used] != null)
                        enemyMarkerTexts[used].text = $"{Mathf.RoundToInt(Vector3.Distance(cam.transform.position, e.transform.position))} m";
                    used++;
                }
            }
            for (int i = used; i < enemyMarkers.Length; i++)
                if (enemyMarkers[i] != null && enemyMarkers[i].gameObject.activeSelf) enemyMarkers[i].gameObject.SetActive(false);
        }

        private void OnHit(bool killed, bool headshot)
        {
            hitUntil = Time.unscaledTime + (killed ? 0.35f : 0.15f);
            lastKill = killed || headshot;
        }

        private void Update()
        {
            bool driving = PlayerLocator.IsDriving;
            bool armed = weapon != null && weapon.isActiveAndEnabled && (!driving || weapon.DriveByReady);   // PART 9: drive-by

            if (crosshair != null)
            {
                crosshair.gameObject.SetActive(armed);
                if (armed)
                {
                    float gap = 6f + weapon.CurrentSpread * 5f;
                    for (int i = 0; i < crosshairBars.Length; i++)
                    {
                        if (crosshairBars[i] == null) continue;
                        Vector2 dir = i == 0 ? Vector2.up : i == 1 ? Vector2.down : i == 2 ? Vector2.left : Vector2.right;
                        crosshairBars[i].rectTransform.anchoredPosition = dir * gap;
                        crosshairBars[i].color = weapon.IsAiming ? new Color(0.4f, 1f, 0.9f, 0.95f) : new Color(1f, 1f, 1f, 0.75f);
                    }
                }
            }

            if (hitMarker != null)
            {
                bool on = Time.unscaledTime < hitUntil;
                hitMarker.enabled = on;
                if (on) hitMarker.color = lastKill ? new Color(1f, 0.25f, 0.2f) : Color.white;
            }

            if (ammo != null)
            {
                if (weapon != null && lastMag >= 0 && weapon.Magazine != lastMag) HudCombat.Poke();   // a shot
                bool showAmmo = weapon != null && HudCombat.Evaluate(weapon, null);
                if (ammo.gameObject.activeSelf != showAmmo) ammo.gameObject.SetActive(showAmmo);
                if (ammoBase == null) ammoBase = (ammo.rectTransform.offsetMin, ammo.rectTransform.offsetMax);
                Vector2 lift = driving ? new Vector2(0f, 160f) : Vector2.zero;   // above the speedometer while driving
                ammo.rectTransform.offsetMin = ammoBase.Value.min + lift;
                ammo.rectTransform.offsetMax = ammoBase.Value.max + lift;
                if (weapon != null && (weapon.Magazine != lastMag || weapon.Reserve != lastReserve || weapon.IsReloading != lastReloading))
                {
                    lastMag = weapon.Magazine; lastReserve = weapon.Reserve; lastReloading = weapon.IsReloading;
                    ammo.text = lastReloading ? "<size=50%>DOLDURULUYOR…</size>" : $"{lastMag} <size=70%>/ {lastReserve}</size>";
                }
            }

            var jm = SideJobManager.Instance;
            bool job = jm != null && jm.Active != null;
            if (jobRoot != null && jobRoot.activeSelf != job) jobRoot.SetActive(job);
            if (!job) { lastStep = null; lastProgress = -1; lastSecond = -1; }
            if (job)
            {
                var s = jm.CurrentStep;
                if (s != lastStep || jm.Progress != lastProgress)
                {
                    lastStep = s; lastProgress = jm.Progress;
                    if (jobTitle != null) jobTitle.text = "YAN İŞ · " + jm.Active.title;
                    if (jobStep != null && s != null)
                        jobStep.text = s.count > 1 ? $"{s.text}  <color=#5CF2E0>{jm.Progress}/{s.count}</color>" : s.text;
                }
                if (jobTimer != null)
                {
                    jobTimer.gameObject.SetActive(jm.Remaining >= 0f);
                    int sec = Mathf.CeilToInt(jm.Remaining);
                    if (jm.Remaining >= 0f && sec != lastSecond)
                    {
                        lastSecond = sec;
                        jobTimer.text = ObjectiveTimerHUD.Format(jm.Remaining);
                        jobTimer.color = jm.Remaining < 15f ? new Color(1f, 0.3f, 0.25f) : new Color(1f, 0.85f, 0.35f);
                    }
                }
            }

            var enc = BelowTheCity.Missions.StoryEncounter.Current;
            int rem = enc != null && enc.IsLive ? enc.Remaining : -1;
            if (remainingText != null && rem != lastRemaining)
            {
                lastRemaining = rem;
                (remainingRoot != null ? remainingRoot : remainingText.gameObject).SetActive(rem > 0);
                if (rem > 0) remainingText.text = $"KALAN SİLAHLI: {rem}";
            }

            EnemyMarkers(enc, rem);

            int rep = Reputation.Value;
            if (reputation != null && rep != lastRep)
            {
                if (lastRep >= 0) repUntil = Time.time + 8f;
                lastRep = rep;
                reputation.text = $"{SideJobLogic.Stars(rep)}  <size=75%>{rep} itibar</size>";
            }
            bool showRep = job || Time.time < repUntil;   // only while it means something
            if (reputation != null && reputation.gameObject.activeSelf != showRep) reputation.gameObject.SetActive(showRep);
        }
    }
}
