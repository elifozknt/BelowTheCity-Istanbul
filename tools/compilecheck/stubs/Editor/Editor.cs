using System;
using System.Collections.Generic;
using UnityEngine;

namespace UnityEditor
{
    public sealed class Menu { public static void SetChecked(string menuPath, bool isChecked) { } public static bool GetChecked(string menuPath) => false; }
    public sealed class MenuItem : Attribute { public MenuItem(string p) { } public MenuItem(string p, bool validate) { } public MenuItem(string p, bool validate, int priority) { } public int priority; }
    public sealed class InitializeOnLoadAttribute : Attribute { }
    public sealed class InitializeOnLoadMethodAttribute : Attribute { }
    public sealed class CustomEditor : Attribute { public CustomEditor(Type t) { } }

    public enum ImportAssetOptions { Default = 0, ForceUpdate = 1, ForceSynchronousImport = 8, ImportRecursive = 256 }
    public static class AssetDatabase
    {
        public static T LoadAssetAtPath<T>(string p) where T : UnityEngine.Object => null;
        public static UnityEngine.Object LoadAssetAtPath(string p, Type t) => null;
        public static UnityEngine.Object LoadMainAssetAtPath(string p) => null;
        public static UnityEngine.Object[] LoadAllAssetsAtPath(string p) => new UnityEngine.Object[0];
        public static void CreateAsset(UnityEngine.Object o, string p) { }
        public static void AddObjectToAsset(UnityEngine.Object o, string p) { }
        public static void AddObjectToAsset(UnityEngine.Object o, UnityEngine.Object asset) { }
        public static bool DeleteAsset(string p) => true;
        public static bool CopyAsset(string a, string b) => true;
        public static string MoveAsset(string a, string b) => "";
        public static string CreateFolder(string parent, string name) => "";
        public static bool IsValidFolder(string p) => true;
        public static void SaveAssets() { }
        public static void SaveAssetIfDirty(UnityEngine.Object o) { }
        public static void Refresh() { }
        public static void Refresh(ImportAssetOptions o) { }
        public static void ImportAsset(string p) { }
        public static void ImportAsset(string p, ImportAssetOptions o) { }
        public static string[] FindAssets(string filter) => new string[0];
        public static string[] FindAssets(string filter, string[] folders) => new string[0];
        public static string GUIDToAssetPath(string g) => "";
        public static string AssetPathToGUID(string p) => "";
        public static string GetAssetPath(UnityEngine.Object o) => "";
        public static T GetBuiltinExtraResource<T>(string p) where T : UnityEngine.Object => null;
        public static void StartAssetEditing() { }
        public static void StopAssetEditing() { }
        public static bool Contains(UnityEngine.Object o) => false;
        public static void RemoveObjectFromAsset(UnityEngine.Object o) { }
    }

    public static class EditorUtility
    {
        public static void SetDirty(UnityEngine.Object o) { }
        public static bool DisplayDialog(string t, string m, string ok) => true;
        public static bool DisplayDialog(string t, string m, string ok, string cancel) => true;
        public static int DisplayDialogComplex(string t, string m, string ok, string cancel, string alt) => 0;
        public static void DisplayProgressBar(string t, string i, float p) { }
        public static bool DisplayCancelableProgressBar(string t, string i, float p) => false;
        public static void ClearProgressBar() { }
        public static string SaveFilePanel(string t, string d, string n, string e) => "";
        public static string SaveFolderPanel(string t, string f, string d) => "";
        public static string OpenFolderPanel(string t, string f, string d) => "";
        public static void RevealInFinder(string p) { }
        public static bool IsPersistent(UnityEngine.Object o) => false;
        public static void CopySerialized(UnityEngine.Object a, UnityEngine.Object b) { }
    }

