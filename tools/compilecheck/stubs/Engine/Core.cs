// Minimal UnityEngine API surface for compile-checking BelowTheCity outside Unity.
// Signatures follow Unity 6 (6000.x). Math types are real implementations so logic tests run.
using System;
using System.Collections;
using System.Collections.Generic;

namespace UnityEngine
{
    // ------------------------------------------------------------------ attributes
    [AttributeUsage(AttributeTargets.Field)] public sealed class SerializeField : Attribute { }
    [AttributeUsage(AttributeTargets.Field)] public sealed class SerializeReference : Attribute { }
    [AttributeUsage(AttributeTargets.Field)] public sealed class HideInInspector : Attribute { }
    public class PropertyAttribute : Attribute { }
    public sealed class HeaderAttribute : PropertyAttribute { public HeaderAttribute(string h) { } }
    public sealed class TooltipAttribute : PropertyAttribute { public TooltipAttribute(string t) { } }
    public sealed class SpaceAttribute : PropertyAttribute { public SpaceAttribute() { } public SpaceAttribute(float h) { } }
    public sealed class RangeAttribute : PropertyAttribute { public RangeAttribute(float min, float max) { } }
    public sealed class MinAttribute : PropertyAttribute { public MinAttribute(float min) { } }
    public sealed class TextAreaAttribute : PropertyAttribute { public TextAreaAttribute() { } public TextAreaAttribute(int a, int b) { } }
    public sealed class MultilineAttribute : PropertyAttribute { public MultilineAttribute() { } }
    public sealed class ColorUsageAttribute : PropertyAttribute { public ColorUsageAttribute(bool showAlpha) { } public ColorUsageAttribute(bool showAlpha, bool hdr) { } }
    public sealed class CreateAssetMenuAttribute : Attribute { public string menuName { get; set; } public string fileName { get; set; } public int order { get; set; } }
    public sealed class RequireComponent : Attribute { public RequireComponent(Type a) { } public RequireComponent(Type a, Type b) { } public RequireComponent(Type a, Type b, Type c) { } }
    public sealed class DisallowMultipleComponent : Attribute { }
    public sealed class AddComponentMenu : Attribute { public AddComponentMenu(string m) { } public AddComponentMenu(string m, int order) { } }
    public sealed class DefaultExecutionOrder : Attribute { public DefaultExecutionOrder(int order) { } }
    public sealed class ExecuteAlways : Attribute { }
    public sealed class ExecuteInEditMode : Attribute { }
    public sealed class SelectionBaseAttribute : Attribute { }
    public sealed class ContextMenu : Attribute { public ContextMenu(string n) { } }
    public sealed class RuntimeInitializeOnLoadMethodAttribute : Attribute { public RuntimeInitializeOnLoadMethodAttribute() { } public RuntimeInitializeOnLoadMethodAttribute(RuntimeInitializeLoadType t) { } }
    public enum RuntimeInitializeLoadType { AfterSceneLoad, BeforeSceneLoad, AfterAssembliesLoaded, BeforeSplashScreen, SubsystemRegistration }
    public sealed class FormerlySerializedAsAttribute : Attribute { public FormerlySerializedAsAttribute(string s) { } }

    // ------------------------------------------------------------------ objects
    public enum HideFlags { None = 0, HideInHierarchy = 1, HideInInspector = 2, DontSaveInEditor = 4, NotEditable = 8, DontSaveInBuild = 16, DontUnloadUnusedAsset = 32, DontSave = 52, HideAndDontSave = 61 }
    public enum FindObjectsSortMode { None, InstanceID }
    public enum FindObjectsInactive { Exclude, Include }

