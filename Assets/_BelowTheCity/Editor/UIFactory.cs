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
                new Vector2(-520f, -470f), new Vector2(-60f, 470f));
            Column(panel.gameObject, 5f, 20, TextAnchor.UpperLeft);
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
            Text("HeroHeader", panel.transform, "KARAKTER", 22f, Accent2, TextAlignmentOptions.Left, FontStyles.Bold, 36f);
            var glasses = Button("Glasses", panel.transform, "Gözlük: yok", 50f);
            glasses.GetComponentInChildren<TMP_Text>().fontSize = 24f;
            var summary = Text("Summary", panel.transform, "", 18f, new Color(1f, 1f, 1f, 0.6f), TextAlignmentOptions.Left, FontStyles.Italic, 30f);
            var picker = panel.gameObject.AddComponent<StylePicker>();
            EditorUtil.SetRef(picker, "glassesButton", glasses);
            EditorUtil.SetRefs(picker, "lookButtons", lookButtons);
            EditorUtil.SetRefs(picker, "skinButtons", skinButtons);
            EditorUtil.SetRef(picker, "summary", summary);
            return picker;
        }

        /// <summary>
        /// SİLAH DÜKKÂNI panel, left side of the pause screen: the itibar wallet, then a 2×3 grid of cards.
        /// Each card shows the item's 3D picture (UI/Shop, rendered in setup), its name and its price.
        /// </summary>
        public static WeaponShop ShopPanel(Transform parent)
        {
            var coin = AssetDatabase.LoadAssetAtPath<Sprite>(BTCAssetFactory.ShopCoinIcon);
            var panel = Panel("ShopPanel", parent, new Color(0.05f, 0.03f, 0.09f, 0.96f), new Vector2(0f, 0.5f), new Vector2(0f, 0.5f),
                new Vector2(24f, -445f), new Vector2(604f, 445f));
            Column(panel.gameObject, 10f, 22, TextAnchor.UpperLeft);
            Text("Title", panel.transform, "SİLAH DÜKKÂNI", 40f, Accent, TextAlignmentOptions.Left, FontStyles.Bold, 50f);

            var walletRow = Rect("Wallet", panel.transform, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            var wh = walletRow.gameObject.AddComponent<HorizontalLayoutGroup>();
            wh.spacing = 10f; wh.childAlignment = TextAnchor.MiddleLeft; wh.childControlWidth = true; wh.childControlHeight = true;
            wh.childForceExpandWidth = false;
            walletRow.gameObject.AddComponent<LayoutElement>().preferredHeight = 46f;
            Text("Label", walletRow, "İTİBAR", 24f, new Color(1f, 1f, 1f, 0.7f), TextAlignmentOptions.Left, FontStyles.Bold)
                .gameObject.AddComponent<LayoutElement>().preferredWidth = 100f;
            CoinImage(walletRow, coin, 40f);
            var wallet = Text("Amount", walletRow, "0", 34f, new Color(1f, 0.82f, 0.3f), TextAlignmentOptions.Left, FontStyles.Bold);
            wallet.gameObject.AddComponent<LayoutElement>().preferredWidth = 200f;

            var grid = Rect("Cards", panel.transform, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            var g = grid.gameObject.AddComponent<GridLayoutGroup>();
            g.cellSize = new Vector2(262f, 210f);
            g.spacing = new Vector2(14f, 14f);
            g.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
            g.constraintCount = 2;
            grid.gameObject.AddComponent<LayoutElement>().preferredHeight = 210f * 3f + 28f;

            int n = WeaponShop.Offers.Length;
            var buttons = new Button[n];
            var names = new TMP_Text[n];
            var prices = new TMP_Text[n];
            var pictures = new Image[n];
            for (int i = 0; i < n; i++)
            {
                var o = WeaponShop.Offers[i];
                var card = new GameObject("Card_" + o.item, typeof(RectTransform), typeof(Image), typeof(Button));
                card.transform.SetParent(grid, false);
                var bg = card.GetComponent<Image>();
                bg.color = new Color(0.13f, 0.1f, 0.19f, 1f);
                var btn = card.GetComponent<Button>();
                var colors = btn.colors;
                colors.normalColor = Color.white;
                colors.highlightedColor = new Color(1.6f, 1f, 1.3f);
                colors.selectedColor = new Color(1.6f, 1f, 1.3f);
                colors.pressedColor = Accent2;
                colors.disabledColor = new Color(0.6f, 0.6f, 0.65f, 1f);
                colors.colorMultiplier = 1.4f;
                btn.colors = colors;
                card.AddComponent<BelowTheCity.Audio.UISoundEmitter>();

                var pic = new GameObject("Picture", typeof(RectTransform), typeof(Image));
                pic.transform.SetParent(card.transform, false);
                var prt = (RectTransform)pic.transform;
                prt.anchorMin = new Vector2(0f, 0f); prt.anchorMax = new Vector2(1f, 1f);
                prt.offsetMin = new Vector2(8f, 62f); prt.offsetMax = new Vector2(-8f, -8f);
                var img = pic.GetComponent<Image>();
                img.sprite = AssetDatabase.LoadAssetAtPath<Sprite>($"{BTCAssetFactory.ShopIconFolder}/Icon_{BTCAssetFactory.ShopIconNames[i]}.png");
                img.preserveAspect = true;
                img.raycastTarget = false;
                pictures[i] = img;

                var name = Text("Name", card.transform, o.name, 21f, TextMain, TextAlignmentOptions.Left, FontStyles.Bold);
                Stretch(name.rectTransform, new Vector2(12f, 32f), new Vector2(-12f, -154f));
                names[i] = name;

                var priceRow = Rect("Price", card.transform, new Vector2(0f, 0f), new Vector2(1f, 0f), new Vector2(12f, 4f), new Vector2(-12f, 34f));
                var ph = priceRow.gameObject.AddComponent<HorizontalLayoutGroup>();
                ph.spacing = 6f; ph.childAlignment = TextAnchor.MiddleLeft; ph.childControlWidth = true; ph.childControlHeight = true;
                ph.childForceExpandWidth = false;
                CoinImage(priceRow, coin, 26f);
                var price = Text("Amount", priceRow, o.price.ToString(), 24f, new Color(1f, 0.82f, 0.3f), TextAlignmentOptions.Left, FontStyles.Bold);
                price.gameObject.AddComponent<LayoutElement>().preferredWidth = 120f;
                prices[i] = price;
                buttons[i] = btn;
            }

            var status = Text("Status", panel.transform, "", 19f, new Color(1f, 1f, 1f, 0.75f), TextAlignmentOptions.TopLeft, FontStyles.Italic, 60f);
            var shop = panel.gameObject.AddComponent<WeaponShop>();
            EditorUtil.SetRefs(shop, "buttons", buttons);
            EditorUtil.SetRefs(shop, "names", names);
            EditorUtil.SetRefs(shop, "prices", prices);
            EditorUtil.SetRefs(shop, "pictures", pictures);
            EditorUtil.SetRef(shop, "wallet", wallet);
            EditorUtil.SetRef(shop, "status", status);
            return shop;
        }

        /// <summary>
        /// Five gun picture slots (WeaponBar). Small: bottom of the HUD, read-only, keys 1-5.
        /// Big: "SİLAH SEÇ" cards at the bottom of the pause screen; a click picks the gun.
        /// </summary>
        public static WeaponBar WeaponBarPanel(Transform parent, bool big)
        {
            string[] names = { "Tabanca", "Tüfek", "Keskin", "Pompalı", "Makineli" };
            float cw = big ? 128f : 84f, ch = big ? 118f : 62f, gap = big ? 10f : 6f;
            float width = cw * 5f + gap * 4f;
            float top = big ? 228f : 100f;
            RectTransform root;
            Transform slotParent;
            Image chipIcon = null;
            TMP_Text chipLabel = null;
            GameObject slotsRoot = null;
            if (big)
            {
                root = Rect("WeaponPicker", parent, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f),
                    new Vector2(-width * 0.5f, 34f), new Vector2(width * 0.5f, top));
                slotParent = root;
            }
            else
            {
                // HUD: a small chip above the ammo counter (bottom right); T opens the five slots above it
                root = Rect("WeaponChip", parent, new Vector2(1f, 0f), new Vector2(1f, 0f), new Vector2(-300f, 126f), new Vector2(-40f, 186f));
                root.gameObject.AddComponent<Image>().color = new Color(0.05f, 0.03f, 0.09f, 0.75f);
                var iconGo = new GameObject("Icon", typeof(RectTransform), typeof(Image));
                iconGo.transform.SetParent(root, false);
                var irt = (RectTransform)iconGo.transform;
                irt.anchorMin = new Vector2(0f, 0f); irt.anchorMax = new Vector2(0f, 1f);
                irt.offsetMin = new Vector2(4f, 4f); irt.offsetMax = new Vector2(96f, -4f);
                chipIcon = iconGo.GetComponent<Image>();
                chipIcon.preserveAspect = true;
                chipIcon.raycastTarget = false;
                chipLabel = Text("Label", root, "", 20f, TextMain, TextAlignmentOptions.Left, FontStyles.Normal);
                Stretch(chipLabel.rectTransform, new Vector2(104f, 2f), new Vector2(-6f, -2f));
                chipLabel.raycastTarget = false;
                var slotsRt = Rect("Slots", root, new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-width, 8f), new Vector2(0f, 8f + ch + 34f));
                slotsRt.gameObject.AddComponent<Image>().color = new Color(0.05f, 0.03f, 0.09f, 0.85f);
                slotsRoot = slotsRt.gameObject;
                slotParent = slotsRt;
            }
            if (big)
            {
                var bg = root.gameObject.AddComponent<Image>();
                bg.color = new Color(0.05f, 0.03f, 0.09f, 0.96f);
            }
            var title = Text("Title", slotParent, big ? "SİLAH SEÇ" : "", big ? 26f : 20f, big ? Accent : TextMain, TextAlignmentOptions.Left, FontStyles.Bold);
            title.rectTransform.anchorMin = new Vector2(0f, 1f); title.rectTransform.anchorMax = new Vector2(1f, 1f);
            title.rectTransform.offsetMin = new Vector2(big ? 10f : 4f, big ? -40f : -30f); title.rectTransform.offsetMax = new Vector2(-4f, big ? -6f : 0f);
            title.raycastTarget = false;
            var trait = Text("Trait", slotParent, "", big ? 18f : 16f, Accent2, TextAlignmentOptions.Right, FontStyles.Italic);
            trait.rectTransform.anchorMin = new Vector2(0f, 1f); trait.rectTransform.anchorMax = new Vector2(1f, 1f);
            trait.rectTransform.offsetMin = new Vector2(4f, big ? -40f : -30f); trait.rectTransform.offsetMax = new Vector2(big ? -10f : -4f, big ? -6f : 0f);
            trait.raycastTarget = false;

            var slots = new Button[5];
            var frames = new Image[5];
            for (int i = 0; i < 5; i++)
            {
                var card = new GameObject("Slot" + (i + 1), typeof(RectTransform), typeof(Image), typeof(Button));
                card.transform.SetParent(slotParent, false);
                var rt = (RectTransform)card.transform;
                rt.anchorMin = rt.anchorMax = new Vector2(0f, 0f);
                rt.offsetMin = new Vector2(i * (cw + gap), big ? 8f : 0f);
                rt.offsetMax = rt.offsetMin + new Vector2(cw, ch);
                var frame = card.GetComponent<Image>();
                frame.color = new Color(0.13f, 0.1f, 0.19f, 0.85f);
                frame.raycastTarget = big;
                var btn = card.GetComponent<Button>();
                btn.interactable = big;
                if (big) card.AddComponent<BelowTheCity.Audio.UISoundEmitter>();

                var pic = new GameObject("Picture", typeof(RectTransform), typeof(Image));
                pic.transform.SetParent(card.transform, false);
                var prt = (RectTransform)pic.transform;
                prt.anchorMin = Vector2.zero; prt.anchorMax = Vector2.one;
                prt.offsetMin = new Vector2(3f, big ? 22f : 3f); prt.offsetMax = new Vector2(-3f, -3f);
                var img = pic.GetComponent<Image>();
                img.sprite = AssetDatabase.LoadAssetAtPath<Sprite>($"{BTCAssetFactory.ShopIconFolder}/Icon_W{i}.png");
                img.preserveAspect = true;
                img.raycastTarget = false;

                var key = Text("Key", card.transform, (i + 1).ToString(), big ? 20f : 16f, TextMain, TextAlignmentOptions.TopLeft, FontStyles.Bold);
                Stretch(key.rectTransform, new Vector2(6f, 2f), new Vector2(-4f, -3f));
                key.raycastTarget = false;
                if (big)
                {
                    var label = Text("Name", card.transform, names[i], 17f, TextMain, TextAlignmentOptions.Bottom, FontStyles.Bold);
                    Stretch(label.rectTransform, new Vector2(2f, 3f), new Vector2(-2f, -96f));
                    label.raycastTarget = false;
                }
                slots[i] = btn;
                frames[i] = frame;
            }
            var bar = root.gameObject.AddComponent<WeaponBar>();
            EditorUtil.SetRefs(bar, "slots", slots);
            EditorUtil.SetRefs(bar, "frames", frames);
            EditorUtil.SetRef(bar, "title", title);
            EditorUtil.SetRef(bar, "trait", trait);
            if (!big)
            {
                EditorUtil.SetRef(bar, "slotsRoot", slotsRoot);
                EditorUtil.SetRef(bar, "chipIcon", chipIcon);
                EditorUtil.SetRef(bar, "chipLabel", chipLabel);
                var icons = new Sprite[5];
                for (int i = 0; i < 5; i++) icons[i] = AssetDatabase.LoadAssetAtPath<Sprite>($"{BTCAssetFactory.ShopIconFolder}/Icon_W{i}.png");
                EditorUtil.SetRefs(bar, "icons", icons);
            }
            return bar;
        }

        private static void CoinImage(Transform parent, Sprite coin, float size)
        {
            var go = new GameObject("Coin", typeof(RectTransform), typeof(Image));
            go.transform.SetParent(parent, false);
            var img = go.GetComponent<Image>();
            img.sprite = coin;
            img.preserveAspect = true;
            img.raycastTarget = false;
            if (coin == null) img.color = new Color(1f, 0.78f, 0.25f);   // plain gold dot if the picture is missing
            var le = go.AddComponent<LayoutElement>();
            le.preferredWidth = size;
            le.preferredHeight = size;
        }

        private static void Stretch(RectTransform rt, Vector2 offsetMin, Vector2 offsetMax)
        {
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = offsetMin;
            rt.offsetMax = offsetMax;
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
