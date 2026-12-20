using System;
using System.Collections.Generic;

namespace UnityEngine
{
    public class Shader : Object
    {
        public static Shader Find(string n) => null;
        public static int PropertyToID(string n) => n.GetHashCode();
        public static void SetGlobalColor(string n, Color c) { }
        public static void SetGlobalFloat(string n, float v) { }
        public static void SetGlobalFloat(int n, float v) { }
        public static void SetGlobalColor(int n, Color c) { }
        public static void SetGlobalVector(int n, Vector4 v) { }
        public bool isSupported => true;
    }

    [Flags] public enum MaterialGlobalIlluminationFlags { None = 0, RealtimeEmissive = 1, BakedEmissive = 2, EmissiveIsBlack = 4, AnyEmissive = 3 }

    public class Material : Object
    {
        public Material(Shader s) { shader = s; }
        public Material(Material m) { }
        public Shader shader { get; set; }
        public Color color { get; set; }
        public Texture mainTexture { get; set; }
        public int renderQueue { get; set; }
        public bool enableInstancing { get; set; }
        public MaterialGlobalIlluminationFlags globalIlluminationFlags { get; set; }
        public bool doubleSidedGI { get; set; }
        public string[] shaderKeywords { get; set; }
        public void SetColor(string n, Color c) { }
        public void SetColor(int n, Color c) { }
        public Color GetColor(string n) => default;
        public Color GetColor(int n) => default;
        public void SetFloat(string n, float v) { }
        public void SetFloat(int n, float v) { }
        public float GetFloat(string n) => 0f;
        public float GetFloat(int n) => 0f;
        public void SetInt(string n, int v) { }
        public void SetInteger(string n, int v) { }
        public void SetTexture(string n, Texture t) { }
        public void SetTexture(int n, Texture t) { }
        public Texture GetTexture(string n) => null;
        public void SetVector(string n, Vector4 v) { }
        public void SetVector(int n, Vector4 v) { }
        public void SetTextureScale(string n, Vector2 s) { } public Vector2 GetTextureScale(string n) => Vector2.one; public Vector2 GetTextureOffset(string n) => Vector2.zero;
        public void SetTextureOffset(string n, Vector2 s) { }
        public bool HasProperty(string n) => true;
        public bool HasProperty(int n) => true;
        public bool HasColor(string n) => true;
        public bool HasFloat(string n) => true;
        public void EnableKeyword(string k) { }
        public void DisableKeyword(string k) { }
        public bool IsKeywordEnabled(string k) => false;
        public void SetOverrideTag(string t, string v) { }
        public void SetShaderPassEnabled(string p, bool e) { }
        public void CopyPropertiesFromMaterial(Material m) { }
    }

    public sealed class MaterialPropertyBlock
    {
        public void SetColor(string n, Color c) { }
        public void SetColor(int n, Color c) { }
        public void SetFloat(string n, float v) { }
        public void SetFloat(int n, float v) { }
        public void SetVector(int n, Vector4 v) { }
        public void SetTexture(int n, Texture t) { }
        public Color GetColor(int n) => default;
        public float GetFloat(int n) => 0f;
        public void Clear() { }
        public bool isEmpty => true;
    }

    public enum MotionVectorGenerationMode { Camera, Object, ForceNoMotion }