    public enum SerializedPropertyType { Generic = -1, Integer = 0, Boolean = 1, Float = 2, String = 3, Color = 4, ObjectReference = 5, LayerMask = 6, Enum = 7, Vector2 = 8, Vector3 = 9, Vector4 = 10, Rect = 11, ArraySize = 12, Character = 13, AnimationCurve = 14, Bounds = 15, Gradient = 16, Quaternion = 17 }
    public class SerializedObject : IDisposable
    {
        public SerializedObject(UnityEngine.Object o) { }
        public SerializedObject(UnityEngine.Object[] o) { }
        public UnityEngine.Object targetObject => null;
        public SerializedProperty FindProperty(string p) => null;
        public SerializedProperty GetIterator() => null;
        public bool ApplyModifiedProperties() => true;
        public bool ApplyModifiedPropertiesWithoutUndo() => true;
        public void Update() { }
        public void Dispose() { }
    }
    public class SerializedProperty
    {
        public string name => ""; public string propertyPath => ""; public SerializedPropertyType propertyType => default; public string type => "";
        public bool isArray => false; public int arraySize { get; set; }
        public int intValue { get; set; } public long longValue { get; set; } public bool boolValue { get; set; } public float floatValue { get; set; } public double doubleValue { get; set; }
        public string stringValue { get; set; } public Color colorValue { get; set; } public UnityEngine.Object objectReferenceValue { get; set; }
        public Vector2 vector2Value { get; set; } public Vector3 vector3Value { get; set; } public Vector4 vector4Value { get; set; } public Quaternion quaternionValue { get; set; }
        public int enumValueIndex { get; set; } public int enumValueFlag { get; set; } public string[] enumNames => new string[0]; public string[] enumDisplayNames => new string[0];
        public AnimationCurve animationCurveValue { get; set; } public Gradient gradientValue { get; set; } public Rect rectValue { get; set; } public Bounds boundsValue { get; set; }
        public object boxedValue { get; set; }
        public SerializedProperty GetArrayElementAtIndex(int i) => null;
        public void InsertArrayElementAtIndex(int i) { }
        public void DeleteArrayElementAtIndex(int i) { }
        public void ClearArray() { }
        public SerializedProperty FindPropertyRelative(string p) => null;
        public bool Next(bool enterChildren) => false;
        public bool NextVisible(bool enterChildren) => false;
        public SerializedProperty Copy() => this;
    }

    [Flags]
    public enum StaticEditorFlags { ContributeGI = 1, OccluderStatic = 2, BatchingStatic = 4, NavigationStatic = 8, OccludeeStatic = 16, OffMeshLinkGeneration = 32, ReflectionProbeStatic = 64 }
    public static class GameObjectUtility
    {
        public static void SetStaticEditorFlags(GameObject g, StaticEditorFlags f) { }
        public static StaticEditorFlags GetStaticEditorFlags(GameObject g) => 0;
        public static void SetParentAndAlign(GameObject child, GameObject parent) { }
        public static string GetUniqueNameForSibling(Transform p, string n) => n;
        public static int GetMonoBehavioursWithMissingScriptCount(GameObject g) => 0;
        public static int RemoveMonoBehavioursWithMissingScript(GameObject g) => 0;
    }

    public enum PrefabUnpackMode { OutermostRoot, Completely }
    public static class PrefabUtility
    {
        public static UnityEngine.Object InstantiatePrefab(UnityEngine.Object prefab) => null;
        public static UnityEngine.Object InstantiatePrefab(UnityEngine.Object prefab, Transform parent) => null;
        public static GameObject SaveAsPrefabAsset(GameObject g, string p) => null;
        public static GameObject SaveAsPrefabAsset(GameObject g, string p, out bool success) { success = true; return null; }
        public static GameObject SaveAsPrefabAssetAndConnect(GameObject g, string p, InteractionMode m) => null;
        public static GameObject LoadPrefabContents(string p) => null;
        public static void UnloadPrefabContents(GameObject g) { }
        public static void UnpackPrefabInstance(GameObject g, PrefabUnpackMode m, InteractionMode i) { }
        public static bool IsPartOfPrefabAsset(UnityEngine.Object o) => false;
        public static T GetCorrespondingObjectFromSource<T>(T o) where T : UnityEngine.Object => null;
    }
    public enum InteractionMode { AutomatedAction, UserAction }

