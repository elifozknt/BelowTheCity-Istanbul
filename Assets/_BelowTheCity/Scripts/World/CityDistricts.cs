using BelowTheCity.Core;
using UnityEngine;

namespace BelowTheCity.World
{
    public enum CityDistrict { Karakoy, Galata, Taksim }

    /// <summary>PART 16: which district a place belongs to and whether its backup generator runs. Pure rules, unit-tested.</summary>
    public static class CityDistricts
    {
        public const int Count = 3;

        /// <summary>Hand-made map: Taksim in the south, Galata hill in the middle west, Karaköy along the water and east.</summary>
        public static CityDistrict Of(Vector3 p) =>
            p.z < -40f ? CityDistrict.Taksim : p.z < 14f && p.x < 10f ? CityDistrict.Galata : CityDistrict.Karakoy;

        public static string FlagOf(CityDistrict d) => "generator." + (int)d;

        public static bool IsPowered(WorldStateData data, Vector3 p) => data != null && data.HasFlag(FlagOf(Of(p)));

        public static int Running(WorldStateData data)
        {
            int n = 0;
            for (int i = 0; i < Count; i++) if (data != null && data.HasFlag(FlagOf((CityDistrict)i))) n++;
            return n;
        }

        public static string NameOf(CityDistrict d) => d == CityDistrict.Karakoy ? "Karaköy" : d == CityDistrict.Galata ? "Galata" : "Taksim";
    }
}
