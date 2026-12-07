using System;
using System.Collections.Generic;
using UnityEngine.Events;

namespace UnityEngine
{
    public enum RenderMode { ScreenSpaceOverlay, ScreenSpaceCamera, WorldSpace }
    [Flags] public enum AdditionalCanvasShaderChannels { None = 0, TexCoord1 = 1, TexCoord2 = 2, TexCoord3 = 4, Normal = 8, Tangent = 16 }
    public sealed class Canvas : Behaviour
    {
        public RenderMode renderMode { get; set; } public Camera worldCamera { get; set; } public int sortingOrder { get; set; }
        public float scaleFactor { get; set; } public bool overrideSorting { get; set; } public bool pixelPerfect { get; set; }
        public float planeDistance { get; set; } public AdditionalCanvasShaderChannels additionalShaderChannels { get; set; }
        public Canvas rootCanvas => this; public bool isRootCanvas => true;
        public static void ForceUpdateCanvases() { }
    }
    public sealed class CanvasGroup : Behaviour { public float alpha { get; set; } public bool interactable { get; set; } public bool blocksRaycasts { get; set; } public bool ignoreParentGroups { get; set; } }
    public sealed class CanvasRenderer : Component { public bool cullTransparentMesh { get; set; } }
    public static class RectTransformUtility
    {
        public static bool ScreenPointToLocalPointInRectangle(RectTransform r, Vector2 sp, Camera c, out Vector2 lp) { lp = default; return false; }
        public static bool RectangleContainsScreenPoint(RectTransform r, Vector2 sp, Camera c) => false;
    }
}

namespace UnityEngine.EventSystems
{
    public class UIBehaviour : MonoBehaviour { public virtual bool IsActive() => true; }
    public class BaseEventData { public GameObject selectedObject { get; set; } }
    public class PointerEventData : BaseEventData { public Vector2 position { get; set; } public Vector2 delta { get; set; } public InputButton button { get; set; } public enum InputButton { Left, Right, Middle } }
    public class AxisEventData : BaseEventData { }
    public interface IEventSystemHandler { }
    public interface IPointerClickHandler : IEventSystemHandler { void OnPointerClick(PointerEventData e); }
    public interface IPointerEnterHandler : IEventSystemHandler { void OnPointerEnter(PointerEventData e); }
    public interface IPointerExitHandler : IEventSystemHandler { void OnPointerExit(PointerEventData e); }
    public interface IPointerDownHandler : IEventSystemHandler { void OnPointerDown(PointerEventData e); }
    public interface IPointerUpHandler : IEventSystemHandler { void OnPointerUp(PointerEventData e); }
    public interface ISelectHandler : IEventSystemHandler { void OnSelect(BaseEventData e); }
    public interface IDeselectHandler : IEventSystemHandler { void OnDeselect(BaseEventData e); }
    public interface ISubmitHandler : IEventSystemHandler { void OnSubmit(BaseEventData e); }
    public interface IDragHandler : IEventSystemHandler { void OnDrag(PointerEventData e); }
    public class EventSystem : UIBehaviour
    {
        public static EventSystem current { get; set; }
        public GameObject currentSelectedGameObject => null;
        public GameObject firstSelectedGameObject { get; set; }
        public bool sendNavigationEvents { get; set; }
        public int pixelDragThreshold { get; set; }
        public void SetSelectedGameObject(GameObject g) { }
        public void SetSelectedGameObject(GameObject g, BaseEventData d) { }
        public bool IsPointerOverGameObject() => false;
    }
    public abstract class BaseInputModule : UIBehaviour { }
    public class StandaloneInputModule : BaseInputModule { }
    public abstract class BaseRaycaster : UIBehaviour { }
    public class PhysicsRaycaster : BaseRaycaster { }
}

namespace UnityEngine.UI
{
    using UnityEngine.EventSystems;

