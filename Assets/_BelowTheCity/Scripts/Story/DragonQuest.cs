using BelowTheCity.Abilities;
using BelowTheCity.Audio;
using BelowTheCity.Core;
using BelowTheCity.SideJobs;
using UnityEngine;

namespace BelowTheCity.Story
{
    /// <summary>
    /// PART 16: "Işığın Halkaları". The first flight starts a race through rings of light: round the Galata tower,
    /// low over the Bosphorus, under the bridge and over its towers. Each ring gives some seconds back.
    /// </summary>
    public sealed class DragonQuest : MonoBehaviour
    {
        public const string DoneFlag = "dragon.rings";

        [SerializeField] private DragonMount dragon;
        [SerializeField] private Transform[] rings = new Transform[0];
        [SerializeField] private AudioSource chime;
        [SerializeField, Min(10f)] private float startTime = 60f;
        [SerializeField, Min(0f)] private float ringBonus = 14f;
        [SerializeField, Min(1f)] private float ringRadius = 7.5f;
        [SerializeField] private int reputation = 500;
        [SerializeField, TextArea] private string[] startLines = new string[0];
        [SerializeField, TextArea] private string[] endLines = new string[0];

        private int next = -1;
        private float left;
        private Vector3 before;

        private static WorldStateManager World => WorldStateManager.Instance;

        private void OnEnable() { dragon.TookOff += Begin; Show(); }
        private void OnDisable() => dragon.TookOff -= Begin;

        private void Begin()
        {
            if (next >= 0 || World == null || World.HasFlag(DoneFlag)) return;
            next = 0;
            left = startTime;
            before = dragon.transform.position;
            Show();
            StoryPanel.Say("KEREM  •  rüzgârın içinden", startLines);
            GameNotifications.Toast("IŞIĞIN HALKALARI  •  Altın halkaların içinden uç!");
        }

        private void Update()
        {
            if (next < 0) return;
            Vector3 now = dragon.transform.position + Vector3.up * 1.6f;
            left -= Time.deltaTime;
            float distance = Vector3.Distance(now, rings[next].position);
            StoryPanel.Status($"HALKA {next + 1}/{rings.Length}   •   {distance:0} m  {Side(dragon.transform.InverseTransformPoint(rings[next].position))}   •   {Mathf.Max(0f, left):0} sn");
            if (Passes(before, now, rings[next].position, ringRadius)) Pass();
            else if (left <= 0f || !dragon.IsOccupied) End("Işık söndü. Yeniden havalanınca tekrar dene.");
            before = now;
        }

        /// <summary>Where the ring is, seen from the dragon (local point). Unit-tested.</summary>
        public static string Side(Vector3 local)
        {
            float angle = Mathf.Atan2(local.x, local.z) * Mathf.Rad2Deg;
            if (Mathf.Abs(angle) > 125f) return "ARKANDA";
            if (Mathf.Abs(angle) > 18f) return angle > 0f ? "SAĞDA" : "SOLDA";
            return local.y > 9f ? "YUKARIDA" : local.y < -9f ? "AŞAĞIDA" : "ÖNÜNDE";
        }

        /// <summary>True if the way between two frames came close enough to the middle of the ring (fast flight never skips one). Unit-tested.</summary>
        public static bool Passes(Vector3 a, Vector3 b, Vector3 centre, float radius)
        {
            Vector3 d = b - a;
            float t = d.sqrMagnitude < 0.0001f ? 0f : Mathf.Clamp01(Vector3.Dot(centre - a, d) / d.sqrMagnitude);
            return (a + d * t - centre).sqrMagnitude <= radius * radius;
        }

        private void Pass()
        {
            if (chime != null) { chime.transform.position = rings[next].position; chime.pitch = 1f + next * 0.07f; chime.Play(); }
            left += ringBonus;
            next++;
            if (next < rings.Length) { Show(); return; }

            World.SetFlag(DoneFlag);
            Reputation.Value += reputation;
            CrateRewards.Apply(new CrateReward("TAM DONANIM", RewardKind.FullKit, 1, Rarity.Legendary));
            Sfx.Play2D(SoundId.JobComplete);
            StoryPanel.Say("KEREM  •  rüzgârın içinden", endLines);
            End($"GÖKYÜZÜ SENİN!  +{reputation} itibar, tam donanım");
        }

        private void End(string message)
        {
            next = -1;
            StoryPanel.Status("");
            GameNotifications.Toast(message);
            Show();
        }

        /// <summary>The next ring at full size, the one after it small as a hint where to go.</summary>
        private void Show()
        {
            for (int i = 0; i < rings.Length; i++)
            {
                bool on = next >= 0 && (i == next || i == next + 1);
                rings[i].gameObject.SetActive(on);
                rings[i].localScale = Vector3.one * (i == next ? 1f : 0.45f);
            }
        }
    }
}
