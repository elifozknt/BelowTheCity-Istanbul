using System.Collections.Generic;
using BelowTheCity.Core;
using BelowTheCity.Missions;
using BelowTheCity.UI;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

namespace BelowTheCity.EditorTools
{
    /// <summary>
    /// PART 5: chapters (menu + world-state presets), timed objectives, and the HUD pieces that make the
    /// story readable: chapter title card, step-by-step checklist, sat-nav directions, countdown.
    /// </summary>
    internal static class ChapterBuilder
    {
        // ---------------------------------------------------------------- data

        public static ChapterDatabase CreateChapters(BTCAssets a)
        {
            var db = EditorUtil.GetOrCreateSO<ChapterDatabase>(BTCPaths.Resources + "/" + ChapterDatabase.ResourcePath + ".asset");
            db.missions = a.Missions;
            var f1 = new List<string> { WorldFlags.PackageDelivered };
            var f2 = new List<string>(f1) { WorldFlags.SignalTraced };
            var f3 = new List<string>(f2) { WorldFlags.StationZeroFound };
            var f4 = new List<string>(f3) { WorldFlags.MachinesDone, WorldFlags.MenderAwake, WorldFlags.BridgeExtended };
            db.chapters = new List<ChapterDatabase.Chapter>
            {
                new ChapterDatabase.Chapter { title = "Son Teslimat", tagline = "Mesainin son paketi. Saat işliyor.",
                    missionId = "m1_last_delivery", scene = SceneIds.Istanbul, spawnId = "" },
                new ChapterDatabase.Chapter { title = "Bilinmeyen Sinyal", tagline = "Şehir karardı. Sinyal bir dronda — ve dron kaçıyor.",
                    missionId = "m2_unknown_signal", scene = SceneIds.Istanbul, spawnId = "ch2_karakoy", flags = f1 },
                new ChapterDatabase.Chapter { title = "Station Zero", tagline = "Haritalarda olmayan bir istasyon. Bekçileri uyumuyor.",
                    missionId = "m3_station_zero", scene = SceneIds.Istanbul, spawnId = "metro_exit_taksim", flags = f2 },
                new ChapterDatabase.Chapter { title = "Makinelerin Altında", tagline = "Şehrin altındaki şehir. Üç hat, bir robot, hiç zaman yok.",
                    missionId = "m4_machines_below", scene = SceneIds.DistrictZero, spawnId = "dz_arrival", flags = f3 },
                new ChapterDatabase.Chapter { title = "Şehri Uyandır", tagline = "Çekirdek uyanınca geri dönüş yok. Koş.",
                    missionId = "m5_wake_the_city", scene = SceneIds.DistrictZero, spawnId = "dz_core_plaza", flags = f4,
                    repairedNodes = new List<string> { "node_A", "node_B", "node_C" }, surfacePowerRestored = true },
            };
            EditorUtility.SetDirty(db);
            return db;
        }

        /// <summary>Pressure where the story needs it: the late delivery and the core meltdown.</summary>
        public static void ApplyMissionTimers(BTCAssets a)
        {
            void Timed(string missionId, int objective, float seconds, string reason, string description = null)
            {
                var m = a.Missions != null ? a.Missions.Find(missionId) : null;
                if (m == null || objective >= m.objectives.Count) return;
                m.objectives[objective].timeLimit = seconds;
                m.objectives[objective].timeoutReason = reason;
                if (description != null) m.objectives[objective].description = description;
                EditorUtility.SetDirty(m);
            }
            Timed("m1_last_delivery", 1, 300f, "Teslimat gecikti. Kemal Usta paketi alamadı.",
                "Paketi 5 dakika içinde Karaköy İskelesi'ne götür — siyah SUV'lar peşinde! (Araçta Sol tık: camdan ateş)");
            Timed("m2_unknown_signal", 1, 210f, "Dron kaçtı. Sinyal kayboldu.");   // PART 10.2
            Timed("m5_wake_the_city", 1, 150f, "Çekirdek patladı. District Zero'dan çıkamadın.",
                "ÇEKİRDEK KARARSIZ! Yüzey asansörüne koş");
        }

        // ---------------------------------------------------------------- gameplay HUD