    public static class Lightmapping
    {
        public static LightingSettings lightingSettings { get; set; }
        public static bool Bake() => true;
        public static bool BakeAsync() => true;
        public static void Cancel() { }
        public static void Clear() { }
        public static bool isRunning => false;
        public static GIWorkflowMode giWorkflowMode { get; set; }
        public static event Action bakeCompleted;
        public enum GIWorkflowMode { Iterative, OnDemand, Legacy }
    }

    public sealed class EditorBuildSettingsScene
    {
        public EditorBuildSettingsScene() { }
        public EditorBuildSettingsScene(string path, bool enabled) { this.path = path; this.enabled = enabled; }
        public string path { get; set; } public bool enabled { get; set; } public GUID guid { get; set; }
    }
    public struct GUID { }
    public static class EditorBuildSettings { public static EditorBuildSettingsScene[] scenes { get; set; } = new EditorBuildSettingsScene[0]; }

    public enum BuildTarget { StandaloneOSX = 2, StandaloneWindows = 5, StandaloneWindows64 = 19, StandaloneLinux64 = 24, WebGL = 20, NoTarget = -2 }
    public enum BuildTargetGroup { Unknown = 0, Standalone = 1 }
    [Flags] public enum BuildOptions { None = 0, Development = 1, AutoRunPlayer = 4, ShowBuiltPlayer = 8, AllowDebugging = 512, ConnectWithProfiler = 256, StrictMode = 2097152, DetailedBuildReport = 1 << 28, CleanBuildCache = 1 << 30 }
    public struct BuildPlayerOptions
    {
        public string[] scenes { get; set; } public string locationPathName { get; set; } public BuildTarget target { get; set; }
        public BuildTargetGroup targetGroup { get; set; } public BuildOptions options { get; set; } public string[] extraScriptingDefines { get; set; }
    }
    public static class BuildPipeline
    {
        public static Build.Reporting.BuildReport BuildPlayer(BuildPlayerOptions o) => null;
        public static Build.Reporting.BuildReport BuildPlayer(EditorBuildSettingsScene[] s, string p, BuildTarget t, BuildOptions o) => null;
        public static bool isBuildingPlayer => false;
        public static bool IsBuildTargetSupported(BuildTargetGroup g, BuildTarget t) => true;
    }
    public static class EditorUserBuildSettings
    {
        public static BuildTarget activeBuildTarget => BuildTarget.StandaloneWindows64;
        public static bool development { get; set; }
        public static bool SwitchActiveBuildTarget(BuildTargetGroup g, BuildTarget t) => true;
    }

