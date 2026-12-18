using BelowTheCity.Audio;
using UnityEngine;

namespace BelowTheCity.Vehicles
{
    /// <summary>
    /// PART 6 - visible crash damage.
    /// Çarpışma hızına göre gövde mesh'i temas noktasında içeri göçer (ezik), kıvılcım saçılır,
    /// ağır darbede far kırılır (ışık söner + cam sesi), hasar arttıkça motordan duman çıkar
    /// ve araç biraz güç kaybeder. Repair() her şeyi ilk haline döndürür.
    /// The body meshes must be imported with Read/Write enabled (BTCAssetFactory.Part6 does this).
    /// </summary>
    [RequireComponent(typeof(Rigidbody))]
    public sealed class VehicleDamage : MonoBehaviour
    {
        [Header("Meshes to dent (LOD0 + LOD1 body)")]
        [SerializeField] private MeshFilter[] deformTargets = new MeshFilter[0];

        [Header("Impact")]
        [SerializeField, Min(0f)] private float minImpactSpeed = 3.5f;
        [SerializeField, Min(1f)] private float maxImpactSpeed = 24f;
        [SerializeField, Min(0.05f)] private float dentRadius = 0.75f;
        [Tooltip("Dent depth (m) of a crash at maxImpactSpeed.")]
        [SerializeField, Min(0f)] private float maxDentPerHit = 0.14f;
        [Tooltip("No vertex ever moves further than this from its original position.")]
        [SerializeField, Min(0f)] private float maxTotalDent = 0.22f;
        [SerializeField, Min(0f)] private float cooldown = 0.2f;

        [Header("Consequences")]
        [Tooltip("Health lost by a crash at maxImpactSpeed (health is 0..1).")]
        [SerializeField, Range(0f, 1f)] private float maxHealthLossPerHit = 0.3f;
        [Tooltip("Engine power at 0 health (fraction of the normal torque).")]
        [SerializeField, Range(0.2f, 1f)] private float minPowerScale = 0.55f;
        [SerializeField, Range(0f, 1f)] private float smokeBelowHealth = 0.55f;
        [SerializeField] private ParticleSystem sparks;
        [SerializeField] private ParticleSystem smoke;
        [Tooltip("Headlight beams: index 0 = left, 1 = right.")]
        [SerializeField] private Light[] headlights = new Light[0];

        private VehicleController controller;
        private Mesh[] meshes;
        private Vector3[][] original, current;
        private float lastHit = -10f;
        private bool[] lightBroken;

        public float Health { get; private set; } = 1f;
        public event System.Action<float> Damaged;   // new health

        private void Awake() => EnsureInit();

        // PART 10.1: story/side-job content starts hidden; Repair()/ApplyHit() may run before Awake did
        private void EnsureInit()
        {
            if (meshes != null) return;
            controller = GetComponent<VehicleController>();
            lightBroken = new bool[headlights.Length];
            meshes = new Mesh[deformTargets.Length];
            original = new Vector3[deformTargets.Length][];
            current = new Vector3[deformTargets.Length][];
            for (int i = 0; i < deformTargets.Length; i++)
            {
                var mf = deformTargets[i];
                if (mf == null || mf.sharedMesh == null || !mf.sharedMesh.isReadable) continue;
                meshes[i] = mf.mesh;   // per-vehicle instance, so dents never leak into the shared asset
                original[i] = meshes[i].vertices;
                current[i] = (Vector3[])original[i].Clone();
            }
            if (smoke != null) smoke.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        }

        private void OnDestroy()
        {
            if (meshes == null) return;
            foreach (var m in meshes) if (m != null) Destroy(m);
        }

        private void OnCollisionEnter(Collision collision)
        {
            float speed = collision.relativeVelocity.magnitude;
            if (speed < minImpactSpeed || Time.time - lastHit < cooldown) return;
            lastHit = Time.time;

            float k = ImpactStrength(speed, minImpactSpeed, maxImpactSpeed);
            Vector3 point = collision.contactCount > 0 ? collision.GetContact(0).point : transform.position;
            ApplyHit(point, k);
        }

        /// <summary>Applies one hit at a world-space point with strength k (0..1). Public for scripted crashes and tests in play mode.</summary>
        public void ApplyHit(Vector3 worldPoint, float k)
        {
            EnsureInit();
            k = Mathf.Clamp01(k);
            float depth = maxDentPerHit * (0.25f + 0.75f * k);
            for (int i = 0; i < meshes.Length; i++)
            {
                if (meshes[i] == null) continue;
                Transform t = deformTargets[i].transform;
                Vector3 p = t.InverseTransformPoint(worldPoint);
                Vector3 centre = meshes[i].bounds.center;
                int moved = Dent(current[i], original[i], p, InwardDirection(p, centre), dentRadius / Mathf.Max(0.01f, t.lossyScale.x),
                                 depth, maxTotalDent);
                if (moved == 0) continue;
                meshes[i].vertices = current[i];
                meshes[i].RecalculateNormals();
                meshes[i].RecalculateBounds();
            }

            if (sparks != null)
            {
                sparks.transform.position = worldPoint;
                sparks.Emit(Mathf.RoundToInt(Mathf.Lerp(8f, 45f, k)));
            }

            if (k > 0.55f) BreakHeadlightNear(worldPoint);

            Health = HealthAfter(Health, k, maxHealthLossPerHit);
            if (controller != null) controller.PowerScale = PowerScaleFor(Health, minPowerScale);
            if (smoke != null && Health < smokeBelowHealth && !smoke.isPlaying) smoke.Play();
            if (smoke != null)
            {
                var em = smoke.emission;
                em.rateOverTime = Mathf.Lerp(4f, 26f, Mathf.InverseLerp(smokeBelowHealth, 0f, Health));
            }
            Damaged?.Invoke(Health);
        }