        public static void BuildGameplayHUD(BTCAssets a, Canvas canvas)
        {
            var t = canvas.transform;

            // mission panel grows to fit the step list
            var mission = t.Find("MissionPanel") as RectTransform;
            if (mission != null)
            {
                mission.offsetMin = new Vector2(24f, -318f);   // PART 10: wider + taller, darker, bigger text
                mission.offsetMax = new Vector2(760f, -24f);
                var bg = mission.GetComponent<UnityEngine.UI.Image>();
                if (bg != null) bg.color = new Color(0.02f, 0.02f, 0.05f, 0.86f);
                var accent = UIFactory.Panel("AccentBar", mission, UIFactory.Accent, Vector2.zero, new Vector2(0f, 1f), Vector2.zero, new Vector2(6f, 0f));
                accent.raycastTarget = false;
                var title = mission.Find("Title") as RectTransform;
                if (title != null)
                {
                    title.anchorMin = new Vector2(0f, 0.84f); title.anchorMax = Vector2.one;
                    var tt = title.GetComponent<TMPro.TMP_Text>();
                    if (tt != null) { tt.fontSize = 26f; tt.characterSpacing = 3f; }
                }
                var obj = mission.Find("Objective") as RectTransform;
                if (obj != null)
                {
                    obj.anchorMin = Vector2.zero; obj.anchorMax = new Vector2(1f, 0.84f);
                    var text = obj.GetComponent<TMP_Text>();
                    if (text != null) { text.fontSize = 23f; text.lineSpacing = 10f; text.richText = true; text.color = Color.white; text.characterSpacing = 0.5f; }
                }
            }

            // sat-nav line under the minimap
            var guide = UIFactory.Panel("RouteGuide", t, new Color(0.04f, 0.02f, 0.08f, 0.75f), Vector2.one, Vector2.one,
                new Vector2(-470f, -410f), new Vector2(-30f, -345f));
            Raycast(guide, false);
            var arrowImg = UIFactory.Text("Arrow", guide.transform, "›", 64f, UIFactory.Accent, TextAlignmentOptions.Center, FontStyles.Bold);
            arrowImg.rectTransform.anchorMin = arrowImg.rectTransform.anchorMax = new Vector2(0f, 0.5f);
            arrowImg.rectTransform.offsetMin = new Vector2(12f, -26f); arrowImg.rectTransform.offsetMax = new Vector2(62f, 26f);
            arrowImg.raycastTarget = false;
            var guideText = UIFactory.Text("Text", guide.transform, "", 24f, UIFactory.TextMain, TextAlignmentOptions.Left, FontStyles.Bold);
            guideText.rectTransform.anchorMin = Vector2.zero; guideText.rectTransform.anchorMax = Vector2.one;
            guideText.rectTransform.offsetMin = new Vector2(72f, 0f); guideText.rectTransform.offsetMax = new Vector2(-12f, 0f);
            guideText.raycastTarget = false;
            var guideHud = canvas.gameObject.AddComponent<RouteGuideHUD>();
            EditorUtil.SetRef(guideHud, "root", guide.gameObject);
            EditorUtil.SetRef(guideHud, "label", guideText);
            EditorUtil.SetRef(guideHud, "arrow", arrowImg.rectTransform);
            guide.gameObject.SetActive(false);

            // countdown (top centre, under the toast)
            var timer = UIFactory.Rect("ObjectiveTimer", t, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(-260f, -330f), new Vector2(260f, -200f));
            var timeLabel = UIFactory.Text("Time", timer, "5:00", 84f, new Color(1f, 0.85f, 0.35f), TextAlignmentOptions.Center, FontStyles.Bold);
            timeLabel.rectTransform.anchorMin = new Vector2(0f, 0.3f); timeLabel.rectTransform.anchorMax = Vector2.one;
            timeLabel.raycastTarget = false;
            var caption = UIFactory.Text("Caption", timer, "", 22f, UIFactory.TextMain, TextAlignmentOptions.Center);
            caption.rectTransform.anchorMin = Vector2.zero; caption.rectTransform.anchorMax = new Vector2(1f, 0.32f);
            caption.raycastTarget = false;
            var timerHud = canvas.gameObject.AddComponent<ObjectiveTimerHUD>();
            EditorUtil.SetRef(timerHud, "root", timer.gameObject);
            EditorUtil.SetRef(timerHud, "label", timeLabel);
            EditorUtil.SetRef(timerHud, "caption", caption);
            timer.gameObject.SetActive(false);

            // chapter title card (centre, cinematic bars)
            var card = UIFactory.FullScreen("ChapterCard", t);
            var group = card.gameObject.AddComponent<CanvasGroup>();
            group.blocksRaycasts = false; group.interactable = false; group.alpha = 0f;
            var band = UIFactory.Panel("Band", card, new Color(0f, 0f, 0f, 0.72f), new Vector2(0f, 0.36f), new Vector2(1f, 0.64f), Vector2.zero, Vector2.zero);
            Raycast(band, false);
            var num = UIFactory.Text("Number", band.transform, "BÖLÜM 1", 30f, UIFactory.Accent, TextAlignmentOptions.Center, FontStyles.Bold);
            num.rectTransform.anchorMin = new Vector2(0f, 0.68f); num.rectTransform.anchorMax = new Vector2(1f, 0.95f);
            num.characterSpacing = 18f;
            var ttl = UIFactory.Text("Title", band.transform, "SON TESLİMAT", 76f, UIFactory.TextMain, TextAlignmentOptions.Center, FontStyles.Bold);
            ttl.rectTransform.anchorMin = new Vector2(0f, 0.3f); ttl.rectTransform.anchorMax = new Vector2(1f, 0.72f);
            var tag = UIFactory.Text("Tagline", band.transform, "", 26f, new Color(1f, 1f, 1f, 0.8f), TextAlignmentOptions.Center, FontStyles.Italic);
            tag.rectTransform.anchorMin = new Vector2(0f, 0.05f); tag.rectTransform.anchorMax = new Vector2(1f, 0.3f);
            foreach (var x in new TMP_Text[] { num, ttl, tag }) x.raycastTarget = false;
            var cardHud = card.gameObject.AddComponent<ChapterTitleCard>();
            EditorUtil.SetRef(cardHud, "group", group);
            EditorUtil.SetRef(cardHud, "number", num);
            EditorUtil.SetRef(cardHud, "title", ttl);
            EditorUtil.SetRef(cardHud, "tagline", tag);
        }

