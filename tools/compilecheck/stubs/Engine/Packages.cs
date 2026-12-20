// Package APIs: Input System 1.x, Cinemachine 3.x, URP 17, Core RP Volume, AI Navigation 2.x
using System;
using System.Collections.Generic;
using UnityEngine;

namespace UnityEngine.InputSystem
{
    public enum InputActionPhase { Disabled, Waiting, Started, Performed, Canceled }
    public enum InputActionType { Value, Button, PassThrough }
    public class InputActionAsset : ScriptableObject, IEnumerable<InputAction>
    {
        public InputActionMap FindActionMap(string n, bool throwIfNotFound = false) => null;
        public InputAction FindAction(string n, bool throwIfNotFound = false) => null;
        public IReadOnlyList<InputActionMap> actionMaps => new List<InputActionMap>();
        public void Enable() { } public void Disable() { } public bool enabled => false;
        public string ToJson() => "{}"; public void LoadFromJson(string j) { }
        public static InputActionAsset FromJson(string j) => null;
        public IEnumerator<InputAction> GetEnumerator() { yield break; }
        System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator() => GetEnumerator();
        public string SaveBindingOverridesAsJson() => ""; public void LoadBindingOverridesFromJson(string j, bool removeExisting = true) { }
    }
    public sealed class InputActionMap
    {
        public string name => ""; public bool enabled => false; public InputActionAsset asset => null;
        public InputAction FindAction(string n, bool throwIfNotFound = false) => null;
        public void Enable() { } public void Disable() { }
        public IReadOnlyList<InputAction> actions => new List<InputAction>();
        public event Action<InputAction.CallbackContext> actionTriggered;
    }
    public class InputControl { public string name => ""; public string path => ""; public InputDevice device => null; public string displayName => ""; }
    public class InputControl<TValue> : InputControl where TValue : struct { public TValue ReadValue() => default; }
    public class InputDevice : InputControl { public bool added => true; public int deviceId => 0; public double lastUpdateTime => 0; public static InputDevice current => null; }
    public sealed class InputAction
    {
        public InputAction() { } public InputAction(string name = null, InputActionType type = default, string binding = null, string interactions = null, string processors = null, string expectedControlType = null) { }
        public string name => ""; public bool enabled => false; public bool triggered => false; public InputActionPhase phase => default;
        public InputActionMap actionMap => null; public InputControl activeControl => null;
        public event Action<CallbackContext> started;
        public event Action<CallbackContext> performed;
        public event Action<CallbackContext> canceled;
        public void Enable() { } public void Disable() { }
        public TValue ReadValue<TValue>() where TValue : struct => default;
        public object ReadValueAsObject() => null;
        public bool IsPressed() => false; public bool WasPressedThisFrame() => false; public bool WasReleasedThisFrame() => false; public bool WasPerformedThisFrame() => false;
        public bool IsInProgress() => false;
        public float GetTimeoutCompletionPercentage() => 0f;
        public InputActionSetupExtensions.BindingSyntax AddBinding(string path) => default;
        public struct CallbackContext
        {
            public InputAction action => null; public InputControl control => null; public InputActionPhase phase => default;
            public bool started => false; public bool performed => false; public bool canceled => false; public double time => 0; public double startTime => 0; public double duration => 0;
            public TValue ReadValue<TValue>() where TValue : struct => default;
            public bool ReadValueAsButton() => false; public object ReadValueAsObject() => null;
        }
    }
    public static class InputActionSetupExtensions { public struct BindingSyntax { } }
    public static class InputSystem
    {
        public static IReadOnlyList<InputDevice> devices => new List<InputDevice>();
        public static event Action<InputDevice, InputDeviceChange> onDeviceChange;
        public static void Update() { }
        public static InputSettings settings { get; set; }
    }
    public class InputSettings : ScriptableObject { }
    public enum InputDeviceChange { Added, Removed, Disconnected, Reconnected, Enabled, Disabled, UsageChanged, ConfigurationChanged, SoftReset, HardReset }
    public static class InputActionRebindingExtensions { }
}

