using System.Collections;
using BelowTheCity.AI;
using BelowTheCity.Audio;
using BelowTheCity.CameraSystem;
using BelowTheCity.Core;
using BelowTheCity.Interfaces;
using BelowTheCity.Player;
using UnityEngine;

namespace BelowTheCity.Combat
{
    /// <summary>
    /// PART 9: one blast: damage falls off to the edge of the radius, pushes rigidbodies, dents cars,
    /// sets off other barrels (chain reactions), fireball + light flash + smoke, sound, camera shake, noise.
    /// </summary>
    public sealed class Explosion : MonoBehaviour
    {
        private static readonly Collider[] Hits = new Collider[96];

        /// <summary>Damage at distance d for a blast of radius r (full in the inner 30 %, 0 at the edge). Unit-tested.</summary>
        public static float DamageAt(float maxDamage, float distance, float radius)
        {
            if (radius <= 0f || distance >= radius) return 0f;
            float t = Mathf.InverseLerp(radius * 0.3f, radius, distance);
            return maxDamage * (1f - t * t);
        }

        public static void Explode(Vector3 position, float radius, float maxDamage, float force, GameObject source)
        {
            int n = Physics.OverlapSphereNonAlloc(position, radius, Hits, ~0, QueryTriggerInteraction.Ignore);
            var done = new System.Collections.Generic.HashSet<Object>();
            bool playerHit = false;
            int kills = 0;
            for (int i = 0; i < n; i++)
            {
                var c = Hits[i];
                if (c == null) continue;
                float d = Vector3.Distance(position, c.ClosestPoint(position));
                float dmg = DamageAt(maxDamage, d, radius);

                if (!playerHit && PlayerLocator.IsPlayerCollider(c, out bool inVehicle))
                {
                    playerHit = true;
                    var ph = PlayerLocator.Player.GetComponent<PlayerHealth>();
                    if (ph != null && dmg > 0f) ph.TakeDamage(dmg * (inVehicle ? 0.35f : 0.8f), position, source != null ? source : null);
                }

                var target = c.GetComponentInParent<IDamageable>();
                if (target != null && !(target is PlayerHealth) && done.Add((Object)target))
                {
                    bool alive = target.IsAlive;
                    target.TakeDamage(dmg, position, source);
                    if (alive && !target.IsAlive && (target as Component).GetComponent<EnemyBrain>() != null) kills++;
                }

                var car = c.GetComponentInParent<BelowTheCity.Vehicles.VehicleDamage>();
                if (car != null && done.Add(car)) car.ApplyHit(c.ClosestPoint(position), Mathf.Clamp01(dmg / Mathf.Max(1f, maxDamage) + 0.2f));

                var rb = c.attachedRigidbody;
                if (rb != null && !rb.isKinematic && done.Add(rb)) rb.AddExplosionForce(force, position, radius, 1.2f, ForceMode.Impulse);
            }

            Sfx.Play(SoundId.Explosion, position, 1f);
            CameraShake.Shake(position, 0.9f, radius * 6f);
            NoiseSystem.Emit(position, radius * 10f, NoiseType.Gunshot, source);
            Visual(position, radius);
            if (kills >= 2) SlowMotion.Trigger(0.3f, 0.8f);
        }

        private static void Visual(Vector3 position, float radius)
        {
            var go = new GameObject("Explosion");
            go.transform.position = position;
            var fx = go.AddComponent<Explosion>();
            fx.StartCoroutine(fx.Run(radius));
        }

        private IEnumerator Run(float radius)
        {
            var light = gameObject.AddComponent<Light>();
            light.type = LightType.Point;
            light.color = new Color(1f, 0.6f, 0.25f);
            light.range = radius * 4f;
            light.intensity = 14f;
            light.shadows = LightShadows.None;

            var ps = BuildFire(radius);
            ps.Play();
            float t = 0f;
            while (t < 0.6f)
            {
                t += Time.deltaTime;
                light.intensity = Mathf.Lerp(14f, 0f, t / 0.6f);
                yield return null;
            }
            light.enabled = false;   // URP adds its own data component, so the Light alone cannot be destroyed
            yield return new WaitForSeconds(4f);
            Destroy(gameObject);
        }

        /// <summary>Fireball + debris sparks + lingering smoke, built in code (no prefab needed).</summary>
        private ParticleSystem BuildFire(float radius)
        {
            var ps = gameObject.AddComponent<ParticleSystem>();
            ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            var main = ps.main;
            main.duration = 0.5f;
            main.loop = false;
            main.startLifetime = new ParticleSystem.MinMaxCurve(0.5f, 1.4f);
            main.startSpeed = new ParticleSystem.MinMaxCurve(radius * 0.6f, radius * 1.8f);
            main.startSize = new ParticleSystem.MinMaxCurve(radius * 0.35f, radius * 0.8f);
            main.startColor = new ParticleSystem.MinMaxGradient(new Color(1f, 0.75f, 0.3f), new Color(0.35f, 0.3f, 0.28f, 0.8f));
            main.gravityModifier = -0.15f;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            var em = ps.emission;
            em.rateOverTime = 0f;
            em.SetBursts(new[] { new ParticleSystem.Burst(0f, 60), new ParticleSystem.Burst(0.08f, 30) });
            var shape = ps.shape;
            shape.shapeType = ParticleSystemShapeType.Sphere;
            shape.radius = radius * 0.2f;
            var col = ps.colorOverLifetime;
            col.enabled = true;
            var g = new Gradient();
            g.SetKeys(
                new[] { new GradientColorKey(new Color(1f, 0.9f, 0.5f), 0f), new GradientColorKey(new Color(1f, 0.35f, 0.1f), 0.25f), new GradientColorKey(new Color(0.2f, 0.19f, 0.18f), 0.6f) },
                new[] { new GradientAlphaKey(1f, 0f), new GradientAlphaKey(0.8f, 0.5f), new GradientAlphaKey(0f, 1f) });
            col.color = g;
            var size = ps.sizeOverLifetime;
            size.enabled = true;
            size.size = new ParticleSystem.MinMaxCurve(1f, AnimationCurve.Linear(0f, 0.6f, 1f, 1.8f));
            var limit = ps.limitVelocityOverLifetime;
            limit.enabled = true;
            limit.dampen = 0.25f;
            var r = GetComponent<ParticleSystemRenderer>();
            if (fireMaterial == null)
            {
                var sh = Shader.Find("Universal Render Pipeline/Particles/Unlit");
                if (sh == null) sh = Shader.Find("Sprites/Default");
                if (sh != null)
                {
                    fireMaterial = new Material(sh);
                    if (fireMaterial.HasProperty("_Surface")) { fireMaterial.SetFloat("_Surface", 1f); fireMaterial.SetFloat("_Blend", 2f); }
                    fireMaterial.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
                    fireMaterial.renderQueue = 3000;
                }
            }
            if (sharedFireMaterial != null) r.sharedMaterial = sharedFireMaterial;
            else if (fireMaterial != null) r.sharedMaterial = fireMaterial;
            return ps;
        }

        private static Material fireMaterial;
        /// <summary>Set by the scene (ShotEffects) to the project's particle material so builds never miss a shader.</summary>
        public static Material sharedFireMaterial;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics() { fireMaterial = null; sharedFireMaterial = null; }
    }
}
