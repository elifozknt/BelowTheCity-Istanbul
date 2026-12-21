using BelowTheCity.Abilities;
using BelowTheCity.Audio;
using BelowTheCity.Combat;
using BelowTheCity.Core;
using BelowTheCity.Player;
using BelowTheCity.SideJobs;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace BelowTheCity.UI
{
    /// <summary>
    /// SİLAH DÜKKÂNI (K, or the pause screen). Pays with itibar, which side jobs, crates and defeated
    /// enemies (+25) give. Each card (a picture of the item, its name and price) buys one item;
    /// cards you cannot afford are dimmed.
    /// </summary>
    public sealed class WeaponShop : MonoBehaviour
    {
        public enum Item { Rifle, Ammo, Grenades, Armor, Medkit, GoldenRounds }

        public struct Offer
        {
            public Item item;
            public string name;
            public int price;
            public Offer(Item i, string n, int p) { item = i; name = n; price = p; }
        }

        public static readonly Offer[] Offers =
        {
            new Offer(Item.Rifle, "Tüfek", 300),
            new Offer(Item.Ammo, "Cephane +60", 80),
            new Offer(Item.Grenades, "El bombası ×2", 100),
            new Offer(Item.Armor, "Zırh +50", 120),
            new Offer(Item.Medkit, "İlk yardım +50 can", 100),
            new Offer(Item.GoldenRounds, "Altın mermi +%15 hasar", 250),
        };

        [SerializeField] private Button[] buttons;
        [SerializeField] private TMP_Text[] names;
        [SerializeField] private TMP_Text[] prices;
        [SerializeField] private Image[] pictures;
        [SerializeField] private TMP_Text wallet;
        [SerializeField] private TMP_Text status;

        private void Awake()
        {
            for (int i = 0; i < buttons.Length && i < Offers.Length; i++)
            {
                int index = i;
                if (buttons[i] != null) buttons[i].onClick.AddListener(() => Buy(index));
            }
        }

        private void OnEnable()
        {
            if (status != null) status.text = "Bir karta tıkla, satın al. İtibar: yan işler, sandıklar, her düşman +25.";
            Refresh();
        }

        private static PlayerWeapon Weapon => PlayerLocator.Player != null ? PlayerLocator.Player.GetComponent<PlayerWeapon>() : null;

        /// <summary>Rifle becomes "Tüfek şarjörü" once owned (the same unlock call gives two magazines).</summary>
        private static string NameOf(Offer o)
        {
            if (o.item == Item.Rifle && Weapon != null && Weapon.HasSecondary) return "Tüfek şarjörü ×2";
            return o.name;
        }

        private void Buy(int index)
        {
            var o = Offers[index];
            var p = PlayerLocator.Player;
            if (p == null) { Say("Dükkân sadece oyun içinde açık."); return; }
            if (Reputation.Value < o.price) { Say($"Yetersiz itibar: {o.price} gerekli."); Sfx.Play2D(SoundId.EmptyClick); return; }

            var w = p.GetComponent<PlayerWeapon>();
            var h = p.GetComponent<PlayerHealth>();
            var ab = p.GetComponent<PlayerAbilities>();
            switch (o.item)
            {
                case Item.Rifle: if (w == null) return; w.UnlockSecondary(); break;
                case Item.Ammo: if (w == null) return; w.AddAmmoAll(60); break;
                case Item.Grenades: if (ab == null) return; ab.AddGrenades(2); break;
                case Item.Armor: if (h == null) return; h.AddArmor(50f); break;
                case Item.Medkit: if (h == null) return; h.Heal(50f); break;
                case Item.GoldenRounds: if (w == null) return; w.AddDamageBonus(0.15f); break;
            }
            Reputation.Value -= o.price;
            Sfx.Play2D(SoundId.Pickup, 0.8f);
            Say($"Satın alındı: {NameOf(o)}  (−{o.price} itibar)");
            Refresh();
        }

        private void Say(string text)
        {
            if (status != null) status.text = text;
        }

        private void Refresh()
        {
            int money = Reputation.Value;
            if (wallet != null) wallet.text = money.ToString();
            for (int i = 0; i < buttons.Length && i < Offers.Length; i++)
            {
                if (buttons[i] == null) continue;
                var o = Offers[i];
                bool affordable = money >= o.price && PlayerLocator.Player != null;
                buttons[i].interactable = affordable;
                if (names != null && i < names.Length && names[i] != null) names[i].text = NameOf(o);
                if (prices != null && i < prices.Length && prices[i] != null)
                    prices[i].color = affordable ? new Color(1f, 0.82f, 0.3f) : new Color(1f, 0.4f, 0.4f);
                if (prices != null && i < prices.Length && prices[i] != null) prices[i].text = o.price.ToString();
                if (pictures != null && i < pictures.Length && pictures[i] != null)
                    pictures[i].color = affordable ? Color.white : new Color(0.45f, 0.45f, 0.5f);
            }
        }
    }
}