    public class Object
    {
        public string name { get; set; }
        public HideFlags hideFlags { get; set; }
        public int GetInstanceID() => 0;
        public static implicit operator bool(Object o) => !ReferenceEquals(o, null);
        public static bool operator ==(Object a, Object b) => ReferenceEquals(a, b);
        public static bool operator !=(Object a, Object b) => !ReferenceEquals(a, b);
        public override bool Equals(object o) => ReferenceEquals(this, o);
        public override int GetHashCode() => 0;
        public static void Destroy(Object o) { }
        public static void Destroy(Object o, float t) { }
        public static void DestroyImmediate(Object o) { }
        public static void DestroyImmediate(Object o, bool allowDestroyingAssets) { }
        public static void DontDestroyOnLoad(Object o) { }
        public static T Instantiate<T>(T original) where T : Object => original;
        public static T Instantiate<T>(T original, Transform parent) where T : Object => original;
        public static T Instantiate<T>(T original, Transform parent, bool worldPositionStays) where T : Object => original;
        public static T Instantiate<T>(T original, Vector3 position, Quaternion rotation) where T : Object => original;
        public static T Instantiate<T>(T original, Vector3 position, Quaternion rotation, Transform parent) where T : Object => original;
        public static Object Instantiate(Object original) => original;
        public static T FindFirstObjectByType<T>() where T : Object => null;
        public static T FindFirstObjectByType<T>(FindObjectsInactive i) where T : Object => null;
        public static T FindAnyObjectByType<T>() where T : Object => null;
        public static T FindAnyObjectByType<T>(FindObjectsInactive i) where T : Object => null;
        public static T[] FindObjectsByType<T>(FindObjectsSortMode m) where T : Object => new T[0];
        public static T[] FindObjectsByType<T>(FindObjectsInactive i, FindObjectsSortMode m) where T : Object => new T[0];
        public override string ToString() => name;
    }

    public class Component : Object
    {
        public GameObject gameObject => null;
        public Transform transform => null;
        public string tag { get; set; }
        public T GetComponent<T>() => default;
        public Component GetComponent(Type t) => null;
        public bool TryGetComponent<T>(out T c) { c = default; return false; }
        public T GetComponentInChildren<T>() => default;
        public T GetComponentInChildren<T>(bool includeInactive) => default;
        public T GetComponentInParent<T>() => default;
        public T GetComponentInParent<T>(bool includeInactive) => default;
        public T[] GetComponents<T>() => new T[0];
        public void GetComponents<T>(List<T> results) { }
        public T[] GetComponentsInChildren<T>() => new T[0];
        public T[] GetComponentsInChildren<T>(bool includeInactive) => new T[0];
        public void GetComponentsInChildren<T>(bool includeInactive, List<T> results) { }
        public T[] GetComponentsInParent<T>() => new T[0];
        public bool CompareTag(string tag) => false;
        public void SendMessage(string m) { }
    }

    public class Behaviour : Component
    {
        public bool enabled { get; set; }
        public bool isActiveAndEnabled => true;
    }

    public class Coroutine { }
    public class YieldInstruction { }
    public abstract class CustomYieldInstruction : IEnumerator
    {
        public abstract bool keepWaiting { get; }
        public object Current => null;
        public bool MoveNext() => keepWaiting;
        public void Reset() { }
    }
    public sealed class WaitForSeconds : YieldInstruction { public WaitForSeconds(float s) { } }
    public sealed class WaitForSecondsRealtime : CustomYieldInstruction { public WaitForSecondsRealtime(float s) { } public override bool keepWaiting => false; public float waitTime { get; set; } }
    public sealed class WaitForEndOfFrame : YieldInstruction { }
    public sealed class WaitForFixedUpdate : YieldInstruction { }
    public sealed class WaitUntil : CustomYieldInstruction { public WaitUntil(Func<bool> p) { } public override bool keepWaiting => false; }
    public sealed class WaitWhile : CustomYieldInstruction { public WaitWhile(Func<bool> p) { } public override bool keepWaiting => false; }
    public class AsyncOperation : YieldInstruction
    {
        public bool isDone => true; public float progress => 1f; public bool allowSceneActivation { get; set; }
        public int priority { get; set; }
        public event Action<AsyncOperation> completed;
    }

    public class MonoBehaviour : Behaviour
    {
        public Coroutine StartCoroutine(IEnumerator routine) => null;
        public void StopCoroutine(Coroutine c) { }
        public void StopCoroutine(IEnumerator c) { }
        public void StopAllCoroutines() { }
        public void Invoke(string m, float t) { }
        public void CancelInvoke() { }
        public static void print(object m) { }
        public bool useGUILayout { get; set; }
        public System.Threading.CancellationToken destroyCancellationToken => default;
    }

