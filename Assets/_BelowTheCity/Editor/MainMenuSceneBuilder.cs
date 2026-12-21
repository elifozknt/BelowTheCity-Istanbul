using BelowTheCity.UI;
using TMPro;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace BelowTheCity.EditorTools
{
    /// <summary>Main menu with a live sunset backdrop (quay, Galata greybox, far shore, bridge).</summary>
    internal static class MainMenuSceneBuilder
    {
        public static void Build(BTCAssets a)
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var rng = new System.Random(34);
            SceneCommon.ResetBudgets(neonLights: 4);

            var env = EditorUtil.Empty("--- ENVIRONMENT ---", null).transform;
            var lighting = EditorUtil.Empty("--- LIGHTING ---", null).transform;

            SceneCommon.SunsetLighting(a, lighting);
            SceneCommon.GlobalVolume(a, lighting);
            SceneCommon.Backdrop(a, env, 3);

            // Foreground quay
            EditorUtil.Box("Quay", env, new Vector3(0f, -0.5f, 0f), new Vector3(140f, 1f, 80f), a.M("Quay_Stone"));
            EditorUtil.Box("QuayWall", env, new Vector3(0f, -0.8f, 40.5f), new Vector3(140f, 1.7f, 1f), a.M("Quay_Stone"));
            EditorUtil.Box("Railing", env, new Vector3(0f, 1.0f, 39.8f), new Vector3(140f, 0.06f, 0.06f), a.M("Metal_Dark"), false);
            for (float x = -40f; x <= 40f; x += 10f) SceneCommon.Palm(a, env, new Vector3(x, 0f, 34f), rng);
            for (float x = -30f; x <= 30f; x += 20f) SceneCommon.StreetLamp(a, env, new Vector3(x, 0f, 37f), Vector3.back);
            SceneCommon.GalataTower(a, env, new Vector3(28f, 0f, 8f));
            SceneCommon.NeonSign(a, env, new Vector3(-12f, 3f, 30f), new Vector3(0.3f, 0f, -1f), "BALIK EKMEK", 2, 4f, 1f);

            var camPos = new Vector3(-6f, 2.4f, 18f);
            SceneCommon.MainCamera(env, camPos, Quaternion.LookRotation(new Vector3(0.55f, 0.12f, 1f)), false);

            // ---- UI
            var canvas = UIFactory.Canvas("MenuCanvas");
            var t = canvas.transform;

            var main = UIFactory.Panel("MainPanel", t, new Color(0.04f, 0.02f, 0.08f, 0.55f), new Vector2(0f, 0f), new Vector2(0f, 1f),
                new Vector2(80f, 80f), new Vector2(720f, -80f));
            UIFactory.Column(main.gameObject, 14f, 48, TextAnchor.MiddleLeft);
            UIFactory.Text("Title", main.transform, "BELOW THE CITY", 78f, UIFactory.TextMain, TextAlignmentOptions.Left, FontStyles.Bold, 96f);
            UIFactory.Text("Subtitle", main.transform, "İSTANBUL", 46f, UIFactory.Accent, TextAlignmentOptions.Left, FontStyles.Bold, 60f);
            UIFactory.Text("Slogan", main.transform, "Every city has another city beneath it.", 26f, UIFactory.Accent2, TextAlignmentOptions.Left, FontStyles.Italic, 60f);
            var newGame = UIFactory.Button("NewGame", main.transform, "YENİ OYUN");
            var cont = UIFactory.Button("Continue", main.transform, "DEVAM ET");
            var settingsBtn = UIFactory.Button("Settings", main.transform, "AYARLAR");
            var creditsBtn = UIFactory.Button("Credits", main.transform, "EMEĞİ GEÇENLER");
            var quit = UIFactory.Button("Quit", main.transform, "ÇIKIŞ");
            var chapterMenu = ChapterBuilder.BuildChapterMenu(t, main.transform);   // PART 5
            UIFactory.Text("Build", main.transform, "v1.0 • 5 bölüm", 18f, new Color(1f, 1f, 1f, 0.45f), TextAlignmentOptions.Left, FontStyles.Normal, 40f);

            UIFactory.StylePanel(t);   // world look + gun finish, always visible on the menu
            var settings = UIFactory.SettingsPanel(t);

            var creditsPanel = UIFactory.Panel("CreditsPanel", t, UIFactory.PanelBg, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                new Vector2(-560f, -400f), new Vector2(560f, 400f));
            UIFactory.Column(creditsPanel.gameObject, 14f, 40, TextAnchor.UpperLeft);
            UIFactory.Text("Title", creditsPanel.transform, "EMEĞİ GEÇENLER", 46f, UIFactory.Accent, TextAlignmentOptions.Left, FontStyles.Bold, 70f);
            var body = UIFactory.Text("Body", creditsPanel.transform, "", 22f, UIFactory.TextMain, TextAlignmentOptions.TopLeft, FontStyles.Normal, 540f);
            var back = UIFactory.Button("Back", creditsPanel.transform, "GERİ");
            var credits = creditsPanel.gameObject.AddComponent<CreditsPanel>();
            EditorUtil.SetRef(credits, "creditsText", a.Credits);
            EditorUtil.SetRef(credits, "body", body);
            EditorUtil.SetRef(credits, "backButton", back);
            creditsPanel.gameObject.SetActive(false);

            var controller = canvas.gameObject.AddComponent<MainMenuController>();
            EditorUtil.SetRef(controller, "mainPanel", main.gameObject);
            EditorUtil.SetRef(controller, "settingsPanel", settings);
            EditorUtil.SetRef(controller, "creditsPanel", credits);
            EditorUtil.SetRef(controller, "newGameButton", newGame);
            EditorUtil.SetRef(controller, "continueButton", cont);
            EditorUtil.SetRef(controller, "settingsButton", settingsBtn);
            EditorUtil.SetRef(controller, "creditsButton", creditsBtn);
            EditorUtil.SetRef(controller, "quitButton", quit);
            EditorUtil.SetRef(controller, "chapterPanel", chapterMenu.panel);
            EditorUtil.SetRef(controller, "chaptersButton", chapterMenu.openButton);

            UIFactory.EnsureEventSystem();
            EditorUtil.MarkStaticRecursive(env.gameObject);
            ScenePolish.Apply(a);   // PART 4: audio, impulse listeners, loops, water, light budget
            EditorSceneManager.SaveScene(scene, BTCPaths.MainMenuScene);
            Debug.Log("[BTC Setup] BTC_MainMenu built.");
        }
    }
}
