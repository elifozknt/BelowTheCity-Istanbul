using BelowTheCity.UI;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

namespace BelowTheCity.EditorTools
{
    /// <summary>Builds readable uGUI + TextMeshPro menus in code (no hand-made prefabs needed).</summary>
    internal static class UIFactory
    {
        public static readonly Color PanelBg = new Color(0.05f, 0.03f, 0.09f, 0.82f);
        public static readonly Color Accent = new Color(1f, 0.45f, 0.62f);       // sunset pink
        public static readonly Color Accent2 = new Color(0.25f, 0.9f, 0.95f);    // District Zero turquoise
        public static readonly Color TextMain = new Color(0.97f, 0.94f, 0.96f);

        private static Sprite Builtin(string n) => AssetDatabase.GetBuiltinExtraResource<Sprite>(n);

        private static TMP_DefaultControls.Resources TmpRes() => new TMP_DefaultControls.Resources
        {
            standard = Builtin("UI/Skin/UISprite.psd"),
            background = Builtin("UI/Skin/Background.psd"),
            inputField = Builtin("UI/Skin/InputFieldBackground.psd"),
            knob = Builtin("UI/Skin/Knob.psd"),
            checkmark = Builtin("UI/Skin/Checkmark.psd"),
            dropdown = Builtin("UI/Skin/DropdownArrow.psd"),
            mask = Builtin("UI/Skin/UIMask.psd")
        };

        private static DefaultControls.Resources UguiRes() => new DefaultControls.Resources
        {
            standard = Builtin("UI/Skin/UISprite.psd"),
            background = Builtin("UI/Skin/Background.psd"),
            inputField = Builtin("UI/Skin/InputFieldBackground.psd"),
            knob = Builtin("UI/Skin/Knob.psd"),
            checkmark = Builtin("UI/Skin/Checkmark.psd"),
            dropdown = Builtin("UI/Skin/DropdownArrow.psd"),
            mask = Builtin("UI/Skin/UIMask.psd")
        };

        public static bool TmpReady()
        {
            if (TMP_Settings.instance != null && TMP_Settings.defaultFontAsset != null) return true;
            EditorUtility.DisplayDialog("TextMeshPro Essentials",
                "Import TMP Essentials first:\nWindow > TextMeshPro > Import TMP Essential Resources\nthen run the setup again.", "OK");
            return false;
        }

        public static Canvas Canvas(string name, int sortOrder = 0)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            var canvas = go.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = sortOrder;
            var scaler = go.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = 0.5f;
            return canvas;
        }

        public static void EnsureEventSystem()
        {
            if (Object.FindFirstObjectByType<EventSystem>() != null) return;
            new GameObject("EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule));
        }

        public static RectTransform Rect(string name, Transform parent, Vector2 anchorMin, Vector2 anchorMax,
            Vector2 offsetMin, Vector2 offsetMax)
        {
            var go = new GameObject(name, typeof(RectTransform));
            var rt = go.GetComponent<RectTransform>();
            rt.SetParent(parent, false);
            rt.anchorMin = anchorMin;
            rt.anchorMax = anchorMax;
            rt.offsetMin = offsetMin;
            rt.offsetMax = offsetMax;
            return rt;
        }

        public static RectTransform FullScreen(string name, Transform parent) =>
            Rect(name, parent, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);

        public static Image Panel(string name, Transform parent, Color color, Vector2 anchorMin, Vector2 anchorMax,
            Vector2 offsetMin, Vector2 offsetMax)
        {
            var rt = Rect(name, parent, anchorMin, anchorMax, offsetMin, offsetMax);
            var img = rt.gameObject.AddComponent<Image>();
            img.sprite = Builtin("UI/Skin/UISprite.psd");
            img.type = Image.Type.Sliced;
            img.color = color;
            return img;
        }

        public static VerticalLayoutGroup Column(GameObject go, float spacing, int padding, TextAnchor align = TextAnchor.UpperCenter)
        {
            var v = go.AddComponent<VerticalLayoutGroup>();
            v.spacing = spacing;
            v.padding = new RectOffset(padding, padding, padding, padding);
            v.childAlignment = align;
            v.childControlWidth = true;
            v.childControlHeight = true;
            v.childForceExpandWidth = true;
            v.childForceExpandHeight = false;
            return v;
        }

        public static TMP_Text Text(string name, Transform parent, string text, float size, Color color,
            TextAlignmentOptions align = TextAlignmentOptions.Left, FontStyles style = FontStyles.Normal, float height = -1f)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            var t = go.AddComponent<TextMeshProUGUI>();
            t.font = TMP_Settings.defaultFontAsset;
            t.text = text;
            t.fontSize = size;
            t.color = color;
            t.alignment = align;
            t.fontStyle = style;
            if (height > 0f) go.AddComponent<LayoutElement>().preferredHeight = height;
            return t;
        }

