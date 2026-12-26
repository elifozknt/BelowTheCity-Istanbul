using BelowTheCity.Combat;
using BelowTheCity.Core;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace BelowTheCity.UI
{
    /// <summary>
    /// The five guns as picture slots. Two copies: on the HUD a small chip (picture + name of the gun in hand)
    /// that T opens into the five slots for a few seconds (keys 1-5 pick), and big "SİLAH SEÇ" cards on the
    /// pause screen, where a click picks the gun you continue with.
    /// </summary>
    public sealed class WeaponBar : MonoBehaviour
    {
        [SerializeField] private Button[] slots;
        [SerializeField] private Image[] frames;
        [SerializeField] private TMP_Text title;
        [SerializeField] private TMP_Text trait;
        [Header("HUD chip (leave empty for the pause cards)")]
        [SerializeField] private GameObject slotsRoot;
        [SerializeField] private Image chipIcon;
        [SerializeField] private TMP_Text chipLabel;
        [SerializeField] private Sprite[] icons;
        [SerializeField, Min(0.5f)] private float openSeconds = 3.5f;

        private float closeAt = -1f;
        private BelowTheCity.Input.PlayerInputReader input;

        private static readonly Color On = new Color(1f, 0.45f, 0.62f, 0.95f);
        private static readonly Color Off = new Color(0.13f, 0.1f, 0.19f, 0.85f);

        private PlayerWeapon weapon;
        private Vector2 restPosition;
        private bool lifted;

        private void Awake()
        {
            for (int i = 0; i < slots.Length; i++)
            {
                int index = i;
                if (slots[i] != null) slots[i].onClick.AddListener(() => Pick(index));
            }
        }

        private void OnEnable() => Refresh();

        private void OnDisable()
        {
            if (weapon != null) weapon.WeaponChanged -= Refresh;
            if (input != null) input.WeaponMenuPressed -= Toggle;
            weapon = null;
            input = null;
        }

        private void Update()
        {
            if (slotsRoot != null && closeAt > 0f && Time.unscaledTime > closeAt) SetOpen(false);
            Lift(PlayerLocator.IsDriving);
            if (weapon != null) return;
            var p = PlayerLocator.Player;
            if (p == null) return;
            weapon = p.GetComponent<PlayerWeapon>();
            if (weapon == null) return;
            weapon.WeaponChanged += Refresh;
            if (slotsRoot != null)
            {
                input = p.GetComponent<BelowTheCity.Input.PlayerInputReader>();
                if (input != null) input.WeaponMenuPressed += Toggle;
                SetOpen(false);
            }
            Refresh();
        }

        /// <summary>HUD chip only: above the speedometer while driving or flying.</summary>
        private void Lift(bool up)
        {
            if (slotsRoot == null || up == lifted) return;
            var rect = (RectTransform)transform;
            if (up) restPosition = rect.anchoredPosition;
            rect.anchoredPosition = up ? restPosition + new Vector2(0f, 150f) : restPosition;
            lifted = up;
        }

        private void Toggle() => SetOpen(slotsRoot != null && !slotsRoot.activeSelf);

        private void SetOpen(bool open)
        {
            if (slotsRoot == null) return;
            slotsRoot.SetActive(open);
            closeAt = open ? Time.unscaledTime + openSeconds : -1f;
        }

        private void Pick(int index)
        {
            if (weapon == null) return;
            weapon.SelectSlot(index);
            Refresh();
        }

        private void Refresh()
        {
            if (weapon == null) return;
            int current = weapon.Slot;
            for (int i = 0; i < slots.Length; i++)
            {
                bool owned = weapon.Owns(i);
                if (slots[i] != null) slots[i].gameObject.SetActive(owned);
                if (frames != null && i < frames.Length && frames[i] != null) frames[i].color = i == current ? On : Off;
            }
            var def = weapon.DefOf(current);
            if (def == null) return;
            if (chipIcon != null && icons != null && current < icons.Length) chipIcon.sprite = icons[current];
            if (chipLabel != null) chipLabel.text = $"<b>{current + 1}</b>  {def.displayName}\n<size=70%><alpha=#AA>T: silahlar</size>";
            if (slotsRoot != null && slotsRoot.activeSelf) closeAt = Time.unscaledTime + openSeconds;   // picking keeps it open a moment
            if (title != null) title.text = $"{current + 1}  {def.displayName}";
            if (trait != null) trait.text = def.trait;
        }
    }
}
