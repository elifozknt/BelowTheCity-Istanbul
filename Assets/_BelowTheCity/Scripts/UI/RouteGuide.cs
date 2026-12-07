using System.Collections.Generic;
using UnityEngine;

namespace BelowTheCity.UI
{
    public enum TurnDirection { Straight, Left, Right, UTurn, Arrive }

    public readonly struct RouteInstruction
    {
        public readonly TurnDirection Turn;
        public readonly float DistanceToTurn;
        public readonly float DistanceToGoal;
        public RouteInstruction(TurnDirection turn, float toTurn, float toGoal) { Turn = turn; DistanceToTurn = toTurn; DistanceToGoal = toGoal; }

        public string ToTurkish()
        {
            string Dist(float m) => m >= 1000f ? $"{m / 1000f:0.0} km" : $"{Mathf.Max(5f, Mathf.Round(m / 5f) * 5f):0} m";
            switch (Turn)
            {
                case TurnDirection.Arrive: return $"Hedef yakında — {Dist(DistanceToGoal)}";
                case TurnDirection.Left: return DistanceToTurn < 12f ? "Şimdi SOLA dön" : $"{Dist(DistanceToTurn)} sonra SOLA dön";
                case TurnDirection.Right: return DistanceToTurn < 12f ? "Şimdi SAĞA dön" : $"{Dist(DistanceToTurn)} sonra SAĞA dön";
                case TurnDirection.UTurn: return "Geri dön";
                default: return $"Düz devam et — hedef {Dist(DistanceToGoal)}";
            }
        }
    }

    /// <summary>
    /// Turn-by-turn directions from a NavMesh path (pure, unit-tested): the first corner where the route bends
    /// by more than <c>turnAngle</c> degrees becomes the next instruction.
    /// </summary>
    public static class RouteGuide
    {
        public static RouteInstruction Next(IReadOnlyList<Vector3> corners, Vector3 heading, float turnAngle = 35f, float arriveDistance = 25f)
        {
            if (corners == null || corners.Count < 2) return new RouteInstruction(TurnDirection.Straight, 0f, 0f);
            float total = 0f;
            for (int i = 1; i < corners.Count; i++) total += Flat(corners[i] - corners[i - 1]).magnitude;
            if (total <= arriveDistance) return new RouteInstruction(TurnDirection.Arrive, total, total);

            // first leg against the current heading: wrong way?
            Vector3 firstLeg = Flat(corners[1] - corners[0]);
            Vector3 h = Flat(heading);
            if (h.sqrMagnitude > 0.01f && firstLeg.sqrMagnitude > 1f && Vector3.Angle(h, firstLeg) > 150f)
                return new RouteInstruction(TurnDirection.UTurn, 0f, total);

            float travelled = 0f;
            for (int i = 1; i < corners.Count - 1; i++)
            {
                Vector3 inDir = Flat(corners[i] - corners[i - 1]);
                Vector3 outDir = Flat(corners[i + 1] - corners[i]);
                travelled += inDir.magnitude;
                if (inDir.sqrMagnitude < 0.01f || outDir.sqrMagnitude < 0.01f) continue;
                float signed = Vector3.SignedAngle(inDir, outDir, Vector3.up);
                if (Mathf.Abs(signed) < turnAngle) continue;
                return new RouteInstruction(signed > 0f ? TurnDirection.Right : TurnDirection.Left, travelled, total);
            }
            return new RouteInstruction(TurnDirection.Straight, total, total);
        }

        private static Vector3 Flat(Vector3 v) => new Vector3(v.x, 0f, v.z);
    }
}
