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

            // ---- Controls hint (bottom left)
            var hint = UIFactory.Text("ControlsHint", t,
                "<b>WASD</b> yürü • <b>Shift</b> koş • <b>Space</b> zıpla • <b>Fare/Touchpad/Oklar</b> kamera • <b>Tekerlek</b> yakınlaş • <b>E</b> etkileşim • <b>F</b> araç\n" +
                "<b>Sağ tık</b> nişan • <b>Sol tık</b> ateş/fırlat • <b>R</b> şarjör • <b>1/2</b> silah • <b>C</b> kaçış • <b>V</b> odak • <b>G</b> el bombası • <b>Q</b> tara • <b>Tab</b> telefon • <b>M</b> harita • <b>Esc</b> duraklat • Araçta: <b>W/S</b> gaz/fren • <b>A/D</b> yön • <b>Space</b> el freni • <b>H</b> korna • <b>Sol tık</b> camdan ateş • <b>R</b> devrilen aracı düzelt",
                20f, new Color(1f, 1f, 1f, 0.75f), TextAlignmentOptions.BottomLeft);
            Anchor(hint.rectTransform, new Vector2(0f, 0f), new Vector2(0.75f, 0f), new Vector2(40f, 24f), new Vector2(0f, 84f));
            hint.fontSize = 17f;
            hint.raycastTarget = false;
            hint.text += "  •  <b>F1</b> bu yardımı göster";
            hint.gameObject.AddComponent<HintFader>();   // PART 10: fades after 35 s (the ability bar sits there)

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

        private static void Anchor(RectTransform rt, Vector2 min, Vector2 max, Vector2? offMin = null, Vector2? offMax = null)
        {
            rt.anchorMin = min;
            rt.anchorMax = max;
            rt.offsetMin = offMin ?? Vector2.zero;
            rt.offsetMax = offMax ?? Vector2.zero;
        }
    }
}