namespace UnityEngine.InputSystem.Controls
{
    public class ButtonControl : InputControl<float> { public bool isPressed => false; public bool wasPressedThisFrame => false; public bool wasReleasedThisFrame => false; }
    public sealed class KeyControl : ButtonControl { public Key keyCode => default; }
    public class Vector2Control : InputControl<Vector2> { public AxisControl x => null; public AxisControl y => null; }
    public sealed class DeltaControl : Vector2Control { }
    public class AxisControl : InputControl<float> { }
    public sealed class StickControl : Vector2Control { }
}

namespace UnityEngine.InputSystem
{
    using UnityEngine.InputSystem.Controls;
    public enum Key { None, Space, Enter, Tab, Escape = 16, A = 15, F1 = 94, F2, F3, F4, F5, F6, F7, F8, F9, F10, F11, F12 }
    public class Keyboard : InputDevice
    {
        public static new Keyboard current => null;
        public KeyControl this[Key k] => null;
        public ButtonControl anyKey => null;
        public KeyControl escapeKey => null; public KeyControl spaceKey => null; public KeyControl enterKey => null; public KeyControl tabKey => null;
        public KeyControl leftShiftKey => null; public KeyControl leftCtrlKey => null; public KeyControl leftAltKey => null;
        public KeyControl f1Key => null; public KeyControl f2Key => null; public KeyControl f3Key => null; public KeyControl f4Key => null;
        public KeyControl f5Key => null; public KeyControl f6Key => null; public KeyControl f7Key => null; public KeyControl f8Key => null;
        public KeyControl f9Key => null; public KeyControl f10Key => null; public KeyControl f11Key => null; public KeyControl f12Key => null;
        public KeyControl wKey => null; public KeyControl aKey => null; public KeyControl sKey => null; public KeyControl dKey => null;
        public KeyControl eKey => null; public KeyControl fKey => null; public KeyControl qKey => null; public KeyControl pKey => null; public KeyControl mKey => null;
        public KeyControl upArrowKey => null; public KeyControl downArrowKey => null; public KeyControl leftArrowKey => null; public KeyControl rightArrowKey => null;
        public KeyControl backquoteKey => null; public KeyControl digit1Key => null; public KeyControl digit2Key => null;
    }
    public class Pointer : InputDevice { public static new Pointer current => null; public Vector2Control position => null; public DeltaControl delta => null; public ButtonControl press => null; }
    public class Mouse : Pointer
    {
        public static new Mouse current => null;
        public ButtonControl leftButton => null; public ButtonControl rightButton => null; public ButtonControl middleButton => null;
        public DeltaControl scroll => null;
        public void WarpCursorPosition(Vector2 p) { }
    }
    public class Gamepad : InputDevice
    {
        public static new Gamepad current => null;
        public static IReadOnlyList<Gamepad> all => new List<Gamepad>();
        public StickControl leftStick => null; public StickControl rightStick => null;
        public ButtonControl buttonSouth => null; public ButtonControl buttonNorth => null; public ButtonControl buttonEast => null; public ButtonControl buttonWest => null;
        public ButtonControl startButton => null; public ButtonControl selectButton => null;
        public ButtonControl leftTrigger => null; public ButtonControl rightTrigger => null; public ButtonControl leftShoulder => null; public ButtonControl rightShoulder => null;
        public void SetMotorSpeeds(float low, float high) { } public void ResetHaptics() { } public void PauseHaptics() { } public void ResumeHaptics() { }
    }
    public class Touchscreen : Pointer { public static new Touchscreen current => null; }
}

namespace UnityEngine.InputSystem.UI
{
    public class InputSystemUIInputModule : UnityEngine.EventSystems.BaseInputModule
    {
        public InputActionAsset actionsAsset { get; set; }
        public void AssignDefaultActions() { }
        public float moveRepeatDelay { get; set; } public float moveRepeatRate { get; set; }
    }
}

namespace Unity.Cinemachine
{
    using UnityEngine;