    public class Renderer : Component
    {
        public Matrix4x4 localToWorldMatrix => default;
        public bool enabled { get; set; }
        public bool isVisible => true;
        public Material material { get; set; }
        public Material sharedMaterial { get; set; }
        public Material[] materials { get; set; }
        public Material[] sharedMaterials { get; set; }
        public Bounds bounds => default;
        public Bounds localBounds => default;
        public Rendering.ShadowCastingMode shadowCastingMode { get; set; }
        public bool receiveShadows { get; set; }
        public Rendering.LightProbeUsage lightProbeUsage { get; set; }
        public Rendering.ReflectionProbeUsage reflectionProbeUsage { get; set; }
        public MotionVectorGenerationMode motionVectorGenerationMode { get; set; }
        public bool allowOcclusionWhenDynamic { get; set; }
        public int sortingOrder { get; set; }
        public uint renderingLayerMask { get; set; }
        public bool staticShadowCaster { get; set; }
        public void SetPropertyBlock(MaterialPropertyBlock b) { }
        public void SetPropertyBlock(MaterialPropertyBlock b, int i) { }
        public void GetPropertyBlock(MaterialPropertyBlock b) { }
        public void GetPropertyBlock(MaterialPropertyBlock b, int i) { }
        public bool HasPropertyBlock() => false;
        public void GetSharedMaterials(List<Material> m) { }
    }
    public class MeshRenderer : Renderer { public Mesh additionalVertexStreams { get; set; } }
    public class SkinnedMeshRenderer : Renderer { public Mesh sharedMesh { get; set; } public Transform rootBone { get; set; } public bool updateWhenOffscreen { get; set; } public Transform[] bones { get; set; } public Bounds localBounds { get; set; } }
    public class SpriteRenderer : Renderer { public Sprite sprite { get; set; } public Color color { get; set; } }
    public enum LineAlignment { View, TransformZ }
    public enum LineTextureMode { Stretch, Tile, DistributePerSegment, RepeatPerSegment, Static }
    public class LineRenderer : Renderer
    {
        public bool useWorldSpace { get; set; }
        public int positionCount { get; set; }
        public float widthMultiplier { get; set; }
        public float startWidth { get; set; }
        public float endWidth { get; set; }
        public Color startColor { get; set; }
        public Color endColor { get; set; }
        public Gradient colorGradient { get; set; }
        public AnimationCurve widthCurve { get; set; }
        public bool loop { get; set; }
        public int numCornerVertices { get; set; }
        public int numCapVertices { get; set; }
        public LineAlignment alignment { get; set; }
        public LineTextureMode textureMode { get; set; }
        public void SetPosition(int i, Vector3 p) { }
        public Vector3 GetPosition(int i) => default;
        public void SetPositions(Vector3[] p) { }
        public int GetPositions(Vector3[] p) => 0;
    }
    public class TrailRenderer : Renderer { public float time { get; set; } public float widthMultiplier { get; set; } public bool emitting { get; set; } public void Clear() { } public Gradient colorGradient { get; set; } public float minVertexDistance { get; set; } }

    public enum MeshTopology { Triangles = 0, Quads = 2, Lines = 3, LineStrip = 4, Points = 5 }
    public struct BoneWeight { public int boneIndex0, boneIndex1, boneIndex2, boneIndex3; public float weight0, weight1, weight2, weight3; }
    public sealed class Mesh : Object
    {
        public Vector4[] tangents { get; set; } public BoneWeight[] boneWeights { get; set; } public Matrix4x4[] bindposes { get; set; }
        public int[] GetTriangles(int submesh) => new int[0];
        public bool isReadable => true;
        public Vector3[] vertices { get; set; }
        public Vector3[] normals { get; set; }
        public Vector2[] uv { get; set; }
        public Vector2[] uv2 { get; set; }
        public Color[] colors { get; set; }
        public int[] triangles { get; set; }
        public int vertexCount => 0;
        public int subMeshCount { get; set; }
        public Bounds bounds { get; set; }
        public Rendering.IndexFormat indexFormat { get; set; }
        public void SetVertices(List<Vector3> v) { }
        public void SetNormals(List<Vector3> v) { }
        public void SetUVs(int ch, List<Vector2> v) { }
        public void SetColors(List<Color> c) { }
        public void SetTriangles(List<int> t, int sub) { }
        public void SetTriangles(int[] t, int sub) { }
        public void SetIndices(int[] i, MeshTopology t, int sub) { }
        public void RecalculateNormals() { }
        public void RecalculateBounds() { }
        public void RecalculateTangents() { }
        public void Clear() { }
        public void UploadMeshData(bool noLongerReadable) { }
        public void MarkDynamic() { }
        public void Optimize() { }
    }
    public class MeshFilter : Component { public Mesh sharedMesh { get; set; } public Mesh mesh { get; set; } }

