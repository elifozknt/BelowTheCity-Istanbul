using System;
using System.Collections.Generic;

namespace UnityEngine
{
    // ------------------------------------------------------------------ audio
    public enum AudioRolloffMode { Logarithmic, Linear, Custom }
    public enum AudioVelocityUpdateMode { Auto, Fixed, Dynamic }
    public sealed class AudioClip : Object
    {
        public float length => 1f; public int samples => 0; public int channels => 1; public int frequency => 44100;
        public static AudioClip Create(string name, int lengthSamples, int channels, int frequency, bool stream) => new AudioClip();
        public bool SetData(float[] data, int offset) => true;
        public bool GetData(float[] data, int offset) => true;
        public AudioDataLoadState loadState => AudioDataLoadState.Loaded;
    }
    public enum AudioDataLoadState { Unloaded, Loading, Loaded, Failed }
    public class AudioSource : Behaviour
    {
        public AudioClip clip { get; set; }
        public float volume { get; set; }
        public float pitch { get; set; }
        public bool loop { get; set; }
        public bool playOnAwake { get; set; }
        public bool mute { get; set; }
        public float spatialBlend { get; set; }
        public float minDistance { get; set; }
        public float maxDistance { get; set; }
        public float dopplerLevel { get; set; }
        public float spread { get; set; }
        public int priority { get; set; }
        public float time { get; set; }
        public bool isPlaying => false;
        public bool ignoreListenerPause { get; set; }
        public bool ignoreListenerVolume { get; set; }
        public AudioRolloffMode rolloffMode { get; set; }
        public Audio.AudioMixerGroup outputAudioMixerGroup { get; set; }
        public AudioVelocityUpdateMode velocityUpdateMode { get; set; }
        public float reverbZoneMix { get; set; }
        public void Play() { }
        public void Play(ulong delay) { }
        public void PlayDelayed(float d) { }
        public void PlayScheduled(double t) { }
        public void PlayOneShot(AudioClip c) { }
        public void PlayOneShot(AudioClip c, float v) { }
        public void Stop() { }
        public void Pause() { }
        public void UnPause() { }
        public void SetCustomCurve(AudioSourceCurveType t, AnimationCurve c) { }
        public static void PlayClipAtPoint(AudioClip c, Vector3 p) { }
        public static void PlayClipAtPoint(AudioClip c, Vector3 p, float v) { }
    }
    public enum AudioSourceCurveType { CustomRolloff, SpatialBlend, ReverbZoneMix, Spread }
    public class AudioListener : Behaviour { public static float volume { get; set; } public static bool pause { get; set; } }
    public sealed class AudioReverbZone : Behaviour { public float minDistance { get; set; } public float maxDistance { get; set; } public AudioReverbPreset reverbPreset { get; set; } }
    public enum AudioReverbPreset { Off, Generic, PaddedCell, Room, Bathroom, Livingroom, Stoneroom, Auditorium, Concerthall, Cave, Arena, Hangar, CarpetedHallway, Hallway, StoneCorridor, Alley, Forest, City, Mountains, Quarry, Plain, ParkingLot, SewerPipe, Underwater, Drugged, Dizzy, Psychotic, User }
    public sealed class AudioLowPassFilter : Behaviour { public float cutoffFrequency { get; set; } }