    public class ScriptableObject : Object
    {
        public static T CreateInstance<T>() where T : ScriptableObject => (T)Activator.CreateInstance(typeof(T), true);
        public static ScriptableObject CreateInstance(Type t) => (ScriptableObject)Activator.CreateInstance(t, true);
    }

    public enum PrimitiveType { Sphere, Capsule, Cylinder, Cube, Plane, Quad }
    public enum SendMessageOptions { RequireReceiver, DontRequireReceiver }

    public sealed class GameObject : Object
    {
        public GameObject() { }
        public GameObject(string name) { this.name = name; }
        public GameObject(string name, params Type[] components) { this.name = name; }
        public Transform transform => null;
        public int layer { get; set; }
        public string tag { get; set; }
        public bool activeSelf => true;
        public bool activeInHierarchy => true;
        public bool isStatic { get; set; }
        public GameObject gameObject => this;
        public UnityEngine.SceneManagement.Scene scene => default;
        public void SetActive(bool v) { }
        public T AddComponent<T>() where T : Component => default;
        public Component AddComponent(Type t) => null;
        public T GetComponent<T>() => default;
        public Component GetComponent(Type t) => null;
        public bool TryGetComponent<T>(out T c) { c = default; return false; }
        public T GetComponentInChildren<T>() => default;
        public T GetComponentInChildren<T>(bool includeInactive) => default;
        public T GetComponentInParent<T>() => default;
        public T GetComponentInParent<T>(bool includeInactive) => default;
        public T[] GetComponents<T>() => new T[0];
        public T[] GetComponentsInChildren<T>() => new T[0];
        public T[] GetComponentsInChildren<T>(bool includeInactive) => new T[0];
        public bool CompareTag(string tag) => false;
        public static GameObject CreatePrimitive(PrimitiveType t) => new GameObject();
        public static GameObject Find(string n) => null;
        public static GameObject FindWithTag(string t) => null;
        public static GameObject FindGameObjectWithTag(string t) => null;
        public void SendMessage(string m, object v, SendMessageOptions o) { }
    }

    public enum Space { World, Self }

    public class Transform : Component, IEnumerable
    {
        public Vector3 position { get; set; }
        public Vector3 localPosition { get; set; }
        public Quaternion rotation { get; set; }
        public Quaternion localRotation { get; set; }
        public Vector3 eulerAngles { get; set; }
        public Vector3 localEulerAngles { get; set; }
        public Vector3 localScale { get; set; }
        public Vector3 lossyScale => Vector3.one;
        public Vector3 forward { get; set; }
        public Vector3 right { get; set; }
        public Vector3 up { get; set; }
        public Transform parent { get; set; }
        public Transform root => this;
        public int childCount => 0;
        public bool hasChanged { get; set; }
        public Matrix4x4 localToWorldMatrix => default;
        public Matrix4x4 worldToLocalMatrix => default;
        public void SetParent(Transform p) { }
        public void SetParent(Transform p, bool worldPositionStays) { }
        public void SetPositionAndRotation(Vector3 p, Quaternion r) { }
        public void SetLocalPositionAndRotation(Vector3 p, Quaternion r) { }
        public void GetPositionAndRotation(out Vector3 p, out Quaternion r) { p = default; r = default; }
        public Transform GetChild(int i) => null;
        public Transform Find(string n) => null;
        public void Translate(Vector3 t) { }
        public void Translate(Vector3 t, Space s) { }
        public void Rotate(Vector3 e) { }
        public void Rotate(Vector3 e, Space s) { }
        public void Rotate(float x, float y, float z) { }
        public void Rotate(Vector3 axis, float angle) { }
        public void Rotate(Vector3 axis, float angle, Space s) { }
        public void RotateAround(Vector3 p, Vector3 axis, float angle) { }
        public void LookAt(Transform t) { }
        public void LookAt(Vector3 p) { }
        public void LookAt(Vector3 p, Vector3 up) { }
        public Vector3 TransformPoint(Vector3 p) => p;
        public Vector3 TransformPoint(float x, float y, float z) => new Vector3(x, y, z);
        public Vector3 InverseTransformPoint(Vector3 p) => p;
        public Vector3 TransformDirection(Vector3 d) => d;
        public Vector3 InverseTransformDirection(Vector3 d) => d;
        public Vector3 TransformVector(Vector3 d) => d;
        public Vector3 InverseTransformVector(Vector3 d) => d;
        public bool IsChildOf(Transform p) => false;
        public void SetSiblingIndex(int i) { }
        public void SetAsFirstSibling() { }
        public void SetAsLastSibling() { }
        public int GetSiblingIndex() => 0;
        public void DetachChildren() { }
        public IEnumerator GetEnumerator() { yield break; }
    }