    public enum TextureWrapMode { Repeat, Clamp, Mirror, MirrorOnce }
    public enum FilterMode { Point, Bilinear, Trilinear }
    public enum TextureFormat { Alpha8 = 1, RGB24 = 3, RGBA32 = 4, ARGB32 = 5, R8 = 63 }
    public enum RenderTextureFormat { ARGB32 = 0, Depth = 1, ARGBHalf = 2, Default = 7, DefaultHDR = 9, R8 = 16 }
    public enum RenderTextureReadWrite { Default, Linear, sRGB }
    public class Texture : Object
    {
        public int width { get; set; } public int height { get; set; }
        public TextureWrapMode wrapMode { get; set; } public FilterMode filterMode { get; set; } public int anisoLevel { get; set; }
    }
    public sealed class Texture2D : Texture
    {
        public Texture2D(int w, int h) { } public Texture2D(int w, int h, TextureFormat f, bool mip) { }
        public Texture2D(int w, int h, TextureFormat f, bool mip, bool linear) { }
        public void SetPixel(int x, int y, Color c) { } public void SetPixels(Color[] c) { } public void SetPixels32(Color32[] c) { }
        public void Apply() { } public void Apply(bool mip) { } public void Apply(bool mip, bool noLongerReadable) { } public Color GetPixel(int x, int y) => default;
        public byte[] EncodeToPNG() => new byte[0];
        public bool LoadImage(byte[] data) => true; public Color32[] GetPixels32() => new Color32[0];
        public static Texture2D whiteTexture => null; public static Texture2D blackTexture => null;
    }
    public class RenderTexture : Texture
    {
        public RenderTexture(int w, int h, int depth) { } public RenderTexture(int w, int h, int depth, RenderTextureFormat f) { }
        public bool Create() => true; public void Release() { } public bool IsCreated() => true;
        public int antiAliasing { get; set; } public bool useMipMap { get; set; } public int depth { get; set; }
        public static RenderTexture active { get; set; }
    }
    public sealed class Cubemap : Texture { }
    public sealed class Sprite : Object
    {
        public static Sprite Create(Texture2D t, Rect r, Vector2 p) => null;
        public static Sprite Create(Texture2D t, Rect r, Vector2 p, float ppu) => null;
        public static Sprite Create(Texture2D t, Rect r, Vector2 p, float ppu, uint extrude, SpriteMeshType m, Vector4 border) => null;
        public Rect rect => default; public Texture2D texture => null; public Vector4 border => default;
    }
    public enum SpriteMeshType { FullRect, Tight }

    public enum LightType { Spot = 0, Directional = 1, Point = 2, Rectangle = 3, Disc = 4 }
    public enum LightShadows { None, Hard, Soft }
    public enum LightmapBakeType { Realtime = 4, Baked = 2, Mixed = 1 }
    public enum LightRenderMode { Auto, ForcePixel, ForceVertex }
    public class Light : Behaviour
    {
        public LightType type { get; set; }
        public Color color { get; set; }
        public float intensity { get; set; }
        public float range { get; set; }
        public float spotAngle { get; set; }
        public float innerSpotAngle { get; set; }
        public LightShadows shadows { get; set; }
        public float shadowStrength { get; set; }
        public float shadowBias { get; set; }
        public float shadowNormalBias { get; set; }
        public float bounceIntensity { get; set; }
        public float colorTemperature { get; set; }
        public bool useColorTemperature { get; set; }
        public LightmapBakeType lightmapBakeType { get; set; }
        public LightRenderMode renderMode { get; set; }
        public int cullingMask { get; set; }
        public Texture cookie { get; set; }
        public Flare flare { get; set; }
    }
    public sealed class Flare : Object { }
    public class LightProbeGroup : Behaviour { public Vector3[] probePositions { get; set; } }
    public sealed class LightProbes : Object { public static void Tetrahedralize() { } }


    public enum ReflectionProbeRefreshMode { OnAwake, EveryFrame, ViaScripting }
    public sealed class ReflectionProbe : Behaviour
    {
        public UnityEngine.Rendering.ReflectionProbeMode mode { get; set; } public Vector3 size { get; set; } public Vector3 center { get; set; }
        public bool boxProjection { get; set; } public int resolution { get; set; } public float intensity { get; set; }
        public ReflectionProbeRefreshMode refreshMode { get; set; } public float blendDistance { get; set; } public int importance { get; set; }
        public int RenderProbe() => 0;
    }