    // ------------------------------------------------------------------ animation
    public enum AnimatorCullingMode { AlwaysAnimate, CullUpdateTransforms, CullCompletely }
    public enum AnimatorUpdateMode { Normal = 0, Fixed = 1, UnscaledTime = 2 }
    public class RuntimeAnimatorController : Object { public AnimationClip[] animationClips => new AnimationClip[0]; }
    public class AnimatorOverrideController : RuntimeAnimatorController { }
    public sealed class Avatar : Object { public bool isValid => true; public bool isHuman => true; }
    public class Motion : Object { }
    public sealed class AnimationClip : Motion { public float length => 1f; public bool isLooping => true; public float frameRate { get; set; } public bool legacy { get; set; } }
    public enum AnimatorControllerParameterType { Float = 1, Int = 3, Bool = 4, Trigger = 9 }
    public class AnimatorControllerParameter { public string name { get; set; } public AnimatorControllerParameterType type { get; set; } public int nameHash => 0; public float defaultFloat { get; set; } public bool defaultBool { get; set; } }
    public class Animator : Behaviour
    {
        public RuntimeAnimatorController runtimeAnimatorController { get; set; }
        public Avatar avatar { get; set; }
        public bool applyRootMotion { get; set; }
        public AnimatorCullingMode cullingMode { get; set; }
        public AnimatorUpdateMode updateMode { get; set; }
        public float speed { get; set; }
        public bool isHuman => true;
        public bool hasBoundPlayables => false;
        public int parameterCount => 0;
        public AnimatorControllerParameter[] parameters => new AnimatorControllerParameter[0];
        public static int StringToHash(string n) => n.GetHashCode();
        public void SetFloat(string n, float v) { }
        public void SetFloat(int n, float v) { }
        public void SetFloat(int n, float v, float damp, float dt) { }
        public void SetFloat(string n, float v, float damp, float dt) { }
        public float GetFloat(int n) => 0f;
        public float GetFloat(string n) => 0f;
        public void SetBool(string n, bool v) { }
        public void SetBool(int n, bool v) { }
        public bool GetBool(int n) => false;
        public void SetInteger(int n, int v) { }
        public void SetInteger(string n, int v) { }
        public void SetTrigger(string n) { }
        public void SetTrigger(int n) { }
        public void ResetTrigger(int n) { }
        public void ResetTrigger(string n) { }
        public void Play(string s) { }
        public void Play(int s) { }
        public void Play(int s, int layer, float t) { }
        public void CrossFade(int s, float d) { }
        public void CrossFade(string s, float d) { }
        public void CrossFadeInFixedTime(int s, float d) { }
        public void Rebind() { }
        public Transform GetBoneTransform(HumanBodyBones b) => null;
        public void SetLayerWeight(int l, float w) { }
    }
    public enum HumanBodyBones { Hips = 0, LeftUpperLeg = 1, RightUpperLeg = 2, LeftLowerLeg = 3, RightLowerLeg = 4, LeftFoot = 5, RightFoot = 6, LeftShoulder = 11, RightShoulder = 12, Spine = 7, Chest = 8, Neck = 9, Head = 10, LeftUpperArm = 13, RightUpperArm = 14, LeftLowerArm = 15, RightLowerArm = 16, LeftHand = 17, RightHand = 18, LeftToes = 19, UpperChest = 54 }

