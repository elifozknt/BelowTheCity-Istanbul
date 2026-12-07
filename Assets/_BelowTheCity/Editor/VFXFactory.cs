using UnityEngine;
using UnityEngine.Rendering;

namespace BelowTheCity.EditorTools
{
    /// <summary>Code-built particle effects (sparks, bursts, fireworks) using URP's default particle material.</summary>
    internal static class VFXFactory
    {
        private static Material ParticleMaterial()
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
    }
}