    public struct LensSettings
    {
        public float FieldOfView; public float OrthographicSize; public float NearClipPlane; public float FarClipPlane; public float Dutch;
        public static LensSettings Default => new LensSettings { FieldOfView = 40, NearClipPlane = 0.1f, FarClipPlane = 5000 };
    }
    public struct PrioritySettings
    {
        public bool Enabled; public int m_Value; public int Value { get => m_Value; set => m_Value = value; }
        public static implicit operator int(PrioritySettings p) => p.m_Value;
        public static implicit operator PrioritySettings(int v) => new PrioritySettings { Enabled = true, m_Value = v };
    }
    public abstract class CinemachineVirtualCameraBase : MonoBehaviour
    {
        public PrioritySettings Priority;
        public Transform Follow { get; set; }
        public Transform LookAt { get; set; }
        public bool IsLive => false;
        public void Prioritize() { }
        public virtual void OnTargetObjectWarped(Transform target, Vector3 delta) { }
        public virtual void ForceCameraPosition(Vector3 pos, Quaternion rot) { }
        public void PreviousStateIsValid(bool v) { }
        public bool PreviousStateIsValid_ { get; set; }
    }
    public class CinemachineCamera : CinemachineVirtualCameraBase
    {
        public LensSettings Lens = LensSettings.Default;
        public CameraTarget Target;
        public new Transform Follow { get => Target.TrackingTarget; set => Target.TrackingTarget = value; }
        public new Transform LookAt { get => Target.LookAtTarget; set => Target.LookAtTarget = value; }
    }
    public struct CameraTarget { public Transform TrackingTarget; public Transform LookAtTarget; public bool CustomLookAtTarget; }
    public abstract class CinemachineComponentBase : MonoBehaviour { public CinemachineVirtualCameraBase VirtualCamera => null; }
    public class CinemachineThirdPersonFollow : CinemachineComponentBase
    {
        public Vector3 Damping; public Vector3 ShoulderOffset; public float VerticalArmLength; public float CameraSide; public float CameraDistance;
        public ObstacleSettings AvoidObstacles;
        [Serializable] public struct ObstacleSettings { public bool Enabled; public LayerMask CollisionFilter; public string IgnoreTag; public float CameraRadius; public float DampingIntoCollision; public float DampingFromCollision; }
    }
    public enum BindingMode { LockToTargetOnAssign, LockToTargetWithWorldUp, LockToTargetNoRoll, LockToTarget, WorldSpace, LazyFollow }
    [Serializable] public struct TrackerSettings { public BindingMode BindingMode; public Vector3 PositionDamping; public float RotationDamping; }
    public class CinemachineFollow : CinemachineComponentBase { public Vector3 FollowOffset; public TrackerSettings TrackerSettings; }
    public struct ScreenComposerSettings { public Vector2 ScreenPosition; public static ScreenComposerSettings Default => default; }
    public class CinemachineRotationComposer : CinemachineComponentBase { public Vector3 TargetOffset; public Vector2 Damping; public ScreenComposerSettings Composition; }
    public class CinemachineHardLookAt : CinemachineComponentBase { }
    public abstract class CinemachineExtension : MonoBehaviour { }
    public class CinemachineDeoccluder : CinemachineExtension { public LayerMask CollideAgainst; public string IgnoreTag; public float MinimumDistanceFromTarget; }
    public class CinemachineDecollider : CinemachineExtension { }
    public class CinemachineImpulseListener : CinemachineExtension
    {
        public float Gain; public bool Use2DDistance; public bool UseCameraSpace; public int ChannelMask;
        public ImpulseReaction ReactionSettings;
        [Serializable] public struct ImpulseReaction { public NoiseSettings m_SecondaryNoise; public float AmplitudeGain; public float FrequencyGain; public float Duration; }
    }
    public class NoiseSettings : ScriptableObject { }
    [Serializable]
    public class CinemachineImpulseDefinition
    {
        public enum ImpulseShapes { Custom, Recoil, Bump, Explosion, Rumble }
        public enum ImpulseTypes { Uniform, Dissipating, Propagating, Legacy }
        public int ImpulseChannel = 1; public ImpulseShapes ImpulseShape; public AnimationCurve CustomImpulseShape; public float ImpulseDuration = 0.2f;
        public ImpulseTypes ImpulseType; public float DissipationRate; public float DissipationDistance = 100; public float PropagationSpeed = 343;
    }
    public class CinemachineImpulseSource : MonoBehaviour
    {
        public CinemachineImpulseDefinition ImpulseDefinition = new CinemachineImpulseDefinition();
        public Vector3 DefaultVelocity = Vector3.down;
        public void GenerateImpulse() { } public void GenerateImpulse(float force) { } public void GenerateImpulse(Vector3 velocity) { }
        public void GenerateImpulseWithForce(float force) { } public void GenerateImpulseWithVelocity(Vector3 v) { }
        public void GenerateImpulseAt(Vector3 pos, Vector3 velocity) { } public void GenerateImpulseAtPositionWithVelocity(Vector3 p, Vector3 v) { }
    }
    [Serializable] public struct CinemachineBlendDefinition { public enum Styles { Cut, EaseInOut, EaseIn, EaseOut, HardIn, HardOut, Linear, Custom } public Styles Style; public float Time; public CinemachineBlendDefinition(Styles s, float t) { Style = s; Time = t; } }
    public class CinemachineBrain : MonoBehaviour
    {
        public CinemachineBlendDefinition DefaultBlend; public bool IgnoreTimeScale;
        public enum UpdateMethods { FixedUpdate, LateUpdate, SmartUpdate, ManualUpdate } public UpdateMethods UpdateMethod;
        public ICinemachineCamera ActiveVirtualCamera => null; public bool IsBlending => false;
    }
    public interface ICinemachineCamera { string Name { get; } }
    public static class CinemachineCore { public static int VirtualCameraCount => 0; }
}

