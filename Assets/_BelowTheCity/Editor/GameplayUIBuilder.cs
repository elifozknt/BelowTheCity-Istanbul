using BelowTheCity.UI;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

namespace BelowTheCity.EditorTools
{
    /// <summary>In-game canvas: speedometer HUD, controls hint, pause, settings, game over / victory.</summary>
    internal static class GameplayUIBuilder
    {
        public static Canvas Build(BTCAssets a, GameObject player, Vector3 mapCenter, float mapSize)
        {
            var canvas = UIFactory.Canvas("--- UI --- GameplayCanvas", 10);
            var t = canvas.transform;

            // ---- Speedometer (bottom right), event-driven
            var speedRoot = UIFactory.Panel("Speedometer", t, UIFactory.PanelBg, new Vector2(1f, 0f), new Vector2(1f, 0f),
                new Vector2(-380f, 40f), new Vector2(-40f, 190f));
            var speedLabel = UIFactory.Text("Speed", speedRoot.transform, "0", 72f, UIFactory.TextMain, TextAlignmentOptions.Right, FontStyles.Bold);
            Anchor(speedLabel.rectTransform, new Vector2(0f, 0.35f), new Vector2(0.72f, 1f));
            var unit = UIFactory.Text("Unit", speedRoot.transform, "km/s", 26f, UIFactory.Accent, TextAlignmentOptions.Left);
            Anchor(unit.rectTransform, new Vector2(0.75f, 0.4f), new Vector2(1f, 0.8f));
            var barBg = UIFactory.Panel("BarBg", speedRoot.transform, new Color(1f, 1f, 1f, 0.1f), new Vector2(0.06f, 0.14f), new Vector2(0.94f, 0.28f), Vector2.zero, Vector2.zero);
            var fill = UIFactory.Panel("BarFill", barBg.transform, UIFactory.Accent2, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            fill.type = Image.Type.Filled;
            fill.fillMethod = Image.FillMethod.Horizontal;
            fill.fillAmount = 0f;
            var hud = canvas.gameObject.AddComponent<SpeedometerHUD>();
            EditorUtil.SetRef(hud, "speedChannel", a.SpeedChannel);
            EditorUtil.SetRef(hud, "drivingChannel", a.DrivingChannel);
            EditorUtil.SetRef(hud, "root", speedRoot.gameObject);
            EditorUtil.SetRef(hud, "speedLabel", speedLabel);
            EditorUtil.SetRef(hud, "speedFill", fill);
            speedRoot.gameObject.SetActive(false);

            // ---- Controls card (left, above the health panel): only the keys for the current situation
            var card = UIFactory.Panel("ControlsCard", t, GameplayHUDBuilder.HudBg, Vector2.zero, Vector2.zero, new Vector2(24f, 190f), new Vector2(424f, 610f));
            card.raycastTarget = false;
            var cardText = UIFactory.Text("Keys", card.transform, "", 22f, UIFactory.TextMain, TextAlignmentOptions.TopLeft);
            Anchor(cardText.rectTransform, Vector2.zero, Vector2.one, new Vector2(20f, 12f), new Vector2(-16f, -14f));
            cardText.lineSpacing = 12f;
            cardText.raycastTarget = false;
            var cardGroup = card.gameObject.AddComponent<CanvasGroup>();
            cardGroup.blocksRaycasts = false;
            cardGroup.interactable = false;
            var hint = card.gameObject.AddComponent<HintFader>();
            EditorUtil.SetRef(hint, "label", cardText);
            EditorUtil.SetString(hint, "onFootText", OnFootKeys);
            EditorUtil.SetString(hint, "drivingText", Keys("ARAÇTA", "W / S|Gaz / fren, geri", "A / D|Sağa sola dön", "Fare|Etrafa bak", "Space|El freni", "Sol tık|Camdan ateş et", "R|Ters dönen aracı düzelt", "F|Dur ve in"));
            EditorUtil.SetString(hint, "fightText", Keys("ÇATIŞMADA", "Sağ tık|Nişan al", "Sol tık|Ateş et", "R|Şarjör değiştir", "C|Yuvarlan", "G|El bombası", "V|Zamanı yavaşlat", "1 – 5 / T|Silah değiştir / silahları gör", "B|Yumruk (mermisiz)", "K|Silah dükkânı"));
            UIFactory.WeaponBarPanel(t, false);   // small chip bottom right: the gun in hand; T opens all five
            var f1 = UIFactory.Text("F1Hint", t, "<b>F1</b>  tuşlar", 18f, new Color(1f, 1f, 1f, 0.6f), TextAlignmentOptions.BottomLeft);
            Anchor(f1.rectTransform, Vector2.zero, Vector2.zero, new Vector2(440f, 26f), new Vector2(600f, 56f));
            f1.raycastTarget = false;

            // ---- PART 2 HUD (mission, minimap, GPS, phone, prompts...)
            GameplayHUDBuilder.Build(a, canvas, player, mapCenter, mapSize);
            CombatHUDBuilder.Build(canvas, player);   // PART 8: crosshair, ammo, side jobs, reputation
            AbilityHUDBuilder.Build(canvas, player);  // PART 10: abilities, armor, weapon slots, crate reel
            ChapterBuilder.BuildGameplayHUD(a, canvas);   // PART 5: chapter card, step list, sat-nav, countdown

            // ---- Pause menu
            var pauseRoot = UIFactory.FullScreen("PauseRoot", t);
            var dim = pauseRoot.gameObject.AddComponent<Image>();
            dim.color = new Color(0.02f, 0.01f, 0.05f, 0.6f);
            var pausePanel = UIFactory.Panel("PausePanel", pauseRoot, UIFactory.PanelBg, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                new Vector2(-340f, -300f), new Vector2(340f, 300f));
            UIFactory.Column(pausePanel.gameObject, 14f, 40);
            UIFactory.Text("Title", pausePanel.transform, "DURAKLATILDI", 46f, UIFactory.Accent, TextAlignmentOptions.Left, FontStyles.Bold, 70f);
            var resume = UIFactory.Button("Resume", pausePanel.transform, "DEVAM ET");
            var settingsBtn = UIFactory.Button("Settings", pausePanel.transform, "AYARLAR");
            var restart = UIFactory.Button("Restart", pausePanel.transform, "KONTROL NOKTASINDAN BAŞLA");
            var menu = UIFactory.Button("MainMenu", pausePanel.transform, "ANA MENÜ");
            var quit = UIFactory.Button("Quit", pausePanel.transform, "OYUNDAN ÇIK");

            UIFactory.StylePanel(pauseRoot);
            UIFactory.ShopPanel(pauseRoot);   // K opens the pause screen with the shop on the left
            UIFactory.WeaponBarPanel(pauseRoot, true);   // SİLAH SEÇ: click a gun, continue with it   // same STİL panel beside the pause menu
            var settings = UIFactory.SettingsPanel(t);

            var pause = canvas.gameObject.AddComponent<PauseMenuController>();
            EditorUtil.SetRef(pause, "root", pauseRoot.gameObject);
            EditorUtil.SetRef(pause, "settingsPanel", settings);
            EditorUtil.SetRef(pause, "resumeButton", resume);
            EditorUtil.SetRef(pause, "settingsButton", settingsBtn);
            EditorUtil.SetRef(pause, "restartButton", restart);
            EditorUtil.SetRef(pause, "mainMenuButton", menu);
            EditorUtil.SetRef(pause, "quitButton", quit);

            // ---- End screen (Game Over / Victory)
            var endRoot = UIFactory.FullScreen("EndScreenRoot", t);
            endRoot.gameObject.AddComponent<Image>().color = new Color(0.03f, 0.01f, 0.06f, 0.85f);
            var endCol = UIFactory.Rect("Column", endRoot, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(-500f, -220f), new Vector2(500f, 220f));
            UIFactory.Column(endCol.gameObject, 18f, 20, TextAnchor.MiddleCenter);
            var title = UIFactory.Text("Title", endCol, "YAKALANDIN", 64f, UIFactory.Accent, TextAlignmentOptions.Center, FontStyles.Bold, 90f);
            var sub = UIFactory.Text("Subtitle", endCol, "", 28f, UIFactory.TextMain, TextAlignmentOptions.Center, FontStyles.Italic, 60f);
            var endRestart = UIFactory.Button("Restart", endCol, "TEKRAR DENE");
            var endMenu = UIFactory.Button("MainMenu", endCol, "ANA MENÜ");
            var end = canvas.gameObject.AddComponent<EndScreenController>();
            EditorUtil.SetRef(end, "root", endRoot.gameObject);
            EditorUtil.SetRef(end, "title", title);
            EditorUtil.SetRef(end, "subtitle", sub);
            EditorUtil.SetRef(end, "restartButton", endRestart);
            EditorUtil.SetRef(end, "mainMenuButton", endMenu);

            UIFactory.EnsureEventSystem();
            return canvas;
        }

        /// <summary>"Key|what it does" lines in two columns.</summary>
        /// <summary>PART 15: the explorer moves are listed here too (also written into the existing scenes by StreetLifeBuilder).</summary>
        internal static string OnFootKeys => Keys("YÜRÜRKEN", "W A S D|Yürü", "Shift|Basılı tut: koş", "Space|Zıpla, havada bir daha", "Space tut|Havada süzül", "Z|Kanca", "H|Yankı görüşü", "N|El feneri",
            "X|Eğil / havada çakıl", "E|Konuş / kullan", "F|Araca bin", "M|Harita", "L|Görünümü değiştir");

        private static string Keys(string title, params string[] rows)
        {
            var sb = new System.Text.StringBuilder($"<size=85%><color=#FF739E><b>{title}</b></color></size>");
            foreach (var row in rows)
            {
                var parts = row.Split('|');
                sb.Append($"\n<b>{parts[0]}</b><pos=34%>{parts[1]}");
            }
            return sb.ToString();
        }

        private static void Anchor(RectTransform rt, Vector2 min, Vector2 max, Vector2? offMin = null, Vector2? offMax = null)
        {
            rt.anchorMin = min;
            rt.anchorMax = max;
            rt.offsetMin = offMin ?? Vector2.zero;
            rt.offsetMax = offMax ?? Vector2.zero;
        }
    }
}