        public static Button Button(string name, Transform parent, string label, float height = 64f)
        {
            var go = TMP_DefaultControls.CreateButton(TmpRes());
            go.name = name;
            go.transform.SetParent(parent, false);
            var img = go.GetComponent<Image>();
            img.color = new Color(1f, 1f, 1f, 0.08f);

            var btn = go.GetComponent<Button>();
            var colors = btn.colors;
            colors.normalColor = new Color(1f, 1f, 1f, 1f);
            colors.highlightedColor = Accent;
            colors.selectedColor = Accent;
            colors.pressedColor = Accent2;
            colors.disabledColor = new Color(1f, 1f, 1f, 0.3f);
            colors.colorMultiplier = 1.6f;
            btn.colors = colors;

            var t = go.GetComponentInChildren<TMP_Text>();
            t.text = label;
            t.fontSize = 30f;
            t.color = TextMain;
            t.fontStyle = FontStyles.Bold;
            t.alignment = TextAlignmentOptions.Left;
            t.margin = new Vector4(28f, 0f, 0f, 0f);

            go.AddComponent<LayoutElement>().preferredHeight = height;
            go.AddComponent<BelowTheCity.Audio.UISoundEmitter>();
            return btn;
        }

        public static Slider SliderRow(Transform parent, string label)
        {
            var row = Rect(label + " Row", parent, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            var h = row.gameObject.AddComponent<HorizontalLayoutGroup>();
            h.spacing = 24f;
            h.childAlignment = TextAnchor.MiddleLeft;
            h.childControlWidth = true;
            h.childControlHeight = true;
            h.childForceExpandWidth = false;
            row.gameObject.AddComponent<LayoutElement>().preferredHeight = 48f;

            var t = Text("Label", row, label, 26f, TextMain, TextAlignmentOptions.Left);
            t.gameObject.AddComponent<LayoutElement>().preferredWidth = 320f;

            var go = DefaultControls.CreateSlider(UguiRes());
            go.name = label + " Slider";
            go.transform.SetParent(row, false);
            var le = go.AddComponent<LayoutElement>();
            le.preferredWidth = 460f;
            le.preferredHeight = 28f;
            var fill = go.transform.Find("Fill Area/Fill");
            if (fill != null) fill.GetComponent<Image>().color = Accent;
            var colors = go.GetComponent<Slider>().colors;
            colors.selectedColor = Accent2;
            colors.highlightedColor = Accent2;
            go.GetComponent<Slider>().colors = colors;
            go.AddComponent<BelowTheCity.Audio.UISoundEmitter>();
            return go.GetComponent<Slider>();
        }

        public static Toggle ToggleRow(Transform parent, string label)
        {
            var row = Rect(label + " Row", parent, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            var h = row.gameObject.AddComponent<HorizontalLayoutGroup>();
            h.spacing = 24f;
            h.childAlignment = TextAnchor.MiddleLeft;
            h.childControlWidth = true;
            h.childControlHeight = true;
            h.childForceExpandWidth = false;
            row.gameObject.AddComponent<LayoutElement>().preferredHeight = 48f;

            var t = Text("Label", row, label, 26f, TextMain, TextAlignmentOptions.Left);
            t.gameObject.AddComponent<LayoutElement>().preferredWidth = 320f;

            var go = DefaultControls.CreateToggle(UguiRes());
            go.name = label + " Toggle";
            go.transform.SetParent(row, false);
            var legacyLabel = go.transform.Find("Label");
            if (legacyLabel != null) Object.DestroyImmediate(legacyLabel.gameObject); // TMP label is used instead
            var le = go.AddComponent<LayoutElement>();
            le.preferredWidth = 40f;
            le.preferredHeight = 40f;
            var colors = go.GetComponent<Toggle>().colors;
            colors.selectedColor = Accent2;
            colors.highlightedColor = Accent2;
            go.GetComponent<Toggle>().colors = colors;
            go.AddComponent<BelowTheCity.Audio.UISoundEmitter>();
            return go.GetComponent<Toggle>();
        }

        // ---------------- Composite panels shared by both scenes ----------------

        /// <summary>STİL panel: five world looks and five gun finishes as big buttons, right side of the screen.</summary>
        public static StylePicker StylePanel(Transform parent)
        {
            var panel = Panel("StylePanel", parent, PanelBg, new Vector2(1f, 0.5f), new Vector2(1f, 0.5f),
                new Vector2(-520f, -430f), new Vector2(-60f, 430f));
            Column(panel.gameObject, 6f, 24, TextAnchor.UpperLeft);
            Text("Title", panel.transform, "STİL", 40f, Accent, TextAlignmentOptions.Left, FontStyles.Bold, 52f);
            Text("LookHeader", panel.transform, "DÜNYA GÖRÜNÜMÜ", 22f, Accent2, TextAlignmentOptions.Left, FontStyles.Bold, 32f);
            string[] looks = { "Gün batımı", "Gündüz", "Gece", "Neon", "Sisli sabah" };
            var lookButtons = new Button[looks.Length];
            for (int i = 0; i < looks.Length; i++)
            {
                lookButtons[i] = Button("Look" + i, panel.transform, looks[i], 50f);
                lookButtons[i].GetComponentInChildren<TMP_Text>().fontSize = 24f;
            }
            Text("SkinHeader", panel.transform, "SİLAH KAPLAMASI", 22f, Accent2, TextAlignmentOptions.Left, FontStyles.Bold, 40f);
            string[] skins = { "Mat siyah", "Krom", "Altın", "Kamuflaj", "Neon mor" };
            var skinButtons = new Button[skins.Length];
            for (int i = 0; i < skins.Length; i++)
            {
                skinButtons[i] = Button("Skin" + i, panel.transform, skins[i], 50f);
                skinButtons[i].GetComponentInChildren<TMP_Text>().fontSize = 24f;
            }
            var summary = Text("Summary", panel.transform, "", 18f, new Color(1f, 1f, 1f, 0.6f), TextAlignmentOptions.Left, FontStyles.Italic, 34f);
            var picker = panel.gameObject.AddComponent<StylePicker>();
            EditorUtil.SetRefs(picker, "lookButtons", lookButtons);
            EditorUtil.SetRefs(picker, "skinButtons", skinButtons);
            EditorUtil.SetRef(picker, "summary", summary);
            return picker;
        }

        /// <summary>SİLAH DÜKKÂNI panel, left side of the pause screen: wallet, one button per offer, a status line.</summary>
        public static WeaponShop ShopPanel(Transform parent)
        {
            var panel = Panel("ShopPanel", parent, PanelBg, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f),
                new Vector2(60f, -380f), new Vector2(580f, 380f));
            Column(panel.gameObject, 8f, 24, TextAnchor.UpperLeft);
            Text("Title", panel.transform, "SİLAH DÜKKÂNI", 40f, Accent, TextAlignmentOptions.Left, FontStyles.Bold, 52f);
            var wallet = Text("Wallet", panel.transform, "İtibar: 0 ★", 28f, new Color(1f, 0.82f, 0.3f), TextAlignmentOptions.Left, FontStyles.Bold, 40f);
            var buttons = new Button[WeaponShop.Offers.Length];
            for (int i = 0; i < buttons.Length; i++)
            {
                buttons[i] = Button("Offer" + i, panel.transform, WeaponShop.Offers[i].name, 56f);
                buttons[i].GetComponentInChildren<TMP_Text>().fontSize = 24f;
            }
            var status = Text("Status", panel.transform, "", 18f, new Color(1f, 1f, 1f, 0.7f), TextAlignmentOptions.TopLeft, FontStyles.Italic, 70f);
            var shop = panel.gameObject.AddComponent<WeaponShop>();
            EditorUtil.SetRefs(shop, "buttons", buttons);
            EditorUtil.SetRef(shop, "wallet", wallet);
            EditorUtil.SetRef(shop, "status", status);
            return shop;
        }

        public static SettingsMenuController SettingsPanel(Transform canvas)
        {
            var panel = Panel("SettingsPanel", canvas, PanelBg, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                new Vector2(-860f, -400f), new Vector2(860f, 400f));
            Column(panel.gameObject, 10f, 36, TextAnchor.UpperLeft);
            Text("Title", panel.transform, "AYARLAR", 46f, Accent, TextAlignmentOptions.Left, FontStyles.Bold, 64f);

            // two columns: sound + controls on the left, camera + graphics on the right
            var cols = Rect("Columns", panel.transform, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            var h = cols.gameObject.AddComponent<HorizontalLayoutGroup>();
            h.spacing = 48f;
            h.childControlWidth = true;
            h.childControlHeight = true;
            h.childForceExpandWidth = true;
            h.childForceExpandHeight = false;
            cols.gameObject.AddComponent<LayoutElement>().preferredHeight = 560f;
            var left = Rect("Left", cols, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            Column(left.gameObject, 10f, 0, TextAnchor.UpperLeft);
            var right = Rect("Right", cols, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            Column(right.gameObject, 10f, 0, TextAnchor.UpperLeft);

            Text("SoundHeader", left, "SES", 26f, Accent2, TextAlignmentOptions.Left, FontStyles.Bold, 40f);
            var master = SliderRow(left, "Ana Ses");
            var music = SliderRow(left, "Müzik");
            var sfx = SliderRow(left, "Efektler");
            var env = SliderRow(left, "Ortam");
            Text("ControlHeader", left, "KONTROL", 26f, Accent2, TextAlignmentOptions.Left, FontStyles.Bold, 40f);
            var sens = SliderRow(left, "Fare Hassasiyeti");
            var invert = ToggleRow(left, "Y Eksenini Ters Çevir");

            Text("CameraHeader", right, "KAMERA", 26f, Accent2, TextAlignmentOptions.Left, FontStyles.Bold, 40f);
            var autoCam = ToggleRow(right, "Kamera Otomatik Takip");
            var shake = ToggleRow(right, "Kamera Sarsıntısı");
            Text("GraphicsHeader", right, "GÖRÜNTÜ", 26f, Accent2, TextAlignmentOptions.Left, FontStyles.Bold, 40f);
            var quality = SliderRow(right, "Grafik Kalitesi");
            var qualityLabel = Text("QualityValue", right, "Grafik: Yüksek", 22f, new Color(1f, 1f, 1f, 0.7f), TextAlignmentOptions.Left, FontStyles.Normal, 30f);
            var look = SliderRow(right, "Görünüm");
            var lookLabel = Text("LookValue", right, "Görünüm: Gün batımı", 22f, new Color(1f, 1f, 1f, 0.7f), TextAlignmentOptions.Left, FontStyles.Normal, 30f);
            var fps = ToggleRow(right, "FPS Göstergesi (F2)");
            var full = ToggleRow(right, "Tam Ekran");

            var back = Button("Back", panel.transform, "GERİ");

            var c = panel.gameObject.AddComponent<SettingsMenuController>();
            EditorUtil.SetRef(c, "masterSlider", master);
            EditorUtil.SetRef(c, "musicSlider", music);
            EditorUtil.SetRef(c, "sfxSlider", sfx);
            EditorUtil.SetRef(c, "environmentSlider", env);
            EditorUtil.SetRef(c, "sensitivitySlider", sens);
            EditorUtil.SetRef(c, "invertYToggle", invert);
            EditorUtil.SetRef(c, "autoCameraToggle", autoCam);
            EditorUtil.SetRef(c, "fullscreenToggle", full);
            EditorUtil.SetRef(c, "cameraShakeToggle", shake);
            EditorUtil.SetRef(c, "qualitySlider", quality);
            EditorUtil.SetRef(c, "qualityLabel", qualityLabel);
            EditorUtil.SetRef(c, "lookSlider", look);
            EditorUtil.SetRef(c, "lookLabel", lookLabel);
            EditorUtil.SetRef(c, "fpsToggle", fps);
            EditorUtil.SetRef(c, "backButton", back);
            panel.gameObject.SetActive(false);
            return c;
        }
    }
}