    public enum CameraClearFlags { Skybox = 1, Color = 2, SolidColor = 2, Depth = 3, Nothing = 4 }
    public enum DepthTextureMode { None = 0, Depth = 1, DepthNormals = 2 }
    public class Camera : Behaviour
    {
        public static Camera main => null;
        public static Camera current => null;
        public float fieldOfView { get; set; }
        public float nearClipPlane { get; set; }
        public float farClipPlane { get; set; }
        public bool orthographic { get; set; }
        public float orthographicSize { get; set; }
        public float aspect { get; set; }
        public CameraClearFlags clearFlags { get; set; }
        public Color backgroundColor { get; set; }
        public int cullingMask { get; set; }
        public float depth { get; set; }
        public RenderTexture targetTexture { get; set; }
        public Rect rect { get; set; }
        public int pixelWidth => 0; public int pixelHeight => 0;
        public bool allowHDR { get; set; }
        public bool allowMSAA { get; set; }
        public bool useOcclusionCulling { get; set; }
        public float[] layerCullDistances { get; set; }
        public bool layerCullSpherical { get; set; }
        public DepthTextureMode depthTextureMode { get; set; }
        public Vector3 WorldToScreenPoint(Vector3 p) => p;
        public Vector3 WorldToViewportPoint(Vector3 p) => p;
        public Vector3 ScreenToWorldPoint(Vector3 p) => p;
        public Vector3 ViewportToWorldPoint(Vector3 p) => p;
        public Ray ScreenPointToRay(Vector3 p) => default;
        public Ray ViewportPointToRay(Vector3 p) => default;
        public void Render() { }
        public static Camera[] allCameras => new Camera[0];
    }

    public sealed class Skybox : Behaviour { public Material material { get; set; } }

    public static class RenderSettings
    {
        public static bool fog { get; set; }
        public static FogMode fogMode { get; set; }
        public static Color fogColor { get; set; }
        public static float fogDensity { get; set; }
        public static float fogStartDistance { get; set; }
        public static float fogEndDistance { get; set; }
        public static Rendering.AmbientMode ambientMode { get; set; }
        public static Color ambientLight { get; set; }
        public static Color ambientSkyColor { get; set; }
        public static Color ambientEquatorColor { get; set; }
        public static Color ambientGroundColor { get; set; }
        public static float ambientIntensity { get; set; }
        public static Material skybox { get; set; }
        public static Light sun { get; set; }
        public static float reflectionIntensity { get; set; }
        public static Rendering.DefaultReflectionMode defaultReflectionMode { get; set; }
        public static int defaultReflectionResolution { get; set; }
        public static Color subtractiveShadowColor { get; set; }
    }
    public enum FogMode { Linear = 1, Exponential = 2, ExponentialSquared = 3 }

    public static class Gizmos
    {
        public static Color color { get; set; }
        public static Matrix4x4 matrix { get; set; }
        public static void DrawLine(Vector3 a, Vector3 b) { }
        public static void DrawRay(Vector3 a, Vector3 d) { }
        public static void DrawWireSphere(Vector3 c, float r) { }
        public static void DrawSphere(Vector3 c, float r) { }
        public static void DrawWireCube(Vector3 c, Vector3 s) { }
        public static void DrawCube(Vector3 c, Vector3 s) { }
        public static void DrawIcon(Vector3 c, string n) { }
        public static void DrawIcon(Vector3 c, string n, bool allowScaling) { }
        public static void DrawFrustum(Vector3 c, float fov, float max, float min, float aspect) { }
    }

