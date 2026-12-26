using UnityEngine;

namespace BelowTheCity.Story
{
    /// <summary>
    /// PART 16: moves the dragon's parts by code (no animation clips): wings beat with sine waves, the outer wing follows
    /// a little later, neck and tail sway. Asleep it is a stone statue: folded wings, stone material.
    /// </summary>
    public sealed class DragonRig : MonoBehaviour
    {
        [SerializeField] private Transform body, neck, jaw;
        [SerializeField] private Transform wingLeft, wingRight, tipLeft, tipRight;
        [SerializeField] private Transform[] tail = new Transform[0];
        [SerializeField] private Material stone;
        [SerializeField] private AudioSource flap;

        /// <summary>0 = folded on the ground, 1 = spread for flying.</summary>
        public float Spread { get; set; }
        /// <summary>Wing beats per second (gliding: slow).</summary>
        public float BeatRate { get; set; } = 1f;
        public float JawOpen { get; set; }

        private Renderer[] renderers;
        private Material[][] living;
        private bool asleep;
        private float phase, spread, mouth, bodyY;

        private void Awake()
        {
            renderers = GetComponentsInChildren<Renderer>(true);
            living = new Material[renderers.Length][];
            for (int i = 0; i < renderers.Length; i++) living[i] = renderers[i].sharedMaterials;
            bodyY = body.localPosition.y;
        }

        public void SetAsleep(bool value)
        {
            asleep = value;
            for (int i = 0; i < renderers.Length; i++)
            {
                if (!value) { renderers[i].sharedMaterials = living[i]; continue; }
                var all = new Material[living[i].Length];
                for (int k = 0; k < all.Length; k++) all[k] = stone;
                renderers[i].sharedMaterials = all;
            }
        }

        private void LateUpdate()
        {
            float dt = Time.deltaTime, t = Time.time;
            spread = Mathf.MoveTowards(spread, asleep ? 0f : Spread, dt * 1.6f);
            mouth = Mathf.MoveTowards(mouth, asleep ? 0f : JawOpen, dt * 5f);
            float before = phase;
            phase += dt * BeatRate * 2f * Mathf.PI;
            if (flap != null && spread > 0.6f && Mathf.Floor(before / (2f * Mathf.PI)) != Mathf.Floor(phase / (2f * Mathf.PI))) flap.Play();

            float beat = Mathf.Sin(phase), late = Mathf.Sin(phase - 0.9f);
            // folded: wing up and back along the body. spread: level, beating
            var inner = Quaternion.Slerp(Quaternion.Euler(0f, 62f, 38f), Quaternion.Euler(0f, 4f, 6f + beat * 27f), spread);
            var outer = Quaternion.Slerp(Quaternion.Euler(0f, 0f, -128f), Quaternion.Euler(0f, 0f, late * 30f - 6f), spread);
            wingRight.localRotation = inner;
            tipRight.localRotation = outer;
            wingLeft.localRotation = Mirror(inner);
            tipLeft.localRotation = Mirror(outer);

            float alive = asleep ? 0f : 1f;
            body.localPosition = new Vector3(0f, bodyY + alive * (spread * -beat * 0.16f + (1f - spread) * Mathf.Sin(t * 1.4f) * 0.02f), body.localPosition.z);
            neck.localRotation = Quaternion.Euler(alive * (Mathf.Sin(t * 1.1f) * 3f - spread * 6f), alive * Mathf.Sin(t * 0.7f) * 7f * (1f - spread * 0.6f), 0f);
            jaw.localRotation = Quaternion.Euler(mouth * 26f, 0f, 0f);
            for (int i = 0; i < tail.Length; i++)
                tail[i].localRotation = Quaternion.Euler(alive * Mathf.Sin(t * 1.3f - i) * 4f, alive * Mathf.Sin(t * 1.0f - i * 0.8f) * 9f, 0f);
        }

        /// <summary>The same turn on the other side of the body (mirrored on X). Unit-tested.</summary>
        public static Quaternion Mirror(Quaternion q) => new Quaternion(q.x, -q.y, -q.z, q.w);
    }
}
