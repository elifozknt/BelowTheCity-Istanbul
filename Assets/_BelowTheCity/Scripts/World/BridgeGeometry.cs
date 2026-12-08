using UnityEngine;

namespace BelowTheCity.World
{
    /// <summary>
    /// PART 6: shape of the drivable Bosphorus bridge in BTC_Istanbul (shared by the scene builder and the tests).
    /// Deck: smooth ramp from the Karaköy promenade (z 30) up to 14 m, flat main span, ramp down to the Asian shore (z 720).
    /// </summary>
    public static class BridgeGeometry
    {
        public const float BridgeX = 90f;
        public const float DeckHalfWidth = 8f;          // 12 m road + 2 m walkways
        public const float RoadHalfWidth = 6f;
        public const float RampStartZ = 30f, MainStartZ = 190f, MainEndZ = 560f, RampEndZ = 720f;
        public const float DeckHeight = 14f;
        public const float TowerZA = 230f, TowerZB = 520f, TowerTop = 75f;

        /// <summary>Height of the road surface along the bridge (smooth ramps, flat main span).</summary>
        public static float DeckY(float z)
        {
            if (z <= RampStartZ) return 0.15f;
            if (z < MainStartZ) return Mathf.Lerp(0.15f, DeckHeight, Smooth((z - RampStartZ) / (MainStartZ - RampStartZ)));
            if (z <= MainEndZ) return DeckHeight;
            if (z < RampEndZ) return Mathf.Lerp(DeckHeight, 0.02f, Smooth((z - MainEndZ) / (RampEndZ - MainEndZ)));
            return 0.02f;
        }

        public static float Smooth(float t) { t = Mathf.Clamp01(t); return t * t * (3f - 2f * t); }

        /// <summary>Main cable height (parabola between the towers, straight back-stays to the deck).</summary>
        public static float CableY(float z)
        {
            const float sagY = DeckHeight + 2.5f, backA = 150f, backB = 600f;
            if (z < TowerZA) return Mathf.Lerp(DeckY(backA) + 1f, TowerTop - 1f, Mathf.InverseLerp(backA, TowerZA, z));
            if (z > TowerZB) return Mathf.Lerp(TowerTop - 1f, DeckY(backB) + 1f, Mathf.InverseLerp(TowerZB, backB, z));
            float mid = (TowerZA + TowerZB) * 0.5f, half = (TowerZB - TowerZA) * 0.5f;
            float u = (z - mid) / half;
            return sagY + (TowerTop - 1f - sagY) * u * u;
        }

    }
}