    public class GUIStyle { public GUIStyle() { } public GUIStyle(GUIStyle o) { } public int fontSize { get; set; } public FontStyle fontStyle { get; set; } public GUIStyleState normal { get; set; } = new GUIStyleState(); public TextAnchor alignment { get; set; } public bool richText { get; set; } }
    public class GUIStyleState { public Color textColor { get; set; } public Texture2D background { get; set; } }
    public class GUIContent { public GUIContent() { } public GUIContent(string t) { } }
    public static class GUI
    {
        public static Color color { get; set; } public static Color contentColor { get; set; } public static Color backgroundColor { get; set; }
        public static int depth { get; set; } public static GUISkin skin => null;
        public static void Label(Rect r, string t) { } public static void Label(Rect r, string t, GUIStyle s) { }
        public static void Box(Rect r, string t) { } public static void DrawTexture(Rect r, Texture t) { }
        public static bool Button(Rect r, string t) => false;
    }
    public sealed class GUISkin : Object { public GUIStyle label => null; public GUIStyle box => null; }
    public static class GUILayout { public static void Label(string t, params GUILayoutOption[] o) { } public static bool Button(string t, params GUILayoutOption[] o) => false; public static void Space(float p) { } public static GUILayoutOption Width(float w) => null; public static GUILayoutOption Height(float w) => null; public static void BeginHorizontal(params GUILayoutOption[] o) { } public static void EndHorizontal() { } public static void BeginVertical(params GUILayoutOption[] o) { } public static void EndVertical() { } public static void FlexibleSpace() { } }
    public sealed class GUILayoutOption { }
    public enum FontStyle { Normal, Bold, Italic, BoldAndItalic }
    public enum TextAnchor { UpperLeft, UpperCenter, UpperRight, MiddleLeft, MiddleCenter, MiddleRight, LowerLeft, LowerCenter, LowerRight }
    public class Font : Object { }

    public sealed class LightingSettings : Object
    {
        public bool bakedGI { get; set; } public bool realtimeGI { get; set; }
        public Lightmapper lightmapper { get; set; } public MixedLightingMode mixedBakeMode { get; set; }
        public float lightmapResolution { get; set; } public int lightmapMaxSize { get; set; } public float indirectScale { get; set; }
        public int directSampleCount { get; set; } public int indirectSampleCount { get; set; } public int environmentSampleCount { get; set; }
        public int maxBounces { get; set; } public bool ao { get; set; } public float aoMaxDistance { get; set; } public float lightmapPadding { get; set; }
        public bool compressLightmaps { get; set; } public FilterMode lightmapFilterMode { get; set; } public bool autoGenerate { get; set; }
        public enum Lightmapper { Enlighten = 0, ProgressiveCPU = 1, ProgressiveGPU = 2 }
    }
    public enum MixedLightingMode { IndirectOnly = 0, Shadowmask = 2, Subtractive = 1 }
}

namespace UnityEngine.Rendering
{
    public enum ReflectionProbeMode { Baked, Realtime, Custom }
    public enum ShadowCastingMode { Off, On, TwoSided, ShadowsOnly }
    public enum LightProbeUsage { Off = 0, BlendProbes = 1, UseProxyVolume = 2, CustomProvided = 4 }
    public enum ReflectionProbeUsage { Off, BlendProbes, BlendProbesAndSkybox, Simple }
    public enum AmbientMode { Skybox = 0, Trilight = 1, Flat = 3, Custom = 4 }
    public enum DefaultReflectionMode { Skybox, Custom }
    public enum IndexFormat { UInt16, UInt32 }
    public abstract class RenderPipelineAsset : ScriptableObject { public virtual Material defaultTerrainMaterial => null; public virtual Material defaultParticleMaterial => null; public virtual Material defaultMaterial => null; public virtual Material defaultUIMaterial => null; }
    public static class GraphicsSettings
    {
        public static RenderPipelineAsset currentRenderPipeline => null;
        public static RenderPipelineAsset defaultRenderPipeline { get; set; }
    }
    public struct ScriptableRenderContext { }
    public static class RenderPipelineManager
    {
        public static event Action<ScriptableRenderContext, Camera> beginCameraRendering;
        public static event Action<ScriptableRenderContext, Camera> endCameraRendering;
    }
    public class OnDemandRendering { public static int renderFrameInterval { get; set; } }
}
namespace UnityEngine.Rendering
{
    public enum CullMode { Off = 0, Front = 1, Back = 2 }
    public enum BlendMode { Zero = 0, One = 1, DstColor = 2, SrcColor = 3, OneMinusDstColor = 4, SrcAlpha = 5, OneMinusSrcColor = 6, DstAlpha = 7, OneMinusDstAlpha = 8, SrcAlphaSaturate = 9, OneMinusSrcAlpha = 10 }
    public enum RenderQueue { Background = 1000, Geometry = 2000, AlphaTest = 2450, GeometryLast = 2500, Transparent = 3000, Overlay = 4000 }
}