namespace UnityEngine.Rendering
{
    public abstract class VolumeParameter { public bool overrideState { get; set; } public virtual void SetValue(VolumeParameter p) { } }
    public class VolumeParameter<T> : VolumeParameter
    {
        public VolumeParameter() { } public VolumeParameter(T v, bool o = false) { value = v; overrideState = o; }
        public virtual T value { get; set; }
        public void Override(T x) { overrideState = true; value = x; }
        public static implicit operator T(VolumeParameter<T> p) => p.value;
    }
    public class FloatParameter : VolumeParameter<float> { public FloatParameter(float v, bool o = false) : base(v, o) { } }
    public class MinFloatParameter : FloatParameter { public MinFloatParameter(float v, float min, bool o = false) : base(v, o) { } }
    public class ClampedFloatParameter : FloatParameter { public ClampedFloatParameter(float v, float min, float max, bool o = false) : base(v, o) { } }
    public class IntParameter : VolumeParameter<int> { public IntParameter(int v, bool o = false) : base(v, o) { } }
    public class BoolParameter : VolumeParameter<bool> { public BoolParameter(bool v, bool o = false) : base(v, o) { } }
    public class ColorParameter : VolumeParameter<Color> { public ColorParameter(Color v, bool o = false) : base(v, o) { } public ColorParameter(Color v, bool hdr, bool alpha, bool picker, bool o = false) : base(v, o) { } }
    public class Vector2Parameter : VolumeParameter<Vector2> { public Vector2Parameter(Vector2 v, bool o = false) : base(v, o) { } }
    public class Vector4Parameter : VolumeParameter<Vector4> { public Vector4Parameter(Vector4 v, bool o = false) : base(v, o) { } }
    public class TextureParameter : VolumeParameter<Texture> { public TextureParameter(Texture v, bool o = false) : base(v, o) { } }
    public class VolumeComponent : ScriptableObject { public bool active = true; public string displayName { get; protected set; } public void SetAllOverridesTo(bool s) { } }
    public sealed class VolumeProfile : ScriptableObject
    {
        public List<VolumeComponent> components = new List<VolumeComponent>();
        public bool isDirty;
        public T Add<T>(bool overrides = false) where T : VolumeComponent => default;
        public bool TryGet<T>(out T component) where T : VolumeComponent { component = null; return false; }
        public bool Has<T>() where T : VolumeComponent => false;
        public void Remove<T>() where T : VolumeComponent { }
    }
    public class Volume : MonoBehaviour
    {
        public bool isGlobal = true; public float priority; public float weight = 1f; public float blendDistance;
        public VolumeProfile sharedProfile; public VolumeProfile profile { get; set; } public bool HasInstantiatedProfile() => false;
    }
}