    // ------------------------------------------------------------------ particles
    public enum ParticleSystemStopBehavior { StopEmittingAndClear, StopEmitting }
    public enum ParticleSystemSimulationSpace { Local, World, Custom }
    public enum ParticleSystemShapeType { Sphere = 0, Hemisphere = 2, Cone = 4, Box = 5, Mesh = 6, ConeVolume = 7, Circle = 10, SingleSidedEdge = 12, MeshRenderer = 13, Donut = 17, Rectangle = 18 }
    public enum ParticleSystemRenderMode { Billboard, Stretch, HorizontalBillboard, VerticalBillboard, Mesh, None }
    public enum ParticleSystemScalingMode { Hierarchy, Local, Shape }
    public enum ParticleSystemCurveMode { Constant, Curve, TwoCurves, TwoConstants }
    public enum ParticleSystemGradientMode { Color, Gradient, TwoColors, TwoGradients, RandomColor }
    public sealed class ParticleSystemRenderer : Renderer
    {
        public ParticleSystemRenderMode renderMode { get; set; } public float velocityScale { get; set; } public float lengthScale { get; set; }
        public float minParticleSize { get; set; } public float maxParticleSize { get; set; } public Material trailMaterial { get; set; }
        public float cameraVelocityScale { get; set; } public Mesh mesh { get; set; } public float sortingFudge { get; set; }
    }
    public sealed class ParticleSystem : Component
    {
        public struct MinMaxCurve
        {
            public MinMaxCurve(float c) { constant = c; constantMin = c; constantMax = c; mode = ParticleSystemCurveMode.Constant; curveMultiplier = 1; curve = null; }
            public MinMaxCurve(float min, float max) { constant = max; constantMin = min; constantMax = max; mode = ParticleSystemCurveMode.TwoConstants; curveMultiplier = 1; curve = null; }
            public MinMaxCurve(float mult, AnimationCurve c) { constant = 0; constantMin = 0; constantMax = 0; mode = ParticleSystemCurveMode.Curve; curveMultiplier = mult; curve = c; }
            public float constant { get; set; } public float constantMin { get; set; } public float constantMax { get; set; }
            public ParticleSystemCurveMode mode { get; set; } public float curveMultiplier { get; set; } public AnimationCurve curve { get; set; }
            public static implicit operator MinMaxCurve(float c) => new MinMaxCurve(c);
        }
        public struct MinMaxGradient
        {
            public MinMaxGradient(Color c) { color = c; colorMin = c; colorMax = c; gradient = null; mode = ParticleSystemGradientMode.Color; }
            public MinMaxGradient(Color a, Color b) { color = a; colorMin = a; colorMax = b; gradient = null; mode = ParticleSystemGradientMode.TwoColors; }
            public MinMaxGradient(Gradient g) { color = default; colorMin = default; colorMax = default; gradient = g; mode = ParticleSystemGradientMode.Gradient; }
            public Color color { get; set; } public Color colorMin { get; set; } public Color colorMax { get; set; } public Gradient gradient { get; set; }
            public ParticleSystemGradientMode mode { get; set; }
            public static implicit operator MinMaxGradient(Color c) => new MinMaxGradient(c);
            public static implicit operator MinMaxGradient(Gradient g) => new MinMaxGradient(g);
        }
        public struct Burst
        {
            public Burst(float t, short c) { time = t; count = c; cycleCount = 1; repeatInterval = 0; probability = 1; }
            public Burst(float t, short min, short max) { time = t; count = max; cycleCount = 1; repeatInterval = 0; probability = 1; }
            public Burst(float t, MinMaxCurve c) { time = t; count = c; cycleCount = 1; repeatInterval = 0; probability = 1; }
            public Burst(float t, short min, short max, int cycles, float interval) { time = t; count = max; cycleCount = cycles; repeatInterval = interval; probability = 1; }
            public float time { get; set; } public MinMaxCurve count { get; set; } public int cycleCount { get; set; } public float repeatInterval { get; set; } public float probability { get; set; }
        }
        public struct MainModule
        {
            public float duration { get; set; } public bool loop { get; set; } public bool prewarm { get; set; } public bool playOnAwake { get; set; }
            public MinMaxCurve startLifetime { get; set; } public MinMaxCurve startSpeed { get; set; } public MinMaxCurve startSize { get; set; }
            public MinMaxCurve startRotation { get; set; } public MinMaxCurve startDelay { get; set; } public MinMaxGradient startColor { get; set; }
            public MinMaxCurve gravityModifier { get; set; } public ParticleSystemSimulationSpace simulationSpace { get; set; } public int maxParticles { get; set; }
            public ParticleSystemScalingMode scalingMode { get; set; } public float simulationSpeed { get; set; } public bool useUnscaledTime { get; set; }
            public ParticleSystemStopAction stopAction { get; set; } public ParticleSystemCullingMode cullingMode { get; set; }
        }
        public struct EmissionModule { public bool enabled { get; set; } public MinMaxCurve rateOverTime { get; set; } public MinMaxCurve rateOverDistance { get; set; } public int burstCount { get; set; } public void SetBursts(Burst[] b) { } public void SetBurst(int i, Burst b) { } }
        public struct ShapeModule { public bool enabled { get; set; } public ParticleSystemShapeType shapeType { get; set; } public float radius { get; set; } public float angle { get; set; } public Vector3 scale { get; set; } public Vector3 position { get; set; } public Vector3 rotation { get; set; } public float radiusThickness { get; set; } public float arc { get; set; } }
        public struct ColorOverLifetimeModule { public bool enabled { get; set; } public MinMaxGradient color { get; set; } }
        public struct SizeOverLifetimeModule { public bool enabled { get; set; } public MinMaxCurve size { get; set; } }
        public struct VelocityOverLifetimeModule { public bool enabled { get; set; } public MinMaxCurve x { get; set; } public MinMaxCurve y { get; set; } public MinMaxCurve z { get; set; } public ParticleSystemSimulationSpace space { get; set; } }
        public struct NoiseModule { public bool enabled { get; set; } public MinMaxCurve strength { get; set; } public float frequency { get; set; } }
        public struct TrailModule { public bool enabled { get; set; } public float ratio { get; set; } public MinMaxCurve lifetime { get; set; } public MinMaxCurve widthOverTrail { get; set; } public bool dieWithParticles { get; set; } public MinMaxGradient colorOverLifetime { get; set; } public bool inheritParticleColor { get; set; } }
        public struct SubEmittersModule { public bool enabled { get; set; } public void AddSubEmitter(ParticleSystem s, ParticleSystemSubEmitterType t, ParticleSystemSubEmitterProperties p) { } }
        public struct CollisionModule { public bool enabled { get; set; } public ParticleSystemCollisionType type { get; set; } public MinMaxCurve bounce { get; set; } public MinMaxCurve dampen { get; set; } public MinMaxCurve lifetimeLoss { get; set; } }
        public struct LimitVelocityOverLifetimeModule { public bool enabled { get; set; } public MinMaxCurve limit { get; set; } public float dampen { get; set; } }
        public struct ForceOverLifetimeModule { public bool enabled { get; set; } public MinMaxCurve x { get; set; } public MinMaxCurve y { get; set; } public MinMaxCurve z { get; set; } }
        public MainModule main => default;
        public EmissionModule emission => default;
        public ShapeModule shape => default;
        public ColorOverLifetimeModule colorOverLifetime => default;
        public SizeOverLifetimeModule sizeOverLifetime => default;
        public VelocityOverLifetimeModule velocityOverLifetime => default;
        public NoiseModule noise => default;
        public TrailModule trails => default;
        public SubEmittersModule subEmitters => default;
        public CollisionModule collision => default;
        public LimitVelocityOverLifetimeModule limitVelocityOverLifetime => default;
        public ForceOverLifetimeModule forceOverLifetime => default;
        public bool isPlaying => false; public bool isEmitting => false; public bool isStopped => true; public int particleCount => 0;
        public void Play() { } public void Play(bool withChildren) { }
        public void Stop() { } public void Stop(bool withChildren) { } public void Stop(bool withChildren, ParticleSystemStopBehavior b) { }
        public void Pause() { } public void Clear() { } public void Clear(bool withChildren) { }
        public void Emit(int count) { }
        public void Simulate(float t) { }
    }
    public enum ParticleSystemStopAction { None, Disable, Destroy, Callback }
    public enum ParticleSystemCullingMode { Automatic, PauseAndCatchup, Pause, AlwaysSimulate }
    public enum ParticleSystemSubEmitterType { Birth, Collision, Death, Trigger, Manual }
    [Flags] public enum ParticleSystemSubEmitterProperties { InheritNothing = 0, InheritEverything = 31, InheritColor = 1, InheritSize = 2, InheritRotation = 4, InheritLifetime = 8, InheritDuration = 16 }
    public enum ParticleSystemCollisionType { Planes, World }