    public sealed class RectTransform : Transform
    {
        public Vector2 anchorMin { get; set; }
        public Vector2 anchorMax { get; set; }
        public Vector2 anchoredPosition { get; set; }
        public Vector3 anchoredPosition3D { get; set; }
        public Vector2 sizeDelta { get; set; }
        public Vector2 pivot { get; set; }
        public Vector2 offsetMin { get; set; }
        public Vector2 offsetMax { get; set; }
        public Rect rect => default;
        public void SetSizeWithCurrentAnchors(Axis axis, float size) { }
        public void GetWorldCorners(Vector3[] corners) { }
        public enum Axis { Horizontal, Vertical }
    }

    public static class Debug
    {
        public static void Log(object m) { }
        public static void Log(object m, Object ctx) { }
        public static void LogWarning(object m) { }
        public static void LogWarning(object m, Object ctx) { }
        public static void LogError(object m) { }
        public static void LogError(object m, Object ctx) { }
        public static void LogException(Exception e) { }
        public static void LogException(Exception e, Object context) { }
        public static void LogFormat(string f, params object[] a) { }
        public static void LogWarningFormat(string f, params object[] a) { }
        public static void DrawLine(Vector3 a, Vector3 b) { }
        public static void DrawLine(Vector3 a, Vector3 b, Color c) { }
        public static void DrawLine(Vector3 a, Vector3 b, Color c, float d) { }
        public static void DrawRay(Vector3 a, Vector3 d) { }
        public static void DrawRay(Vector3 a, Vector3 d, Color c) { }
        public static void DrawRay(Vector3 a, Vector3 d, Color c, float t) { }
        public static void Assert(bool c) { }
        public static void Assert(bool c, string m) { }
        public static bool isDebugBuild => true;
    }

    public static class Time
    {
        public static float time; public static float deltaTime = 0.02f; public static float unscaledDeltaTime = 0.02f;
        public static float unscaledTime; public static float fixedDeltaTime = 0.02f; public static float timeScale = 1f;
        public static float realtimeSinceStartup; public static int frameCount; public static float smoothDeltaTime = 0.02f;
        public static double timeAsDouble; public static double unscaledTimeAsDouble; public static float fixedTime;
        public static float maximumDeltaTime = 0.33f;
    }

    public static class Application
    {
        public static string persistentDataPath = System.IO.Path.GetTempPath();
        public static string dataPath = "";
        public static bool isPlaying;
        public static bool isEditor = true;
        public static bool isFocused = true;
        public static string version = "0.0";
        public static string productName = "";
        public static string companyName = "";
        public static string unityVersion = "6000.3";
        public static int targetFrameRate { get; set; }
        public static bool runInBackground { get; set; }
        public static RuntimePlatform platform => RuntimePlatform.WindowsPlayer;
        public static bool isMobilePlatform => false;
        public static void Quit() { }
        public static void Quit(int code) { }
        public static void OpenURL(string u) { }
        public static event Action quitting;
        public static event Action<bool> focusChanged;
        public static event LogCallback logMessageReceived;
        public delegate void LogCallback(string condition, string stackTrace, LogType type);
    }
    public enum LogType { Error, Assert, Warning, Log, Exception }
    public enum RuntimePlatform { OSXEditor = 0, OSXPlayer = 1, WindowsPlayer = 2, WindowsEditor = 7, LinuxPlayer = 13, LinuxEditor = 16, WebGLPlayer = 17 }

    public static class Random
    {
        private static readonly System.Random R = new System.Random(1);
        public static float value => (float)R.NextDouble();
        public static float Range(float a, float b) => a + (b - a) * value;
        public static int Range(int a, int b) => b <= a ? a : R.Next(a, b);
        public static Vector3 insideUnitSphere => new Vector3(value - 0.5f, value - 0.5f, value - 0.5f);
        public static Vector2 insideUnitCircle => new Vector2(value - 0.5f, value - 0.5f);
        public static Vector3 onUnitSphere => new Vector3(1, 0, 0);
        public static Quaternion rotation => Quaternion.identity;
        public static void InitState(int seed) { }
        public static Color ColorHSV() => Color.white;
        public static Color ColorHSV(float a, float b, float c, float d, float e, float f) => Color.white;
    }

