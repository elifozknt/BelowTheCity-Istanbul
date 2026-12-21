using BelowTheCity.World;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace BelowTheCity.UI
{
    /// <summary>
    /// The visible STİL panel (main menu and pause): one button per world look and per gun finish.
    /// The selected button is highlighted; the choice is applied at once and saved.
    /// </summary>
    public sealed class StylePicker : MonoBehaviour
    {
        [SerializeField] private Button[] lookButtons;
        [SerializeField] private Button[] skinButtons;
        [SerializeField] private TMP_Text summary;
        [Tooltip("Puts the hero's sunglasses on / takes them off (AccessoryToggle).")]
        [SerializeField] private Button glassesButton;

        private static readonly Color Selected = new Color(1f, 0.45f, 0.62f, 0.55f);
        private static readonly Color Normal = new Color(1f, 1f, 1f, 0.08f);

        private void Awake()
        {
            for (int i = 0; i < lookButtons.Length; i++)
            {
                int index = i;
                if (lookButtons[i] != null) lookButtons[i].onClick.AddListener(() => { WorldLook.Select(index); Refresh(); });
            }
            for (int i = 0; i < skinButtons.Length; i++)
            {
                int index = i;
                if (skinButtons[i] != null) skinButtons[i].onClick.AddListener(() => { GunSkin.Select(index); Refresh(); });
            }
        }

        private void Start()
        {
            if (glassesButton != null)
                glassesButton.onClick.AddListener(() =>
                {
                    BelowTheCity.Character.AccessoryToggle.GlassesOn = !BelowTheCity.Character.AccessoryToggle.GlassesOn;
                    Refresh();
                });
        }

        private void OnEnable()
        {
            WorldLook.Changed += OnChanged;
            Refresh();
        }

        private void OnDisable() => WorldLook.Changed -= OnChanged;

        private void OnChanged(int _) => Refresh();

        private void Refresh()
        {
            Paint(lookButtons, WorldLook.Current);
            Paint(skinButtons, GunSkin.Current);
            if (glassesButton != null)
            {
                bool on = BelowTheCity.Character.AccessoryToggle.GlassesOn;
                var label = glassesButton.GetComponentInChildren<TMP_Text>();
                if (label != null) label.text = on ? "Gözlük: takılı  (çıkar)" : "Gözlük: yok  (tak)";
                if (glassesButton.targetGraphic != null) glassesButton.targetGraphic.color = on ? Selected : Normal;
            }
            if (summary != null) summary.text = $"Görünüm: {WorldLook.CurrentName}   •   Silah: {GunSkin.CurrentName}";
        }

        private static void Paint(Button[] buttons, int selected)
        {
            for (int i = 0; i < buttons.Length; i++)
                if (buttons[i] != null && buttons[i].targetGraphic != null)
                    buttons[i].targetGraphic.color = i == selected ? Selected : Normal;
        }
    }
}