        private static void Raycast(Graphic g, bool on) { if (g != null) g.raycastTarget = on; }

        // ---------------------------------------------------------------- main menu

        public static (ChapterSelectPanel panel, Button openButton) BuildChapterMenu(Transform canvas, Transform mainPanel)
        {
            var open = UIFactory.Button("Chapters", mainPanel, "BÖLÜMLER");
            open.transform.SetSiblingIndex(Mathf.Min(mainPanel.childCount - 1, 5));   // after Continue

            var panel = UIFactory.Panel("ChapterPanel", canvas, UIFactory.PanelBg, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                new Vector2(-620f, -420f), new Vector2(620f, 420f));
            UIFactory.Column(panel.gameObject, 12f, 40, TextAnchor.UpperLeft);
            UIFactory.Text("Title", panel.transform, "BÖLÜMLER", 46f, UIFactory.Accent, TextAlignmentOptions.Left, FontStyles.Bold, 70f);
            var buttons = new List<Button>();
            var labels = new List<TMP_Text>();
            for (int i = 0; i < 5; i++)
            {
                var b = UIFactory.Button("Chapter_" + (i + 1), panel.transform, $"{i + 1}.  KİLİTLİ");
                buttons.Add(b);
                labels.Add(b.GetComponentInChildren<TMP_Text>(true));
            }
            var detail = UIFactory.Text("Detail", panel.transform, "", 20f, new Color(1f, 1f, 1f, 0.6f), TextAlignmentOptions.Left, FontStyles.Normal, 40f);
            var back = UIFactory.Button("Back", panel.transform, "GERİ");
            var c = panel.gameObject.AddComponent<ChapterSelectPanel>();
            EditorUtil.SetRefs(c, "chapterButtons", buttons);
            EditorUtil.SetRefs(c, "chapterLabels", labels);
            EditorUtil.SetRef(c, "detail", detail);
            EditorUtil.SetRef(c, "backButton", back);
            panel.gameObject.SetActive(false);
            return (c, open);
        }

        // ---------------------------------------------------------------- developer

        [MenuItem("Below The City/Dev/Unlock All Chapters", priority = 200)]
        private static void UnlockAll()
        {
            ChapterProgress.Unlocked = 5;
            Debug.Log("[BTC] All 5 chapters unlocked (main menu > BÖLÜMLER).");
        }

        [MenuItem("Below The City/Dev/Lock Chapters (fresh player)", priority = 201)]
        private static void LockAll()
        {
            ChapterProgress.Unlocked = 1;
            Debug.Log("[BTC] Chapters locked: only chapter 1 is open.");
        }
    }
}