    public static class PlayerPrefs
    {
        private static readonly Dictionary<string, object> D = new Dictionary<string, object>();
        public static void SetInt(string k, int v) => D[k] = v;
        public static int GetInt(string k, int d = 0) => D.TryGetValue(k, out var v) ? (int)v : d;
        public static void SetFloat(string k, float v) => D[k] = v;
        public static float GetFloat(string k, float d = 0f) => D.TryGetValue(k, out var v) ? (float)v : d;
        public static void SetString(string k, string v) => D[k] = v;
        public static string GetString(string k, string d = "") => D.TryGetValue(k, out var v) ? (string)v : d;
        public static bool HasKey(string k) => D.ContainsKey(k);
        public static void DeleteKey(string k) => D.Remove(k);
        public static void DeleteAll() => D.Clear();
        public static void Save() { }
    }

    public static class Resources
    {
        public static T Load<T>(string path) where T : Object => null;
        public static Object Load(string path) => null;
        public static T[] LoadAll<T>(string path) where T : Object => new T[0];
        public static T GetBuiltinResource<T>(string path) where T : Object => null;
        public static AsyncOperation UnloadUnusedAssets() => null;
    }

    public static class Screen
    {
        public static int width = 1920, height = 1080; public static float dpi = 96f;
        public static bool fullScreen { get; set; }
        public static FullScreenMode fullScreenMode { get; set; }
        public static Resolution currentResolution => default;
        public static Resolution[] resolutions => new Resolution[0];
        public static void SetResolution(int w, int h, bool full) { }
        public static void SetResolution(int w, int h, FullScreenMode m) { }
        public static Rect safeArea => default;
    }
    public enum FullScreenMode { ExclusiveFullScreen, FullScreenWindow, MaximizedWindow, Windowed }
    public struct Resolution { public int width; public int height; public RefreshRate refreshRateRatio; }
    public struct RefreshRate { public uint numerator; public uint denominator; public double value => denominator == 0 ? 0 : (double)numerator / denominator; }

    public enum CursorLockMode { None, Locked, Confined }
    public static class Cursor
    {
        public static CursorLockMode lockState { get; set; }
        public static bool visible { get; set; }
    }

    public static class QualitySettings
    {
        public static int vSyncCount { get; set; }
        public static int GetQualityLevel() => 0;
        public static void SetQualityLevel(int i) { }
        public static void SetQualityLevel(int i, bool expensive) { }
        public static string[] names => new string[0];
        public static float shadowDistance { get; set; }
        public static int antiAliasing { get; set; }
        public static float lodBias { get; set; }
        public static int pixelLightCount { get; set; }
        public static ShadowQuality shadows { get; set; }
        public static Rendering.RenderPipelineAsset renderPipeline { get; set; }
    }
    public enum ShadowQuality { Disable, HardOnly, All }

    public struct LayerMask
    {
        public int value { get; set; }
        public static implicit operator int(LayerMask m) => m.value;
        public static implicit operator LayerMask(int v) => new LayerMask { value = v };
        public static int NameToLayer(string n) => 0;
        public static string LayerToName(int l) => "";
        public static int GetMask(params string[] names) => 0;
    }

    public static class JsonUtility
    {
        public static string ToJson(object o) => MiniJson.Serialize(o, false);
        public static string ToJson(object o, bool pretty) => MiniJson.Serialize(o, pretty);
        public static T FromJson<T>(string json) => (T)MiniJson.Deserialize(json, typeof(T));
        public static object FromJson(string json, Type t) => MiniJson.Deserialize(json, t);
        public static void FromJsonOverwrite(string json, object o) => MiniJson.Overwrite(json, o);
    }

    [Serializable] public class SerializableAttributeHolder { }
}
namespace UnityEngine
{
    public class TextAsset : Object { public TextAsset() { } public TextAsset(string t) { } public string text => ""; public byte[] bytes => new byte[0]; }
}