    public abstract class Graphic : UIBehaviour
    {
        public Color color { get; set; } public bool raycastTarget { get; set; } public Material material { get; set; }
        public RectTransform rectTransform => null; public Canvas canvas => null; public virtual Texture mainTexture => null;
        public void CrossFadeAlpha(float a, float d, bool ignoreTimeScale) { } public void CrossFadeColor(Color c, float d, bool i, bool a) { }
        public virtual void SetAllDirty() { } public virtual void SetVerticesDirty() { } public virtual void SetMaterialDirty() { }
        public bool maskable { get; set; }
    }
    public abstract class MaskableGraphic : Graphic { }
    public class Image : MaskableGraphic
    {
        public enum Type { Simple, Sliced, Tiled, Filled }
        public enum FillMethod { Horizontal, Vertical, Radial90, Radial180, Radial360 }
        public enum OriginHorizontal { Left, Right }
        public enum Origin360 { Bottom, Right, Top, Left }
        public Sprite sprite { get; set; } public Sprite overrideSprite { get; set; } public Type type { get; set; }
        public FillMethod fillMethod { get; set; } public float fillAmount { get; set; } public bool fillClockwise { get; set; } public int fillOrigin { get; set; }
        public bool preserveAspect { get; set; } public bool fillCenter { get; set; } public float pixelsPerUnitMultiplier { get; set; }
        public void SetNativeSize() { }
    }
    public class RawImage : MaskableGraphic { public Texture texture { get; set; } public Rect uvRect { get; set; } }
    public class Text : MaskableGraphic { public string text { get; set; } public int fontSize { get; set; } public Font font { get; set; } public TextAnchor alignment { get; set; } }

    [Serializable]
    public struct ColorBlock
    {
        public Color normalColor { get; set; } public Color highlightedColor { get; set; } public Color pressedColor { get; set; }
        public Color selectedColor { get; set; } public Color disabledColor { get; set; } public float colorMultiplier { get; set; } public float fadeDuration { get; set; }
        public static ColorBlock defaultColorBlock => default;
    }
    [Serializable]
    public struct Navigation
    {
        [Flags] public enum Mode { None = 0, Horizontal = 1, Vertical = 2, Automatic = 3, Explicit = 4 }
        public Mode mode { get; set; } public bool wrapAround { get; set; }
        public Selectable selectOnUp { get; set; } public Selectable selectOnDown { get; set; } public Selectable selectOnLeft { get; set; } public Selectable selectOnRight { get; set; }
        public static Navigation defaultNavigation => default;
    }
    public class Selectable : UIBehaviour, IPointerEnterHandler, IPointerExitHandler, ISelectHandler, IDeselectHandler
    {
        public enum Transition { None, ColorTint, SpriteSwap, Animation }
        public bool interactable { get; set; } public Graphic targetGraphic { get; set; } public ColorBlock colors { get; set; }
        public Navigation navigation { get; set; } public Transition transition { get; set; } public Image image { get; set; }
        public virtual void Select() { } public bool IsInteractable() => true;
        public virtual void OnPointerEnter(PointerEventData e) { } public virtual void OnPointerExit(PointerEventData e) { }
        public virtual void OnSelect(BaseEventData e) { } public virtual void OnDeselect(BaseEventData e) { }
        public Selectable FindSelectableOnDown() => null; public Selectable FindSelectableOnUp() => null;
    }
    public class Button : Selectable, IPointerClickHandler, ISubmitHandler
    {
        [Serializable] public class ButtonClickedEvent : UnityEvent { }
        public ButtonClickedEvent onClick { get; set; } = new ButtonClickedEvent();
        public virtual void OnPointerClick(PointerEventData e) { } public virtual void OnSubmit(BaseEventData e) { }
    }
    public class Toggle : Selectable
    {
        [Serializable] public class ToggleEvent : UnityEvent<bool> { }
        public bool isOn { get; set; } public ToggleEvent onValueChanged { get; set; } = new ToggleEvent(); public Graphic graphic { get; set; }
        public ToggleGroup group { get; set; } public void SetIsOnWithoutNotify(bool v) { }
    }
    public class ToggleGroup : UIBehaviour { public bool allowSwitchOff { get; set; } }
    public class Slider : Selectable
    {
        public enum Direction { LeftToRight, RightToLeft, BottomToTop, TopToBottom }
        [Serializable] public class SliderEvent : UnityEvent<float> { }
        public float value { get; set; } public float minValue { get; set; } public float maxValue { get; set; } public bool wholeNumbers { get; set; }
        public float normalizedValue { get; set; } public SliderEvent onValueChanged { get; set; } = new SliderEvent();
        public RectTransform fillRect { get; set; } public RectTransform handleRect { get; set; } public Direction direction { get; set; }
        public void SetValueWithoutNotify(float v) { }
    }
    public class Scrollbar : Selectable { public float value { get; set; } public float size { get; set; } }
    public class ScrollRect : UIBehaviour { public RectTransform content { get; set; } public bool horizontal { get; set; } public bool vertical { get; set; } public float verticalNormalizedPosition { get; set; } public RectTransform viewport { get; set; } public float scrollSensitivity { get; set; } public Scrollbar verticalScrollbar { get; set; } public enum MovementType { Unrestricted, Elastic, Clamped } public MovementType movementType { get; set; } }
    public class Mask : UIBehaviour { public bool showMaskGraphic { get; set; } }
    public class RectMask2D : UIBehaviour { }
    public abstract class BaseMeshEffect : UIBehaviour { }
    public class Shadow : BaseMeshEffect { public Color effectColor { get; set; } public Vector2 effectDistance { get; set; } }
    public class Outline : Shadow { }