    public enum ScriptingImplementation { Mono2x = 0, IL2CPP = 1 }
    public enum ApiCompatibilityLevel { NET_Standard = 6, NET_Unity_4_8 = 3 }
    public static class PlayerSettings
    {
        public static string productName { get; set; }
        public static string companyName { get; set; }
        public static string bundleVersion { get; set; }
        public static UnityEngine.FullScreenMode fullScreenMode { get; set; }
        public static int defaultScreenWidth { get; set; }
        public static int defaultScreenHeight { get; set; }
        public static bool runInBackground { get; set; }
        public static bool resizableWindow { get; set; }
        public static bool visibleInBackground { get; set; }
        public static bool usePlayerLog { get; set; }
        public static ColorSpace colorSpace { get; set; }
        public static bool gpuSkinning { get; set; }
        public static bool stripUnusedMeshComponents { get; set; }
        public static Texture2D[] GetIcons(UnityEditor.Build.NamedBuildTarget t, IconKind k) => new Texture2D[0];
        public static void SetIcons(UnityEditor.Build.NamedBuildTarget t, Texture2D[] i, IconKind k) { }
        public static void SetScriptingBackend(UnityEditor.Build.NamedBuildTarget t, ScriptingImplementation s) { }
        public static ScriptingImplementation GetScriptingBackend(UnityEditor.Build.NamedBuildTarget t) => default;
        public static void SetApiCompatibilityLevel(UnityEditor.Build.NamedBuildTarget t, ApiCompatibilityLevel l) { }
        public static void SetManagedStrippingLevel(UnityEditor.Build.NamedBuildTarget t, ManagedStrippingLevel l) { }
        public static string GetScriptingDefineSymbols(UnityEditor.Build.NamedBuildTarget t) => "";
        public static void SetScriptingDefineSymbols(UnityEditor.Build.NamedBuildTarget t, string d) { }
        public static bool SplashScreen_show { get; set; }
        public static class SplashScreen { public static bool show { get; set; } public static bool showUnityLogo { get; set; } }
    }
    public enum ManagedStrippingLevel { Disabled, Low, Medium, High, Minimal }
    public enum IconKind { Any = -1, Application = 0 }
    public enum ColorSpace { Uninitialized = -1, Gamma = 0, Linear = 1 }

    public static class EditorApplication
    {
        public static bool isPlaying { get; set; }
        public static bool isCompiling => false;
        public static bool isUpdating => false;
        public static void Exit(int code) { }
        public static event Action quitting;
        public static Action update;
        public static Action delayCall;
        public static void ExecuteMenuItem(string p) { }
        public static string applicationContentsPath => "";
        public static event Action<PlayModeStateChange> playModeStateChanged;
    }
    public enum PlayModeStateChange { EnteredEditMode, ExitingEditMode, EnteredPlayMode, ExitingPlayMode }
    public static class EditorPrefs { public static bool GetBool(string k, bool d = false) => d; public static void SetBool(string k, bool v) { } public static string GetString(string k, string d = "") => d; public static void SetString(string k, string v) { } }
    public static class Undo { public static void RecordObject(UnityEngine.Object o, string n) { } public static void RegisterCreatedObjectUndo(UnityEngine.Object o, string n) { } }
    public static class Selection { public static GameObject activeGameObject { get; set; } public static UnityEngine.Object activeObject { get; set; } public static UnityEngine.Object[] objects { get; set; } }
    public class Editor : ScriptableObject { public UnityEngine.Object target => null; public SerializedObject serializedObject => null; public virtual void OnInspectorGUI() { } public bool DrawDefaultInspector() => true; }
    public class EditorWindow : ScriptableObject { public static T GetWindow<T>() where T : EditorWindow => null; public void Show() { } public void Close() { } public void Repaint() { } public GUIContent titleContent { get; set; } }

    public static class Handles
    {
        public static Color color { get; set; }
        public static void Label(Vector3 p, string t) { }
        public static void Label(Vector3 p, string t, GUIStyle s) { }
        public static void DrawWireDisc(Vector3 c, Vector3 n, float r) { }
        public static void DrawWireArc(Vector3 c, Vector3 n, Vector3 from, float angle, float r) { }
        public static void DrawSolidArc(Vector3 c, Vector3 n, Vector3 from, float angle, float r) { }
        public static void DrawLine(Vector3 a, Vector3 b) { }
        public static void DrawDottedLine(Vector3 a, Vector3 b, float s) { }
    }
    public static class ShaderUtil { }
}

namespace UnityEditor.Build
{
    public struct NamedBuildTarget
    {
        public static readonly NamedBuildTarget Standalone = default; public static readonly NamedBuildTarget Unknown = default;
        public string TargetName => ""; public static NamedBuildTarget FromBuildTargetGroup(BuildTargetGroup g) => default;
    }
    public interface IOrderedCallback { int callbackOrder { get; } }
    public interface IPreprocessBuildWithReport : IOrderedCallback { void OnPreprocessBuild(Reporting.BuildReport report); }
    public interface IPostprocessBuildWithReport : IOrderedCallback { void OnPostprocessBuild(Reporting.BuildReport report); }
    public class BuildFailedException : Exception { public BuildFailedException(string m) : base(m) { } }
}