    public class LODGroup : Component { public void SetLODs(LOD[] l) { } public void RecalculateBounds() { } public LODFadeMode fadeMode { get; set; } }
    public struct LOD { public LOD(float h, Renderer[] r) { screenRelativeTransitionHeight = h; renderers = r; fadeTransitionWidth = 0; } public float screenRelativeTransitionHeight; public Renderer[] renderers; public float fadeTransitionWidth; }
    public enum LODFadeMode { None, CrossFade, SpeedTree }

    public sealed class OcclusionArea : Component { public Vector3 size { get; set; } public Vector3 center { get; set; } }

    // ------------------------------------------------------------------ profiling helpers
    public static class SystemInfo
    {
        public static string graphicsDeviceName => ""; public static string processorType => ""; public static int systemMemorySize => 0;
        public static int graphicsMemorySize => 0; public static string operatingSystem => ""; public static int processorCount => 4;
        public static Rendering.GraphicsDeviceType graphicsDeviceType => default;
    }
}

namespace UnityEngine.Rendering { public enum GraphicsDeviceType { Direct3D11 = 2, Vulkan = 21, Metal = 16, OpenGLCore = 17, Direct3D12 = 18 } }

namespace UnityEngine.Profiling
{
    public static class Profiler
    {
        public static void BeginSample(string n) { } public static void EndSample() { }
        public static long GetTotalAllocatedMemoryLong() => 0; public static long GetTotalReservedMemoryLong() => 0; public static long GetMonoUsedSizeLong() => 0;
    }
}

namespace Unity.Profiling
{
    public enum ProfilerCategory { Render, Scripts, Memory }
    public struct ProfilerRecorder : IDisposable
    {
        public static ProfilerRecorder StartNew(ProfilerCategory c, string n, int capacity = 1) => default;
        public long LastValue => 0; public bool Valid => false; public void Dispose() { }
    }
}

namespace UnityEngine.Audio
{
    public class AudioMixer : Object
    {
        public bool SetFloat(string n, float v) => true;
        public bool GetFloat(string n, out float v) { v = 0; return true; }
        public bool ClearFloat(string n) => true;
        public AudioMixerGroup[] FindMatchingGroups(string p) => new AudioMixerGroup[0];
        public AudioMixerSnapshot FindSnapshot(string n) => null;
        public AudioMixerGroup outputAudioMixerGroup { get; set; }
    }
    public class AudioMixerGroup : Object { public AudioMixer audioMixer => null; }
    public class AudioMixerSnapshot : Object { public void TransitionTo(float t) { } }
}

