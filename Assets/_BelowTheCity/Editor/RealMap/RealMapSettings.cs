using UnityEngine;

namespace BelowTheCity.EditorTools.RealMap
{
    /// <summary>
    /// PART 7 settings (Assets/_BelowTheCity/Map/RealMapSettings.asset). The OSM file is read locally by the editor.
    /// Map data © OpenStreetMap contributors (ODbL) - the credit is added to the game's credits automatically.
    /// </summary>
    public sealed class RealMapSettings : ScriptableObject
    {
        [Header("Source")]
        [Tooltip("Build BTC_Istanbul from the OSM file (off = the hand-made map of PART 1-6).")]
        public bool useRealMap = true;
        [Tooltip("Project path of the .osm / .osm.gz export.")]
        public string osmFile = "Assets/_BelowTheCity/Map/istanbul.osm";

        [Header("Placement")]
        [Tooltip("World origin (0,0,0) = Karaköy ferry pier. Latitude, longitude.")]
        public double originLat = 41.0218, originLon = 28.9763;
        [Tooltip("1 = real distances. 0.6 = every distance at 60 % (shorter drives).")]
        [Range(0.3f, 1f)] public float scale = 1f;

        [Header("Terrain")]
        [Tooltip("Hills from the shore inland (Galata ~35 m, Taksim ~75 m in reality).")]
        public bool hills = true;
        [Range(0f, 120f)] public float maxHillHeight = 70f;
        [Range(100f, 1500f)] public float hillDistance = 450f;
        [Range(1f, 4f)] public float gridCell = 2f;

        [Header("Detail (lower these if the game is slow)")]
        [Range(500, 60000)] public int maxBuildings = 30000;
        [Range(500f, 8000f)] public float buildingRadius = 5000f;
        [Range(0, 20000)] public int maxTrees = 5000;
        [Range(0, 4000)] public int maxStreetLamps = 2500;
        [Range(0, 64)] public int realLampLights = 24;
        [Range(0, 200)] public int neonSigns = 70;
        [Range(0, 80)] public int fullMosqueModels = 30;

        [Header("Water")]
        [Tooltip("Extra points that are in the sea (latitude, longitude), used if the coastline leaves gaps.")]
        public Vector2[] waterSeedsLatLon = new Vector2[0];
    }
}