namespace UnityEditor.Build.Reporting
{
    public enum BuildResult { Unknown, Succeeded, Failed, Cancelled }
    public struct BuildSummary
    {
        public BuildResult result => default; public ulong totalSize => 0; public TimeSpan totalTime => default; public int totalErrors => 0; public int totalWarnings => 0;
        public string outputPath => ""; public BuildTarget platform => default; public DateTime buildStartedAt => default;
    }
    public struct BuildStepMessage { public UnityEngine.LogType type => default; public string content => ""; }
    public struct BuildStep { public string name => ""; public TimeSpan duration => default; public BuildStepMessage[] messages => new BuildStepMessage[0]; public int depth => 0; }
    public struct BuildFile { public string path => ""; public string role => ""; public ulong size => 0; }
    public class BuildReport : UnityEngine.Object
    {
        public BuildSummary summary => default; public BuildStep[] steps => new BuildStep[0]; public BuildFile[] GetFiles() => new BuildFile[0];
        public PackedAssets[] packedAssets => new PackedAssets[0];
    }
    public class PackedAssets : UnityEngine.Object { }
}

namespace UnityEditor.SceneManagement
{
    using UnityEngine.SceneManagement;
    public enum NewSceneSetup { EmptyScene, DefaultGameObjects }
    public enum NewSceneMode { Single, Additive, AdditiveWithoutLoading }
    public enum OpenSceneMode { Single, Additive, AdditiveWithoutLoading }
    public static class EditorSceneManager
    {
        public static Scene NewScene(NewSceneSetup s, NewSceneMode m) => default;
        public static Scene NewScene(NewSceneSetup s) => default;
        public static Scene OpenScene(string p) => default;
        public static Scene OpenScene(string p, OpenSceneMode m) => default;
        public static bool SaveScene(Scene s) => true;
        public static bool SaveScene(Scene s, string p) => true;
        public static bool SaveScene(Scene s, string p, bool asCopy) => true;
        public static bool SaveOpenScenes() => true;
        public static bool SaveCurrentModifiedScenesIfUserWantsTo() => true;
        public static bool MarkSceneDirty(Scene s) => true;
        public static void MarkAllScenesDirty() { }
        public static Scene GetActiveScene() => default;
        public static bool CloseScene(Scene s, bool remove) => true;
    }
}