namespace UnityEngine.Rendering.Universal
{
    using UnityEngine.Rendering;
    public enum AntialiasingMode { None, FastApproximateAntialiasing, SubpixelMorphologicalAntiAliasing, TemporalAntiAliasing }
    public enum AntialiasingQuality { Low, Medium, High }
    public enum CameraRenderType { Base, Overlay }
    public sealed class UniversalAdditionalCameraData : MonoBehaviour
    {
        public bool renderPostProcessing { get; set; } public bool renderShadows { get; set; } public AntialiasingMode antialiasing { get; set; }
        public AntialiasingQuality antialiasingQuality { get; set; } public CameraRenderType renderType { get; set; } public bool stopNaN { get; set; } public bool dithering { get; set; }
        public bool requiresDepthTexture { get; set; } public bool requiresColorTexture { get; set; } public LayerMask volumeLayerMask { get; set; }
        public List<Camera> cameraStack => new List<Camera>(); public void SetRenderer(int i) { }
    }
    public static class CameraExtensions { public static UniversalAdditionalCameraData GetUniversalAdditionalCameraData(this Camera c) => null; }
    public sealed class UniversalAdditionalLightData : MonoBehaviour { public bool usePipelineSettings { get; set; } }
    public enum ShadowResolution { _256 = 256, _512 = 512, _1024 = 1024, _2048 = 2048, _4096 = 4096 }
    public enum MsaaQuality { Disabled = 1, _2x = 2, _4x = 4, _8x = 8 }
    public class UniversalRenderPipelineAsset : RenderPipelineAsset
    {
        public float shadowDistance { get; set; } public float renderScale { get; set; } public int msaaSampleCount { get; set; }
        public bool supportsHDR { get; set; } public int maxAdditionalLightsCount { get; set; } public int shadowCascadeCount { get; set; } public int mainLightShadowmapResolution { get; set; } public int additionalLightsShadowmapResolution { get; set; } public bool supportsSoftShadows { get; set; }
        public bool supportsCameraDepthTexture { get; set; } public bool supportsCameraOpaqueTexture { get; set; }
        public UpscalingFilterSelection upscalingFilter { get; set; } public bool useSRPBatcher { get; set; }
    }
    public enum UpscalingFilterSelection { Auto, Linear, Point, FSR, STP }
    public enum TonemappingMode { None, Neutral, ACES }
    public enum BloomFilterMode { Gaussian, Dual }
    public sealed class Bloom : VolumeComponent
    {
        public MinFloatParameter threshold = new MinFloatParameter(0.9f, 0f); public MinFloatParameter intensity = new MinFloatParameter(0f, 0f);
        public ClampedFloatParameter scatter = new ClampedFloatParameter(0.7f, 0f, 1f); public MinFloatParameter clamp = new MinFloatParameter(65472f, 0f);
        public ColorParameter tint = new ColorParameter(Color.white); public BoolParameter highQualityFiltering = new BoolParameter(false);
        public TextureParameter dirtTexture = new TextureParameter(null); public MinFloatParameter dirtIntensity = new MinFloatParameter(0f, 0f);
    }
    public sealed class TonemappingModeParameter : VolumeParameter<TonemappingMode> { public TonemappingModeParameter(TonemappingMode v, bool o = false) : base(v, o) { } }
    public sealed class Tonemapping : VolumeComponent { public TonemappingModeParameter mode = new TonemappingModeParameter(TonemappingMode.None); }
    public sealed class ColorAdjustments : VolumeComponent
    {
        public FloatParameter postExposure = new FloatParameter(0f); public ClampedFloatParameter contrast = new ClampedFloatParameter(0f, -100f, 100f);
        public ColorParameter colorFilter = new ColorParameter(Color.white); public ClampedFloatParameter hueShift = new ClampedFloatParameter(0f, -180f, 180f);
        public ClampedFloatParameter saturation = new ClampedFloatParameter(0f, -100f, 100f);
    }
    public sealed class WhiteBalance : VolumeComponent { public ClampedFloatParameter temperature = new ClampedFloatParameter(0f, -100, 100); public ClampedFloatParameter tint = new ClampedFloatParameter(0f, -100, 100); }
    public sealed class ShadowsMidtonesHighlights : VolumeComponent
    {
        public Vector4Parameter shadows = new Vector4Parameter(new Vector4(1, 1, 1, 0)); public Vector4Parameter midtones = new Vector4Parameter(new Vector4(1, 1, 1, 0));
        public Vector4Parameter highlights = new Vector4Parameter(new Vector4(1, 1, 1, 0));
    }
    public sealed class Vignette : VolumeComponent
    {
        public ColorParameter color = new ColorParameter(Color.black); public Vector2Parameter center = new Vector2Parameter(new Vector2(0.5f, 0.5f));
        public ClampedFloatParameter intensity = new ClampedFloatParameter(0f, 0f, 1f); public ClampedFloatParameter smoothness = new ClampedFloatParameter(0.2f, 0.01f, 1f);
        public BoolParameter rounded = new BoolParameter(false);
    }
    public sealed class ChromaticAberration : VolumeComponent { public ClampedFloatParameter intensity = new ClampedFloatParameter(0f, 0f, 1f); }
    public sealed class LensDistortion : VolumeComponent { public ClampedFloatParameter intensity = new ClampedFloatParameter(0f, -1f, 1f); }
    public sealed class FilmGrain : VolumeComponent { public ClampedFloatParameter intensity = new ClampedFloatParameter(0f, 0f, 1f); }
    public sealed class MotionBlur : VolumeComponent { public ClampedFloatParameter intensity = new ClampedFloatParameter(0f, 0f, 1f); }
    public sealed class DepthOfField : VolumeComponent { }
}

