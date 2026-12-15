using UnityEngine;
using UnityEngine.Rendering;

namespace BelowTheCity.EditorTools
{
    /// <summary>Code-built particle effects (sparks, bursts, fireworks) using URP's default particle material.</summary>
    internal static class VFXFactory
    {
        internal static Material ParticleMaterial()
        {
            var rp = GraphicsSettings.currentRenderPipeline;
            return rp != null ? rp.defaultParticleMaterial : null;
        }

        private static ParticleSystem Base(string name, Transform parent, Vector3 localPos, Color a, Color b,
            float lifetime, float speed, float size, float gravity, bool loop, bool playOnAwake)
        {
            var go = EditorUtil.Empty(name, parent, localPos);
            var ps = go.AddComponent<ParticleSystem>();
            ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);

            var main = ps.main;
            main.loop = loop;
            main.playOnAwake = playOnAwake;
            main.duration = 2f;
            main.startLifetime = lifetime;
            main.startSpeed = speed;
            main.startSize = size;
            main.startColor = new ParticleSystem.MinMaxGradient(a, b);
            main.gravityModifier = gravity;
            main.maxParticles = 600;
            main.simulationSpace = ParticleSystemSimulationSpace.World;

            var fade = new Gradient();
            fade.SetKeys(new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) },
                         new[] { new GradientAlphaKey(1f, 0f), new GradientAlphaKey(1f, 0.6f), new GradientAlphaKey(0f, 1f) });
            var col = ps.colorOverLifetime;
            col.enabled = true;
            col.color = new ParticleSystem.MinMaxGradient(fade);

            var renderer = go.GetComponent<ParticleSystemRenderer>();
            var mat = ParticleMaterial();
            if (mat != null) renderer.sharedMaterial = mat;
            renderer.shadowCastingMode = ShadowCastingMode.Off;
            return ps;
        }

        /// <summary>Electric sparks (fault, repair). Loops.</summary>
        public static ParticleSystem Sparks(string name, Transform parent, Vector3 localPos, Color color, bool playOnAwake)
        {
            var ps = Base(name, parent, localPos, color, Color.white, 0.5f, 4.5f, 0.07f, 1.2f, true, playOnAwake);
            var em = ps.emission;
            em.rateOverTime = 45f;
            var shape = ps.shape;
            shape.shapeType = ParticleSystemShapeType.Cone;
            shape.angle = 35f;
            shape.radius = 0.1f;
            return ps;
        }

        /// <summary>One-shot burst (core activation).</summary>
        public static ParticleSystem Burst(string name, Transform parent, Vector3 localPos, Color a, Color b, short count)
        {
            var ps = Base(name, parent, localPos, a, b, 2.2f, 14f, 0.35f, 0.15f, false, false);
            var em = ps.emission;
            em.rateOverTime = 0f;
            em.SetBursts(new[] { new ParticleSystem.Burst(0f, count) });
            var shape = ps.shape;
            shape.shapeType = ParticleSystemShapeType.Sphere;
            shape.radius = 1f;
            return ps;
        }

        /// <summary>Repeating firework bursts in the sky (finale).</summary>
        public static ParticleSystem Fireworks(string name, Transform parent, Vector3 localPos, Color a, Color b, float interval)
        {
            var ps = Base(name, parent, localPos, a, b, 1.8f, 16f, 0.5f, 0.35f, true, true);
            var main = ps.main;
            main.duration = interval;
            var em = ps.emission;
            em.rateOverTime = 0f;
            em.SetBursts(new[] { new ParticleSystem.Burst(0f, (short)110, (short)140, 1, interval) });
            var shape = ps.shape;
            shape.shapeType = ParticleSystemShapeType.Sphere;
            shape.radius = 0.5f;
            return ps;
        }

        /// <summary>PART 6: crash sparks. Never emits on its own: VehicleDamage moves it to the contact point and calls Emit().</summary>
        public static ParticleSystem CrashSparks(string name, Transform parent)
        {
            var ps = Base(name, parent, Vector3.zero, new Color(1f, 0.75f, 0.3f), new Color(1f, 0.95f, 0.8f), 0.45f, 7f, 0.05f, 1.6f, false, false);
            var main = ps.main;
            main.startLifetime = new ParticleSystem.MinMaxCurve(0.2f, 0.6f);
            main.startSpeed = new ParticleSystem.MinMaxCurve(3f, 9f);
            main.maxParticles = 200;
            var em = ps.emission;
            em.rateOverTime = 0f;
            var shape = ps.shape;
            shape.shapeType = ParticleSystemShapeType.Sphere;
            shape.radius = 0.15f;
            var r = ps.GetComponent<ParticleSystemRenderer>();
            r.renderMode = ParticleSystemRenderMode.Stretch;
            r.velocityScale = 0.04f;
            r.lengthScale = 1.5f;
            return ps;
        }

        /// <summary>PART 6: engine smoke of a badly damaged car. Loops once VehicleDamage starts it.</summary>
        public static ParticleSystem EngineSmoke(string name, Transform parent, Vector3 localPos)
        {
            var ps = Base(name, parent, localPos, new Color(0.25f, 0.25f, 0.27f, 0.55f), new Color(0.45f, 0.45f, 0.48f, 0.35f),
                2.4f, 1.3f, 0.7f, -0.06f, true, false);
            var main = ps.main;
            main.startSize = new ParticleSystem.MinMaxCurve(0.5f, 0.9f);
            main.maxParticles = 120;
            var em = ps.emission;
            em.rateOverTime = 8f;
            var shape = ps.shape;
            shape.shapeType = ParticleSystemShapeType.Cone;
            shape.angle = 18f;
            shape.radius = 0.25f;
            shape.rotation = new Vector3(-90f, 0f, 0f);   // cone points up
            var size = ps.sizeOverLifetime;
            size.enabled = true;
            size.size = new ParticleSystem.MinMaxCurve(1f, AnimationCurve.Linear(0f, 0.6f, 1f, 2.2f));
            return ps;
        }
    }
}