    public class CanvasScaler : UIBehaviour
    {
        public enum ScaleMode { ConstantPixelSize, ScaleWithScreenSize, ConstantPhysicalSize }
        public enum ScreenMatchMode { MatchWidthOrHeight, Expand, Shrink }
        public ScaleMode uiScaleMode { get; set; } public Vector2 referenceResolution { get; set; } public float matchWidthOrHeight { get; set; }
        public ScreenMatchMode screenMatchMode { get; set; } public float scaleFactor { get; set; } public float dynamicPixelsPerUnit { get; set; } public float referencePixelsPerUnit { get; set; }
    }
    public class GraphicRaycaster : BaseRaycaster { public bool ignoreReversedGraphics { get; set; } public enum BlockingObjects { None, TwoD, ThreeD, All } public BlockingObjects blockingObjects { get; set; } }

    public abstract class LayoutGroup : UIBehaviour
    {
        public RectOffset padding { get; set; } = new RectOffset(); public TextAnchor childAlignment { get; set; }
    }
    public abstract class HorizontalOrVerticalLayoutGroup : LayoutGroup
    {
        public float spacing { get; set; } public bool childForceExpandWidth { get; set; } public bool childForceExpandHeight { get; set; }
        public bool childControlWidth { get; set; } public bool childControlHeight { get; set; } public bool childScaleWidth { get; set; } public bool childScaleHeight { get; set; }
        public bool reverseArrangement { get; set; }
    }
    public class VerticalLayoutGroup : HorizontalOrVerticalLayoutGroup { }
    public class HorizontalLayoutGroup : HorizontalOrVerticalLayoutGroup { }
    public class GridLayoutGroup : LayoutGroup { public Vector2 cellSize { get; set; } public Vector2 spacing { get; set; } public enum Constraint { Flexible, FixedColumnCount, FixedRowCount } public Constraint constraint { get; set; } public int constraintCount { get; set; } }
    public class LayoutElement : UIBehaviour
    {
        public bool ignoreLayout { get; set; } public float minWidth { get; set; } public float minHeight { get; set; }
        public float preferredWidth { get; set; } public float preferredHeight { get; set; } public float flexibleWidth { get; set; } public float flexibleHeight { get; set; }
        public int layoutPriority { get; set; }
    }
    public class ContentSizeFitter : UIBehaviour { public enum FitMode { Unconstrained, MinSize, PreferredSize } public FitMode horizontalFit { get; set; } public FitMode verticalFit { get; set; } }
    public class AspectRatioFitter : UIBehaviour { public enum AspectMode { None, WidthControlsHeight, HeightControlsWidth, FitInParent, EnvelopeParent } public AspectMode aspectMode { get; set; } public float aspectRatio { get; set; } }
    public static class LayoutRebuilder { public static void ForceRebuildLayoutImmediate(RectTransform r) { } public static void MarkLayoutForRebuild(RectTransform r) { } }
    public static class DefaultControls { public struct Resources { public Sprite standard; public Sprite background; public Sprite inputField; public Sprite knob; public Sprite checkmark; public Sprite dropdown; public Sprite mask; } public static GameObject CreateSlider(Resources r) => new GameObject(); public static GameObject CreateToggle(Resources r) => new GameObject(); public static GameObject CreateButton(Resources r) => new GameObject(); public static GameObject CreatePanel(Resources r) => new GameObject(); public static GameObject CreateImage(Resources r) => new GameObject(); public static GameObject CreateScrollbar(Resources r) => new GameObject(); }
}

namespace UnityEngine
{
    [Serializable] public class RectOffset { public RectOffset() { } public RectOffset(int l, int r, int t, int b) { left = l; right = r; top = t; bottom = b; } public int left { get; set; } public int right { get; set; } public int top { get; set; } public int bottom { get; set; } public int horizontal => left + right; public int vertical => top + bottom; }
}

namespace TMPro
{
    using UnityEngine;
    using UnityEngine.UI;
    using UnityEngine.Events;