namespace UnityEngine.SceneManagement
{
    public struct Scene
    {
        public string name => ""; public string path => ""; public int buildIndex => 0; public bool isLoaded => true; public bool IsValid() => true;
        public GameObject[] GetRootGameObjects() => new GameObject[0]; public int rootCount => 0; public bool isDirty => false;
        public static bool operator ==(Scene a, Scene b) => true; public static bool operator !=(Scene a, Scene b) => false;
        public override bool Equals(object o) => true; public override int GetHashCode() => 0;
    }
    public enum LoadSceneMode { Single, Additive }
    public static class SceneManager
    {
        public static int sceneCount => 1;
        public static int sceneCountInBuildSettings => 1;
        public static Scene GetActiveScene() => default;
        public static bool SetActiveScene(Scene s) => true;
        public static Scene GetSceneByName(string n) => default;
        public static Scene GetSceneAt(int i) => default;
        public static void LoadScene(string n) { }
        public static void LoadScene(int i) { }
        public static void LoadScene(string n, LoadSceneMode m) { }
        public static AsyncOperation LoadSceneAsync(string n) => new AsyncOperation();
        public static AsyncOperation LoadSceneAsync(int i) => new AsyncOperation();
        public static AsyncOperation LoadSceneAsync(string n, LoadSceneMode m) => new AsyncOperation();
        public static AsyncOperation UnloadSceneAsync(string n) => new AsyncOperation();
        public static AsyncOperation UnloadSceneAsync(Scene s) => new AsyncOperation();
        public static void MoveGameObjectToScene(GameObject g, Scene s) { }
        public static event UnityEngine.Events.UnityAction<Scene, LoadSceneMode> sceneLoaded;
        public static event UnityEngine.Events.UnityAction<Scene> sceneUnloaded;
        public static event UnityEngine.Events.UnityAction<Scene, Scene> activeSceneChanged;
    }
    public static class SceneUtility { public static string GetScenePathByBuildIndex(int i) => ""; public static int GetBuildIndexByScenePath(string p) => 0; }
}

namespace UnityEngine.Events
{
    public delegate void UnityAction();
    public delegate void UnityAction<T0>(T0 a);
    public delegate void UnityAction<T0, T1>(T0 a, T1 b);
    public delegate void UnityAction<T0, T1, T2>(T0 a, T1 b, T2 c);
    [Serializable] public abstract class UnityEventBase { public void RemoveAllListeners() { } public int GetPersistentEventCount() => 0; }
    [Serializable] public class UnityEvent : UnityEventBase { public void AddListener(UnityAction a) { } public void RemoveListener(UnityAction a) { } public void Invoke() { } }
    [Serializable] public class UnityEvent<T0> : UnityEventBase { public void AddListener(UnityAction<T0> a) { } public void RemoveListener(UnityAction<T0> a) { } public void Invoke(T0 a) { } }
    [Serializable] public class UnityEvent<T0, T1> : UnityEventBase { public void AddListener(UnityAction<T0, T1> a) { } public void RemoveListener(UnityAction<T0, T1> a) { } public void Invoke(T0 a, T1 b) { } }
}

