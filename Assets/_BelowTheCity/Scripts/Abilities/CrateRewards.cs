using System;
using System.Collections.Generic;
using BelowTheCity.Combat;
using BelowTheCity.Core;
using BelowTheCity.Player;
using BelowTheCity.SideJobs;
using UnityEngine;

namespace BelowTheCity.Abilities
{
    public enum Rarity { Common, Rare, Legendary }

    public enum RewardKind { Ammo, Grenades, Armor, Heal, Focus, Rifle, GoldenRounds, Reputation, FullKit }

    [Serializable]
    public struct CrateReward
    {
        public string name;
        public RewardKind kind;
        public int amount;
        public Rarity rarity;
        public CrateReward(string n, RewardKind k, int a, Rarity r) { name = n; kind = k; amount = a; rarity = r; }
    }

    /// <summary>PART 10: what a supply crate can give, and the roll (pure, EditMode-tested).</summary>
    public static class CrateRewards
    {
        public static readonly CrateReward[] Table =
        {
            new CrateReward("+24 Mermi", RewardKind.Ammo, 24, Rarity.Common),
            new CrateReward("+1 El Bombası", RewardKind.Grenades, 1, Rarity.Common),
            new CrateReward("+25 Zırh", RewardKind.Armor, 25, Rarity.Common),
            new CrateReward("İlk Yardım +40", RewardKind.Heal, 40, Rarity.Common),
            new CrateReward("+60 Mermi", RewardKind.Ammo, 60, Rarity.Rare),
            new CrateReward("+2 El Bombası", RewardKind.Grenades, 2, Rarity.Rare),
            new CrateReward("+60 Zırh", RewardKind.Armor, 60, Rarity.Rare),
            new CrateReward("Odak Dolumu", RewardKind.Focus, 100, Rarity.Rare),
            new CrateReward("TÜFEK", RewardKind.Rifle, 1, Rarity.Legendary),
            new CrateReward("ALTIN MERMİ (+%25 hasar)", RewardKind.GoldenRounds, 25, Rarity.Legendary),
            new CrateReward("TAM DONANIM", RewardKind.FullKit, 1, Rarity.Legendary),
            new CrateReward("+150 İtibar", RewardKind.Reputation, 150, Rarity.Legendary),
        };

        public static float Weight(Rarity r) => r == Rarity.Common ? 60f : r == Rarity.Rare ? 30f : 10f;

        public static Color ColorOf(Rarity r) =>
            r == Rarity.Common ? new Color(0.72f, 0.75f, 0.8f) : r == Rarity.Rare ? new Color(0.25f, 0.6f, 1f) : new Color(1f, 0.75f, 0.15f);

        public static string NameOf(Rarity r) => r == Rarity.Common ? "SIRADAN" : r == Rarity.Rare ? "NADİR" : "EFSANEVİ";

        /// <summary>
        /// Weighted roll. <paramref name="rarityRoll"/> and <paramref name="itemRoll"/> in [0,1).
        /// <paramref name="guaranteeRifle"/>: the first legendary is always the rifle (so the second weapon shows up early).
        /// </summary>
        public static CrateReward Roll(float rarityRoll, float itemRoll, bool guaranteeRifle, bool hasRifle)
        {
            float total = Weight(Rarity.Common) + Weight(Rarity.Rare) + Weight(Rarity.Legendary);
            float x = Mathf.Clamp01(rarityRoll) * total;
            Rarity r = x < Weight(Rarity.Common) ? Rarity.Common : x < Weight(Rarity.Common) + Weight(Rarity.Rare) ? Rarity.Rare : Rarity.Legendary;
            var pool = new List<CrateReward>();
            foreach (var c in Table)
                if (c.rarity == r && !(c.kind == RewardKind.Rifle && hasRifle)) pool.Add(c);
            if (r == Rarity.Legendary && guaranteeRifle && !hasRifle)
                foreach (var c in Table) if (c.kind == RewardKind.Rifle) return c;
            int i = Mathf.Clamp(Mathf.FloorToInt(Mathf.Clamp01(itemRoll) * pool.Count), 0, pool.Count - 1);
            return pool[i];
        }

        /// <summary>Gives the reward to the player.</summary>
        public static void Apply(CrateReward r)
        {
            var p = PlayerLocator.Player;
            if (p == null) return;
            var w = p.GetComponent<PlayerWeapon>();
            var h = p.GetComponent<PlayerHealth>();
            var ab = p.GetComponent<PlayerAbilities>();
            switch (r.kind)
            {
                case RewardKind.Ammo: if (w != null) w.AddAmmoAll(r.amount); break;
                case RewardKind.Grenades: if (ab != null) ab.AddGrenades(r.amount); break;
                case RewardKind.Armor: if (h != null) h.AddArmor(r.amount); break;
                case RewardKind.Heal: if (h != null) h.Heal(r.amount); break;
                case RewardKind.Focus: if (ab != null) ab.AddFocus(r.amount); break;
                case RewardKind.Rifle: if (w != null) w.UnlockSecondary(); break;
                case RewardKind.GoldenRounds: if (w != null) w.AddDamageBonus(r.amount / 100f); break;
                case RewardKind.Reputation: Reputation.Value += r.amount; break;
                case RewardKind.FullKit:
                    if (h != null) { h.Heal(999f); h.AddArmor(PlayerHealth.MaxArmor); }
                    if (w != null) w.AddAmmoAll(90);
                    if (ab != null) { ab.AddGrenades(3); ab.AddFocus(100f); }
                    break;
            }
        }
    }
}
