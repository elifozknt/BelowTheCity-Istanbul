using BelowTheCity.Combat;
using BelowTheCity.UI;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace BelowTheCity.EditorTools
{
    /// <summary>PART 8 HUD: crosshair + hit marker (centre), ammo (bottom-right, where the speedometer shows while driving),
    /// side-job panel (left) and reputation stars.</summary>
    internal static class CombatHUDBuilder
    {
        public static void Build(Canvas canvas, GameObject player)
        {
            var t = canvas.transform;
            var weapon = player.GetComponent<PlayerWeapon>();

            // ---- crosshair: 4 bars around the centre, gap = current spread
            var cross = UIFactory.Rect("Crosshair", t, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(-40f, -40f), new Vector2(40f, 40f));
            var bars = new Image[4];
            for (int i = 0; i < 4; i++)
            {
                bool vertical = i < 2;
                var bar = UIFactory.Panel("Bar" + i, cross, Color.white, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                    vertical ? new Vector2(-1.5f, -7f) : new Vector2(-7f, -1.5f), vertical ? new Vector2(1.5f, 7f) : new Vector2(7f, 1.5f));
                bar.raycastTarget = false;
                bars[i] = bar;
            }
            var dot = UIFactory.Panel("Dot", cross, new Color(1f, 1f, 1f, 0.9f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(-1.5f, -1.5f), new Vector2(1.5f, 1.5f));
            dot.raycastTarget = false;

            var hitRt = UIFactory.Rect("HitMarker", t, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(-14f, -14f), new Vector2(14f, 14f));
            var hit = UIFactory.Text("X", hitRt, "X", 30f, Color.white, TextAlignmentOptions.Center, FontStyles.Bold);
            Stretch(hit.rectTransform);
            hit.raycastTarget = false;
            hit.enabled = false;   // CombatHUD flashes it on a hit

            // ---- ammo
            var ammo = UIFactory.Text("Ammo", t, "12 / 60", 54f, UIFactory.TextMain, TextAlignmentOptions.BottomRight, FontStyles.Bold);
            ammo.rectTransform.anchorMin = ammo.rectTransform.anchorMax = new Vector2(1f, 0f);
            ammo.rectTransform.offsetMin = new Vector2(-380f, 40f);
            ammo.rectTransform.offsetMax = new Vector2(-40f, 120f);
            ammo.raycastTarget = false;

            var rep = UIFactory.Text("Reputation", t, "", 22f, new Color(1f, 0.82f, 0.3f), TextAlignmentOptions.BottomRight, FontStyles.Bold);
            rep.rectTransform.anchorMin = rep.rectTransform.anchorMax = new Vector2(1f, 0f);
            rep.rectTransform.offsetMin = new Vector2(-460f, 196f);
            rep.rectTransform.offsetMax = new Vector2(-40f, 230f);
            rep.raycastTarget = false;

            // ---- side-job panel (top-left, replaces the story objective while a job runs)
            var job = UIFactory.Panel("SideJobPanel", t, GameplayHUDBuilder.HudBg, new Vector2(0f, 1f), new Vector2(0f, 1f),
                new Vector2(24f, -184f), new Vector2(604f, -24f));   // same place as the story objective: one at a time
            job.raycastTarget = false;
            var title = UIFactory.Text("Title", job.transform, "YAN İŞ", 22f, new Color(1f, 0.8f, 0.25f), TextAlignmentOptions.TopLeft, FontStyles.Bold);
            Stretch(title.rectTransform, new Vector2(0f, 0.62f), Vector2.one, new Vector2(18f, 0f), new Vector2(-110f, -8f));
            var step = UIFactory.Text("Step", job.transform, "", 26f, UIFactory.TextMain, TextAlignmentOptions.TopLeft);
            Stretch(step.rectTransform, Vector2.zero, new Vector2(1f, 0.64f), new Vector2(18f, 8f), new Vector2(-18f, 0f));
            var timer = UIFactory.Text("Timer", job.transform, "", 30f, new Color(1f, 0.85f, 0.35f), TextAlignmentOptions.TopRight, FontStyles.Bold);
            Stretch(timer.rectTransform, new Vector2(0.7f, 0.6f), Vector2.one, Vector2.zero, new Vector2(-16f, -6f));
            job.gameObject.SetActive(false);

            // ---- PART 9: damage direction (4 red marks that turn towards the shooter)
            var dmgRoot = UIFactory.Rect("DamageIndicator", t, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(-1f, -1f), new Vector2(1f, 1f));
            var pivots = new RectTransform[4];
            var marks = new Graphic[4];
            for (int i = 0; i < 4; i++)
            {
                pivots[i] = UIFactory.Rect("Pivot" + i, dmgRoot, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero);
                var bar = UIFactory.Panel("Mark", pivots[i], new Color(1f, 0.12f, 0.1f, 0.85f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                    new Vector2(-46f, 150f), new Vector2(46f, 162f));
                bar.raycastTarget = false;
                bar.enabled = false;
                marks[i] = bar;
            }
            var indicator = canvas.gameObject.AddComponent<DamageIndicatorHUD>();
            EditorUtil.SetRef(indicator, "health", player.GetComponent<BelowTheCity.Player.PlayerHealth>());
            EditorUtil.SetRefs(indicator, "pivots", pivots);
            EditorUtil.SetRefs(indicator, "bars", marks);

            var remainingPanel = UIFactory.Panel("RemainingEnemies", t, GameplayHUDBuilder.HudBg, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f),
                new Vector2(-160f, -280f), new Vector2(160f, -236f));
            remainingPanel.raycastTarget = false;
            var remaining = UIFactory.Text("Text", remainingPanel.transform, "", 26f, new Color(1f, 0.45f, 0.4f), TextAlignmentOptions.Center, FontStyles.Bold);
            Stretch(remaining.rectTransform);
            remaining.raycastTarget = false;
            remainingPanel.gameObject.SetActive(false);

            // PART 10.5: markers for the last gunmen
            var markers = new RectTransform[3];
            var markerTexts = new TMP_Text[3];
            for (int i = 0; i < 3; i++)
            {
                var m = UIFactory.Rect("EnemyMarker" + i, t, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(-14f, -14f), new Vector2(14f, 14f));
                var img = m.gameObject.AddComponent<Image>();
                img.sprite = UnityEditor.AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/Knob.psd");
                img.color = new Color(1f, 0.2f, 0.15f, 0.95f);
                img.raycastTarget = false;
                var mt = UIFactory.Text("Dist", m, "", 16f, new Color(1f, 0.45f, 0.4f), TextAlignmentOptions.Top, FontStyles.Bold);
                mt.rectTransform.anchorMin = new Vector2(0.5f, 0f); mt.rectTransform.anchorMax = new Vector2(0.5f, 0f);
                mt.rectTransform.offsetMin = new Vector2(-50f, -24f); mt.rectTransform.offsetMax = new Vector2(50f, -2f);
                mt.raycastTarget = false;
                m.gameObject.SetActive(false);
                markers[i] = m;
                markerTexts[i] = mt;
            }

            var hud = canvas.gameObject.AddComponent<CombatHUD>();
            EditorUtil.SetRef(hud, "weapon", weapon);
            EditorUtil.SetRef(hud, "crosshair", cross);
            EditorUtil.SetRefs(hud, "crosshairBars", bars);
            EditorUtil.SetRef(hud, "hitMarker", hit);
            EditorUtil.SetRef(hud, "ammo", ammo);
            EditorUtil.SetRef(hud, "jobRoot", job.gameObject);
            EditorUtil.SetRef(hud, "jobTitle", title);
            EditorUtil.SetRef(hud, "jobStep", step);
            EditorUtil.SetRef(hud, "jobTimer", timer);
            EditorUtil.SetRef(hud, "reputation", rep);
            EditorUtil.SetRef(hud, "remainingText", remaining);
            EditorUtil.SetRef(hud, "remainingRoot", remainingPanel.gameObject);
            EditorUtil.SetRefs(hud, "enemyMarkers", markers);
            EditorUtil.SetRefs(hud, "enemyMarkerTexts", markerTexts);
        }

        private static void Stretch(RectTransform rt) => Stretch(rt, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
        private static void Stretch(RectTransform rt, Vector2 min, Vector2 max, Vector2 offMin, Vector2 offMax)
        {
            rt.anchorMin = min; rt.anchorMax = max; rt.offsetMin = offMin; rt.offsetMax = offMax;
        }
    }
}
