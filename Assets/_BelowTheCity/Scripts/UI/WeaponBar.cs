using BelowTheCity.Combat;
using BelowTheCity.Core;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace BelowTheCity.UI
{
    /// <summary>
    /// The five guns as picture slots. Two copies: a small bar at the bottom of the HUD (shows the gun in hand,
    /// keys 1-5) and big "SİLAH SEÇ" cards on the pause screen, where a click picks the gun you continue with.
    /// </summary>
    public sealed class WeaponBar : MonoBehaviour
    {
        [SerializeField] private Button[] slots;
        [SerializeField] private Image[] frames;
        [SerializeField] private TMP_Text title;
        [SerializeField] private TMP_Text trait;

        private static readonly Color On = new Color(1f, 0.45f, 0.62f, 0.95f);
        private static readonly Color Off = new Color(0.13f, 0.1f, 0.19f, 0.85f);

        private PlayerWeapon weapon;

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
        }

        private void Update()
        {
            if (weapon != null) return;
            var p = PlayerLocator.Player;
            if (p == null) return;
            weapon = p.GetComponent<PlayerWeapon>();
            if (weapon == null) return;
            weapon.WeaponChanged += Refresh;
            Refresh();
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
            if (title != null) title.text = $"{current + 1}  {def.displayName}";
            if (trait != null) trait.text = def.trait;
        }
    }
}
