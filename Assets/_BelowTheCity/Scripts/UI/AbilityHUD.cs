using BelowTheCity.Abilities;
using BelowTheCity.Combat;
using BelowTheCity.Core;
using BelowTheCity.Player;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace BelowTheCity.UI
{
    /// <summary>PART 10: ability bar (dodge cooldown, focus meter, grenades), armor bar, weapon name, focus screen tint.</summary>
    public sealed class AbilityHUD : MonoBehaviour
    {
        [SerializeField] private PlayerAbilities abilities;
        [SerializeField] private PlayerHealth health;
        [SerializeField] private PlayerWeapon weapon;
        [SerializeField] private GameObject barRoot;
        [SerializeField] private Image dodgeFill;
        [SerializeField] private Image focusFill;
        [SerializeField] private TMP_Text grenadeText;
        [SerializeField] private Image armorFill;
        [SerializeField] private GameObject armorRoot;
        [SerializeField] private TMP_Text weaponText;
        [SerializeField] private Image focusTint;

        private int lastGrenades = -1, lastSlot = -1;
        private bool lastRifle;

        private void Update()
        {
            if (abilities != null && (abilities.Focusing || abilities.DodgeReady01 < 1f || (lastGrenades >= 0 && abilities.Grenades != lastGrenades))) HudCombat.Poke();
            bool show = HudCombat.Evaluate(weapon, health) && !PlayerLocator.IsDriving;
            if (barRoot != null && barRoot.activeSelf != show) barRoot.SetActive(show);
            if (weaponText != null && weaponText.gameObject.activeSelf != show) weaponText.gameObject.SetActive(show);
            if (abilities != null)
            {
                if (dodgeFill != null)
                {
                    dodgeFill.fillAmount = abilities.DodgeReady01;
                    dodgeFill.color = abilities.DodgeReady01 >= 1f ? new Color(0.35f, 1f, 0.9f) : new Color(0.35f, 0.5f, 0.55f);
                }
                if (focusFill != null)
                {
                    focusFill.fillAmount = abilities.Focus / PlayerAbilities.FocusMax;
                    focusFill.color = abilities.Focusing ? new Color(1f, 0.85f, 0.3f) : abilities.Focus >= 15f ? new Color(0.45f, 0.7f, 1f) : new Color(0.3f, 0.35f, 0.5f);
                }
                if (grenadeText != null && abilities.Grenades != lastGrenades)
                {
                    lastGrenades = abilities.Grenades;
                    grenadeText.text = $"×{lastGrenades}";
                }
                if (focusTint != null)
                {
                    float a = abilities.Focusing ? 0.16f : 0f;
                    var c = focusTint.color;
                    c.a = Mathf.MoveTowards(c.a, a, Time.unscaledDeltaTime * 0.6f);
                    focusTint.color = c;
                    focusTint.enabled = c.a > 0.001f;
                }
            }
            if (health != null && armorFill != null)
            {
                bool any = health.Armor > 0.5f;
                if (armorRoot != null && armorRoot.activeSelf != any) armorRoot.SetActive(any);
                armorFill.fillAmount = health.Armor / PlayerHealth.MaxArmor;
            }
            if (weapon != null && weaponText != null && (weapon.Slot != lastSlot || weapon.HasSecondary != lastRifle))
            {
                lastSlot = weapon.Slot;
                lastRifle = weapon.HasSecondary;
                string p = lastSlot == 0 ? "<color=#5FF0F5>[1] TABANCA</color>" : "[1] tabanca";
                string r = !lastRifle ? "<alpha=#55>[2] —<alpha=#FF>" : lastSlot == 1 ? "<color=#5FF0F5>[2] TÜFEK</color>" : "[2] tüfek";
                string k = !weapon.HasTertiary ? "" : lastSlot == 2 ? "   <color=#5FF0F5>[3] KESKİN NİŞANCI</color>" : "   [3] keskin nişancı";
                weaponText.text = p + "   " + r + k;
            }
        }
    }
}
