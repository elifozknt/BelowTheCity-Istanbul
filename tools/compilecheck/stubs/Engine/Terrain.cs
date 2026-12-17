using UnityEngine.Rendering;
namespace UnityEngine
{
    public sealed class TerrainLayer : Object
    {
        public Texture2D diffuseTexture { get; set; }
        public Texture2D normalMapTexture { get; set; }
        public Vector2 tileSize { get; set; }
    }
    public sealed class TerrainData : Object
    {
        public int alphamapLayers => 0; public int alphamapWidth => 0; public int alphamapHeight => 0;
        public float[,,] GetAlphamaps(int x, int y, int w, int h) => new float[0,0,0];
        public int heightmapResolution { get; set; }
        public Vector3 size { get; set; }
        public int alphamapResolution { get; set; }
        public TerrainLayer[] terrainLayers { get; set; }
        public void SetHeights(int xBase, int yBase, float[,] heights) { }
        public void SetAlphamaps(int x, int y, float[,,] map) { }
    }
    public sealed class Terrain : Behaviour
    {
        public static Terrain activeTerrain => null;
        public static GameObject CreateTerrainGameObject(TerrainData assignTerrain) => null;
        public Material materialTemplate { get; set; }
        public float heightmapPixelError { get; set; }
        public float basemapDistance { get; set; }
        public bool drawInstanced { get; set; }
        public ShadowCastingMode shadowCastingMode { get; set; }
        public TerrainData terrainData { get; set; }
    }
}