namespace Unity.AI.Navigation
{
    using UnityEngine.AI;
    public enum CollectObjects { All = 0, Volume = 1, Children = 2, MarkedWithModifier = 3 }
    public class NavMeshModifierVolume : MonoBehaviour { public Vector3 center { get; set; } public Vector3 size { get; set; } public int area { get; set; } }
    public class NavMeshSurface : MonoBehaviour
    {
        public int agentTypeID { get; set; } public CollectObjects collectObjects { get; set; } public Vector3 size { get; set; } public Vector3 center { get; set; }
        public LayerMask layerMask { get; set; } public NavMeshCollectGeometry useGeometry { get; set; } public int defaultArea { get; set; }
        public bool ignoreNavMeshAgent { get; set; } public bool ignoreNavMeshObstacle { get; set; } public bool overrideTileSize { get; set; } public int tileSize { get; set; }
        public bool overrideVoxelSize { get; set; } public float voxelSize { get; set; } public bool buildHeightMesh { get; set; } public float minRegionArea { get; set; }
        public NavMeshData navMeshData { get; set; }
        public void BuildNavMesh() { } public void AddData() { } public void RemoveData() { } public AsyncOperation UpdateNavMesh(NavMeshData d) => null;
        public static List<NavMeshSurface> activeSurfaces => new List<NavMeshSurface>();
    }
    public class NavMeshModifier : MonoBehaviour { public bool overrideArea { get; set; } public int area { get; set; } public bool ignoreFromBuild { get; set; } }
    public class NavMeshLink : MonoBehaviour { public Vector3 startPoint { get; set; } public Vector3 endPoint { get; set; } public float width { get; set; } public bool bidirectional { get; set; } public int area { get; set; } }
}

namespace UnityEngine.AI { public enum NavMeshCollectGeometry { RenderMeshes, PhysicsColliders } }