    public enum TextAlignmentOptions { TopLeft = 257, Top = 258, TopRight = 260, Left = 513, Center = 514, Right = 516, BottomLeft = 1025, Bottom = 1026, BottomRight = 1028, Midline = 4610, CenterGeoAligned = 9730, Justified = 520, Capline = 8706, MidlineLeft = 4609, BaselineLeft = 2049 }
    public enum HorizontalAlignmentOptions { Left = 1, Center = 2, Right = 4, Justified = 8, Flush = 16, Geometry = 32 }
    public enum VerticalAlignmentOptions { Top = 256, Middle = 512, Bottom = 1024, Baseline = 2048, Geometry = 4096, Capline = 8192 }
    [Flags] public enum FontStyles { Normal = 0, Bold = 1, Italic = 2, Underline = 4, LowerCase = 8, UpperCase = 16, SmallCaps = 32, Strikethrough = 64 }
    public enum TextOverflowModes { Overflow, Ellipsis, Masking, Truncate, ScrollRect, Page, Linked }
    public enum TextWrappingModes { NoWrap = 0, Normal = 1, PreserveWhitespace = 2, PreserveWhitespaceNoWrap = 3 }
    public class TMP_FontAsset : ScriptableObject { public Material material { get; set; } }
    public class TMP_SpriteAsset : ScriptableObject { }
    public class TMP_Settings : ScriptableObject
    {
        public static TMP_Settings instance => null;
        public static TMP_FontAsset defaultFontAsset => null;
        public static TMP_SpriteAsset defaultSpriteAsset => null;
    }
    public abstract class TMP_Text : MaskableGraphic
    {
        public string text { get; set; }
        public TMP_FontAsset font { get; set; }
        public Material fontSharedMaterial { get; set; }
        public Material fontMaterial { get; set; }
        public float fontSize { get; set; }
        public float fontSizeMin { get; set; }
        public float fontSizeMax { get; set; }
        public bool enableAutoSizing { get; set; }
        public FontStyles fontStyle { get; set; }
        public TextAlignmentOptions alignment { get; set; }
        public HorizontalAlignmentOptions horizontalAlignment { get; set; }
        public VerticalAlignmentOptions verticalAlignment { get; set; }
        public bool enableWordWrapping { get; set; }
        public TextWrappingModes textWrappingMode { get; set; }
        public TextOverflowModes overflowMode { get; set; }
        public bool richText { get; set; }
        public float characterSpacing { get; set; }
        public float lineSpacing { get; set; }
        public float wordSpacing { get; set; }
        public Vector4 margin { get; set; }
        public Color32 faceColor { get; set; }
        public Color outlineColor { get; set; }
        public float outlineWidth { get; set; }
        public bool isOverlay { get; set; }
        public float alpha { get; set; }
        public float preferredWidth => 0f;
        public float preferredHeight => 0f;
        public bool autoSizeTextContainer { get; set; }
        public int maxVisibleCharacters { get; set; }
        public void SetText(string t) { text = t; }
        public void SetText(string f, float a) { }
        public void SetText(string f, float a, float b) { }
        public void ForceMeshUpdate() { }
        public Vector2 GetPreferredValues(string t) => default;
    }
    public class TextMeshProUGUI : TMP_Text { }
    public class TextMeshPro : TMP_Text { public Renderer renderer => null; public int sortingOrder { get; set; } }
    public class TMP_InputField : Selectable { public string text { get; set; } public TMP_Text textComponent { get; set; } }
    public class TMP_Dropdown : Selectable
    {
        [Serializable] public class DropdownEvent : UnityEvent<int> { }
        [Serializable] public class OptionData { public OptionData() { } public OptionData(string t) { text = t; } public string text { get; set; } public Sprite image { get; set; } }
        public List<OptionData> options { get; set; } = new List<OptionData>();
        public int value { get; set; } public DropdownEvent onValueChanged { get; set; } = new DropdownEvent();
        public TMP_Text captionText { get; set; } public TMP_Text itemText { get; set; } public RectTransform template { get; set; }
        public void ClearOptions() { } public void AddOptions(List<string> o) { } public void AddOptions(List<OptionData> o) { }
        public void RefreshShownValue() { } public void SetValueWithoutNotify(int v) { }
    }
    public static class TMP_DefaultControls
    {
        public struct Resources { public Sprite standard; public Sprite background; public Sprite inputField; public Sprite knob; public Sprite checkmark; public Sprite dropdown; public Sprite mask; }
        public static GameObject CreateButton(Resources r) => new GameObject();
        public static GameObject CreateText(Resources r) => new GameObject();
        public static GameObject CreateDropdown(Resources r) => new GameObject();
        public static GameObject CreateInputField(Resources r) => new GameObject();
        public static GameObject CreateScrollbar(Resources r) => new GameObject();
    }
}