namespace UnityEditor.Animations
{
    using UnityEngine;
    public enum BlendTreeType { Simple1D, SimpleDirectional2D, FreeformDirectional2D, FreeformCartesian2D, Direct }
    public enum AnimatorConditionMode { If = 1, IfNot = 2, Greater = 3, Less = 4, Equals = 6, NotEqual = 7 }
    public enum AnimatorLayerBlendingMode { Override, Additive }
    public struct ChildMotion { public Motion motion; public float threshold; public Vector2 position; public float timeScale; public float cycleOffset; public string directBlendParameter; public bool mirror; }
    public struct ChildAnimatorState { public AnimatorState state { get; set; } public Vector3 position { get; set; } }
    public sealed class BlendTree : Motion
    {
        public BlendTreeType blendType { get; set; } public string blendParameter { get; set; } public string blendParameterY { get; set; }
        public bool useAutomaticThresholds { get; set; } public ChildMotion[] children { get; set; } public float minThreshold { get; set; } public float maxThreshold { get; set; }
        public void AddChild(Motion m) { } public void AddChild(Motion m, float threshold) { } public void AddChild(Motion m, Vector2 pos) { }
        public BlendTree CreateBlendTreeChild(float threshold) => null; public void RemoveChild(int i) { }
    }
    public class AnimatorCondition { public AnimatorConditionMode mode { get; set; } public string parameter { get; set; } public float threshold { get; set; } }
    public class AnimatorTransitionBase : Object { public AnimatorState destinationState { get; set; } public bool isExit { get; set; } public bool mute { get; set; } public bool solo { get; set; } public AnimatorCondition[] conditions { get; set; } public void AddCondition(AnimatorConditionMode m, float t, string p) { } }
    public class AnimatorStateTransition : AnimatorTransitionBase
    {
        public bool hasExitTime { get; set; } public float exitTime { get; set; } public bool hasFixedDuration { get; set; } public float duration { get; set; }
        public float offset { get; set; } public bool canTransitionToSelf { get; set; } public bool orderedInterruption { get; set; }
    }
    public sealed class AnimatorState : Object
    {
        public Motion motion { get; set; } public float speed { get; set; } public string tag { get; set; } public bool writeDefaultValues { get; set; } public bool iKOnFeet { get; set; }
        public AnimatorStateTransition[] transitions { get; set; } public int nameHash => 0;
        public AnimatorStateTransition AddTransition(AnimatorState d) => new AnimatorStateTransition();
        public AnimatorStateTransition AddTransition(AnimatorState d, bool defaultExitTime) => new AnimatorStateTransition();
        public AnimatorStateTransition AddExitTransition() => new AnimatorStateTransition();
    }
    public sealed class AnimatorStateMachine : Object
    {
        public ChildAnimatorState[] states { get; set; } = new ChildAnimatorState[0]; public AnimatorState defaultState { get; set; }
        public AnimatorStateTransition[] anyStateTransitions { get; set; }
        public AnimatorState AddState(string n) => null; public AnimatorState AddState(string n, Vector3 pos) => null;
        public AnimatorStateTransition AddAnyStateTransition(AnimatorState d) => new AnimatorStateTransition();
        public void RemoveState(AnimatorState s) { }
    }
    public class AnimatorControllerLayer { public string name { get; set; } public AnimatorStateMachine stateMachine { get; set; } public float defaultWeight { get; set; } public AnimatorLayerBlendingMode blendingMode { get; set; } public AvatarMask avatarMask { get; set; } }
    public sealed class AnimatorController : RuntimeAnimatorController
    {
        public AnimatorControllerLayer[] layers { get; set; } = new AnimatorControllerLayer[0];
        public AnimatorControllerParameter[] parameters { get; set; } = new AnimatorControllerParameter[0];
        public static AnimatorController CreateAnimatorControllerAtPath(string p) => null;
        public void AddParameter(string n, AnimatorControllerParameterType t) { }
        public void AddParameter(AnimatorControllerParameter p) { }
        public void RemoveParameter(int i) { }
        public AnimatorState AddMotion(Motion m) => null; public AnimatorState AddMotion(Motion m, int layer) => null;
        public AnimatorState CreateBlendTreeInController(string n, out BlendTree tree) { tree = null; return null; }
        public AnimatorState CreateBlendTreeInController(string n, out BlendTree tree, int layer) { tree = null; return null; }
        public void AddLayer(string n) { } public void AddLayer(AnimatorControllerLayer l) { }
    }
}