namespace UnityEngine.AI
{
    public enum ObstacleAvoidanceType { NoObstacleAvoidance, LowQualityObstacleAvoidance, MedQualityObstacleAvoidance, GoodQualityObstacleAvoidance, HighQualityObstacleAvoidance }
    public enum NavMeshPathStatus { PathComplete, PathPartial, PathInvalid }
    public sealed class NavMeshPath
    {
        public Vector3[] corners => new Vector3[0];
        public int GetCornersNonAlloc(Vector3[] r) => 0;
        public NavMeshPathStatus status => NavMeshPathStatus.PathComplete;
        public void ClearCorners() { }
    }
    public struct NavMeshHit { public Vector3 position { get; set; } public Vector3 normal { get; set; } public float distance { get; set; } public int mask { get; set; } public bool hit { get; set; } }
    public struct NavMeshQueryFilter { public int areaMask { get; set; } public int agentTypeID { get; set; } public void SetAreaCost(int areaIndex, float cost) { } public float GetAreaCost(int areaIndex) => 1f; }
    public struct NavMeshTriangulation { public Vector3[] vertices; public int[] indices; public int[] areas; }
    public sealed class NavMeshData : Object { public Bounds sourceBounds => default; public Vector3 position { get; set; } public Quaternion rotation { get; set; } }
    public struct NavMeshDataInstance { public bool valid => true; public void Remove() { } public Object owner { get; set; } }
    public struct NavMeshBuildSettings { public int agentTypeID { get; set; } public float agentRadius { get; set; } public float agentHeight { get; set; } public float agentSlope { get; set; } public float agentClimb { get; set; } }
    public static class NavMesh
    {
        public const int AllAreas = -1;
        public static bool SamplePosition(Vector3 p, out NavMeshHit h, float max, int mask) { h = default; return false; }
        public static bool SamplePosition(Vector3 p, out NavMeshHit h, float max, NavMeshQueryFilter f) { h = default; return false; }
        public static bool CalculatePath(Vector3 a, Vector3 b, int mask, NavMeshPath p) => false;
        public static bool CalculatePath(Vector3 a, Vector3 b, NavMeshQueryFilter f, NavMeshPath p) => false;
        public static bool Raycast(Vector3 a, Vector3 b, out NavMeshHit h, int mask) { h = default; return false; }
        public static bool FindClosestEdge(Vector3 p, out NavMeshHit h, int mask) { h = default; return false; }
        public static NavMeshTriangulation CalculateTriangulation() => default;
        public static NavMeshDataInstance AddNavMeshData(NavMeshData d) => default;
        public static void RemoveAllNavMeshData() { }
        public static NavMeshBuildSettings GetSettingsByID(int id) => default;
        public static int GetAreaFromName(string n) => 0;
        public static float avoidancePredictionTime { get; set; }
        public static int pathfindingIterationsPerFrame { get; set; }
    }
    public class NavMeshAgent : Behaviour
    {
        public void SetAreaCost(int areaIndex, float areaCost) { }
        public float GetAreaCost(int areaIndex) => 1f;
        public Vector3 destination { get; set; }
        public float speed { get; set; }
        public float angularSpeed { get; set; }
        public float acceleration { get; set; }
        public float stoppingDistance { get; set; }
        public float radius { get; set; }
        public float height { get; set; }
        public float baseOffset { get; set; }
        public bool autoBraking { get; set; }
        public bool autoRepath { get; set; }
        public bool autoTraverseOffMeshLink { get; set; }
        public bool updatePosition { get; set; }
        public bool updateRotation { get; set; }
        public bool updateUpAxis { get; set; }
        public bool isStopped { get; set; }
        public bool isOnNavMesh => true;
        public bool isOnOffMeshLink => false;
        public bool pathPending => false;
        public bool hasPath => false;
        public NavMeshPathStatus pathStatus => NavMeshPathStatus.PathComplete;
        public float remainingDistance => 0f;
        public Vector3 velocity { get; set; }
        public Vector3 desiredVelocity => default;
        public Vector3 steeringTarget => default;
        public Vector3 nextPosition { get; set; }
        public NavMeshPath path { get; set; }
        public int areaMask { get; set; }
        public int agentTypeID { get; set; }
        public int avoidancePriority { get; set; }
        public ObstacleAvoidanceType obstacleAvoidanceType { get; set; }
        public bool SetDestination(Vector3 t) => true;
        public bool SetPath(NavMeshPath p) => true;
        public bool CalculatePath(Vector3 t, NavMeshPath p) => true;
        public void ResetPath() { }
        public bool Warp(Vector3 p) => true;
        public void Move(Vector3 o) { }
        public bool SamplePathPosition(int mask, float max, out NavMeshHit h) { h = default; return false; }
        public void CompleteOffMeshLink() { }
    }
    public enum NavMeshObstacleShape { Capsule, Box }
    public class NavMeshObstacle : Behaviour { public bool carving { get; set; } public NavMeshObstacleShape shape { get; set; } public Vector3 size { get; set; } public Vector3 center { get; set; } public float radius { get; set; } public float height { get; set; } public bool carveOnlyStationary { get; set; } public float carvingTimeToStationary { get; set; } public float carvingMoveThreshold { get; set; } }
}
namespace UnityEngine
{
    public enum AudioClipLoadType { DecompressOnLoad = 0, CompressedInMemory = 1, Streaming = 2 }
    public enum AudioCompressionFormat { PCM = 0, Vorbis = 1, ADPCM = 2, MP3 = 3 }
}
