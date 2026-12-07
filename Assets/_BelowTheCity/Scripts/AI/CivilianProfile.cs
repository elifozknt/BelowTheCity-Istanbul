using UnityEngine;

namespace BelowTheCity.AI
{
    [CreateAssetMenu(menuName = "Below The City/AI/Civilian Profile", fileName = "SO_Civilian")]
    public sealed class CivilianProfile : ScriptableObject
    {
        [Header("Movement (m/s)")]
        [Min(0f)] public float walkSpeed = 1.3f;
        [Min(0f)] public float runSpeed = 4.2f;
        [Tooltip("Stands in place (shopkeepers, mission givers).")]
        public bool stationary;

        [Header("Routine")]
        public Vector2 idleTimeRange = new Vector2(2f, 6f);
        [Min(1f)] public float wanderRadius = 20f;
        [Tooltip("Too far from home -> Return.")]
        [Min(1f)] public float homeRadius = 35f;

        [Header("Perception")]
        [Min(1f)] public float viewDistance = 12f;
        [Range(20f, 360f)] public float viewAngle = 150f;
        [Min(0f)] public float hearingMultiplier = 1f;

        [Header("Observe (curious about the player)")]
        [Min(0f)] public float observeDistance = 6f;
        [Min(0f)] public float observeTime = 3f;
        [Min(0f)] public float observeCooldown = 10f;

        [Header("React (danger)")]
        [Min(1f)] public float fleeDistance = 12f;
        [Min(0f)] public float reactDuration = 5f;
        [Tooltip("A car faster than this, closer than vehicleDangerDistance, scares people.")]
        [Min(0f)] public float vehicleDangerSpeedKmh = 18f;
        [Min(0f)] public float vehicleDangerDistance = 9f;

        [Header("Talk")]
        [Min(0.5f)] public float talkTime = 3.5f;
        [TextArea] public string[] lines =
        {
            "Akşamüstü Boğaz başka güzel, değil mi?",
            "Dün gece metrodan garip sesler geliyordu...",
            "Galata'da telefonum durup durup çekmiyor.",
            "Simit tazeymiş, kaçırma!",
            "Yine elektrikler gidip geldi, fark ettin mi?"
        };
        [TextArea] public string[] panicLines = { "Dikkat et!", "Ne yapıyorsun?!", "Aman!" };
        [Tooltip("Said during the blackout (package delivered, power not restored).")]
        [TextArea] public string[] blackoutLines =
        {
            "Bütün Karaköy karanlıkta kaldı!", "Telefonum da çekmiyor, ne oluyor?",
            "Metro tarafından bir uğultu geliyor…", "Elektrikler yer altından mı gidiyor?"
        };
        [Tooltip("Said after the energy core woke up.")]
        [TextArea] public string[] restoredLines =
        {
            "Işıklar geri geldi! Hem de hiç olmadığı kadar parlak!", "Boğaz'a bak, havai fişek mi o?",
            "Şehrin altından bir ses geldi, sanki biri uyandı.", "Ne güzel bir gece!"
        };
    }
}
