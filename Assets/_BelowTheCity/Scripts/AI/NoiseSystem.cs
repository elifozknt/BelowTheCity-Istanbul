using System;
using UnityEngine;

namespace BelowTheCity.AI
{
    public enum NoiseType { Footstep, Landing, Distraction, Vehicle, Horn, Scanner, Gunshot }

    public readonly struct NoiseEvent
    {
        public readonly Vector3 Position;
        public readonly float Radius;
        public readonly NoiseType Type;
        public readonly GameObject Source;

        public NoiseEvent(Vector3 position, float radius, NoiseType type, GameObject source)
        {
            Position = position;
            Radius = radius;
            Type = type;
            Source = source;
        }

        /// <summary>Loud, alarming sounds (civilians flee from these).</summary>
        public bool IsAlarming => Type == NoiseType.Horn || Type == NoiseType.Distraction || Type == NoiseType.Scanner || Type == NoiseType.Gunshot;
    }

    /// <summary>
    /// Sound as a gameplay mechanic: anything can emit a noise with a radius; every NPCPerception
    /// within (radius x its hearing multiplier) hears it. Sprinting, landing, thrown objects,
    /// the scanner, the horn and driving all make noise.
    /// </summary>
    public static class NoiseSystem
    {
        public static event Action<NoiseEvent> NoiseEmitted;

        public static void Emit(Vector3 position, float radius, NoiseType type, GameObject source = null)
        {
            if (radius <= 0f) return;
            NoiseEmitted?.Invoke(new NoiseEvent(position, radius, type, source));
        }

        public static bool CanHear(Vector3 listener, in NoiseEvent noise, float hearingMultiplier)
        {
            float r = noise.Radius * Mathf.Max(0f, hearingMultiplier);
            return (listener - noise.Position).sqrMagnitude <= r * r;
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics() => NoiseEmitted = null;
    }

    /// <summary>Sentinels share alarms: when one starts chasing, nearby ones come to investigate.</summary>
    public static class AlertNetwork
    {
        /// <summary>(position, radius, source)</summary>
        public static event Action<Vector3, float, GameObject> AlertRaised;

        public static void Raise(Vector3 position, float radius, GameObject source) =>
            AlertRaised?.Invoke(position, radius, source);

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics() => AlertRaised = null;
    }
}