        private void BreakHeadlightNear(Vector3 worldPoint)
        {
            Vector3 local = transform.InverseTransformPoint(worldPoint);
            if (local.z < 0.8f) return;                     // only front hits reach the lamps
            int side = local.x < 0f ? 0 : 1;
            if (side >= headlights.Length || headlights[side] == null || lightBroken[side]) return;
            lightBroken[side] = true;
            headlights[side].enabled = false;
            Sfx.Play(SoundId.GlassBreak, worldPoint, 0.9f);
        }

        /// <summary>Undo every dent, relight the lamps, stop the smoke, full power.</summary>
        public void Repair()
        {
            EnsureInit();
            Health = 1f;
            if (controller != null) controller.PowerScale = 1f;
            for (int i = 0; i < meshes.Length; i++)
            {
                if (meshes[i] == null) continue;
                System.Array.Copy(original[i], current[i], original[i].Length);
                meshes[i].vertices = current[i];
                meshes[i].RecalculateNormals();
                meshes[i].RecalculateBounds();
            }
            for (int i = 0; i < headlights.Length; i++)
            {
                lightBroken[i] = false;
                if (headlights[i] != null) headlights[i].enabled = true;
            }
            if (smoke != null) smoke.Stop(true, ParticleSystemStopBehavior.StopEmitting);
            Damaged?.Invoke(Health);
        }

        // ------------------------------------------------------------------ pure logic (EditMode tests)

        /// <summary>0 at minSpeed, 1 at maxSpeed and above.</summary>
        public static float ImpactStrength(float speed, float minSpeed, float maxSpeed) =>
            Mathf.Clamp01((speed - minSpeed) / Mathf.Max(0.001f, maxSpeed - minSpeed));

        public static float HealthAfter(float health, float k, float maxLoss) =>
            Mathf.Clamp01(health - maxLoss * (0.15f + 0.85f * Mathf.Clamp01(k)));

        public static float PowerScaleFor(float health, float minScale) => Mathf.Lerp(minScale, 1f, Mathf.Clamp01(health));

        /// <summary>Mostly horizontal direction from the hit point towards the body centre.</summary>
        public static Vector3 InwardDirection(Vector3 localPoint, Vector3 localCentre)
        {
            Vector3 d = localCentre - localPoint;
            d.y *= 0.35f;
            return d.sqrMagnitude > 1e-6f ? d.normalized : Vector3.down;
        }

        /// <summary>
        /// Pushes vertices within radius of p along dir (smooth falloff + a little per-vertex crumple),
        /// never further than maxTotal from the original. Returns how many vertices moved.
        /// </summary>
        public static int Dent(Vector3[] verts, Vector3[] original, Vector3 p, Vector3 dir, float radius, float depth, float maxTotal)
        {
            if (verts == null || original == null || radius <= 0f || depth <= 0f) return 0;
            float r2 = radius * radius;
            int moved = 0;
            for (int i = 0; i < verts.Length; i++)
            {
                Vector3 v = verts[i];
                float d2 = (v - p).sqrMagnitude;
                if (d2 >= r2) continue;
                float f = 1f - Mathf.Sqrt(d2) / radius;
                f *= f;
                float crumple = 0.75f + 0.5f * Hash01(original[i]);   // by position: split (hard-edge) vertices stay together
                Vector3 nv = v + dir * (depth * f * crumple);
                Vector3 offset = nv - original[i];
                if (offset.sqrMagnitude > maxTotal * maxTotal) nv = original[i] + offset.normalized * maxTotal;
                if ((nv - v).sqrMagnitude < 1e-10f) continue;
                verts[i] = nv;
                moved++;
            }
            return moved;
        }

        private static float Hash01(Vector3 p)
        {
            unchecked
            {
                int qx = Mathf.RoundToInt(p.x * 1000f), qy = Mathf.RoundToInt(p.y * 1000f), qz = Mathf.RoundToInt(p.z * 1000f);
                uint h = (uint)(qx * 73856093 ^ qy * 19349663 ^ qz * 83492791) * 2654435761u;
                h ^= h >> 13;
                h *= 0x5bd1e995u;
                h ^= h >> 15;
                return (h & 0xFFFF) / 65535f;
            }
        }
    }
}