namespace UnityEngine { public sealed class AvatarMask : Object { } }
namespace UnityEditor
{
    using UnityEngine;
    public class AssetImporter : UnityEngine.Object
    {
        public static AssetImporter GetAtPath(string p) => null;
        public string assetPath => ""; public void SaveAndReimport() { } public string userData { get; set; }
        public struct SourceAssetIdentifier { public SourceAssetIdentifier(System.Type type, string name) { this.type = type; this.name = name; } public System.Type type; public string name; }
        public void AddRemap(SourceAssetIdentifier id, UnityEngine.Object o) { }
        public bool RemoveRemap(SourceAssetIdentifier id) => true;
        public System.Collections.Generic.Dictionary<SourceAssetIdentifier, UnityEngine.Object> GetExternalObjectMap() => new System.Collections.Generic.Dictionary<SourceAssetIdentifier, UnityEngine.Object>();
    }
    public enum ModelImporterAnimationType { None = 0, Legacy = 1, Generic = 2, Human = 3 }
    public enum ModelImporterAvatarSetup { NoAvatar = 0, CreateFromThisModel = 1, CopyFromOther = 2 }
    public enum ModelImporterMaterialImportMode { None = 0, ImportStandard = 1, ImportViaMaterialDescription = 2 }
    public class ModelImporterClipAnimation
    {
        public string takeName { get; set; } public string name { get; set; } public float firstFrame { get; set; } public float lastFrame { get; set; }
        public bool loopTime { get; set; } public bool loopPose { get; set; } public bool lockRootRotation { get; set; } public bool lockRootHeightY { get; set; }
        public bool lockRootPositionXZ { get; set; } public bool keepOriginalOrientation { get; set; } public bool keepOriginalPositionY { get; set; }
        public bool keepOriginalPositionXZ { get; set; } public bool heightFromFeet { get; set; } public float cycleOffset { get; set; } public bool mirror { get; set; }
    }
    public enum ModelImporterMeshCompression { Off = 0, Low = 1, Medium = 2, High = 3 }
    public enum ModelImporterNormals { Import = 0, Calculate = 1, None = 2 }
    public class ModelImporter : AssetImporter
    {
        public ModelImporterAnimationType animationType { get; set; } public ModelImporterAvatarSetup avatarSetup { get; set; }
        public string motionNodeName { get; set; } public bool importAnimation { get; set; } public bool importBlendShapes { get; set; }
        public bool importCameras { get; set; } public bool importLights { get; set; } public ModelImporterMaterialImportMode materialImportMode { get; set; }
        public float globalScale { get; set; } public bool useFileScale { get; set; } public Avatar sourceAvatar { get; set; }
        public bool isReadable { get; set; } public ModelImporterMeshCompression meshCompression { get; set; } public ModelImporterNormals importNormals { get; set; } public bool addCollider { get; set; }
        public ModelImporterClipAnimation[] defaultClipAnimations => new ModelImporterClipAnimation[0];
        public ModelImporterClipAnimation[] clipAnimations { get; set; }
    }
    public enum TextureImporterType { Default = 0, NormalMap = 1, GUI = 2, Sprite = 8, Cursor = 7, Cookie = 4, Lightmap = 6, SingleChannel = 10 }
    public enum TextureImporterCompression { Uncompressed = 0, Compressed = 1, CompressedHQ = 2, CompressedLQ = 3 }
    public sealed class TextureImporter : AssetImporter
    {
        public TextureImporterType textureType { get; set; } public TextureWrapMode wrapMode { get; set; } public int anisoLevel { get; set; }
        public bool mipmapEnabled { get; set; } public bool sRGBTexture { get; set; } public int maxTextureSize { get; set; } public bool alphaIsTransparency { get; set; }
        public TextureImporterCompression textureCompression { get; set; } public bool isReadable { get; set; } public FilterMode filterMode { get; set; }
    }
    public enum AudioSampleRateSetting { PreserveSampleRate, OptimizeSampleRate, OverrideSampleRate }
    public struct AudioImporterSampleSettings
    {
        public AudioClipLoadType loadType; public AudioSampleRateSetting sampleRateSetting; public uint sampleRateOverride;
        public AudioCompressionFormat compressionFormat; public float quality; public int conversionMode; public bool preloadAudioData;
    }
    public sealed class AudioImporter : AssetImporter
    {
        public AudioImporterSampleSettings defaultSampleSettings { get; set; } public bool forceToMono { get; set; }
        public bool loadInBackground { get; set; } public bool ambisonic { get; set; }
    }
}
