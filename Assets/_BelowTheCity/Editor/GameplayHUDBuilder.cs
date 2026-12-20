using BelowTheCity.Interaction;
using BelowTheCity.Player;
using BelowTheCity.UI;
using BelowTheCity.Vehicles;
using BelowTheCity.World;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;

namespace BelowTheCity.EditorTools
{
    /// <summary>PART 2 HUD: mission tracker, toasts, health/noise, phone, minimap + full map, GPS, marker, world prompt, beacon.</summary>
    internal static class GameplayHUDBuilder
    {
        private static Sprite Sprite(string n) => AssetDatabase.GetBuiltinExtraResource<Sprite>(n);

        /// <summary>One background for every HUD panel.</summary>
        internal static readonly Color HudBg = new Color(0.03f, 0.03f, 0.06f, 0.72f);

        public static void Build(BTCAssets a, Canvas canvas, GameObject player, Vector3 mapCenter, float mapSize)
        {
            var t = canvas.transform;
            var input = player.GetComponent<BelowTheCity.Input.PlayerInputReader>();
            var world = EditorUtil.Empty("--- HUD WORLD ---", null).transform;

            // ---------------- Mission tracker (top-left)
            var missionPanel = UIFactory.Panel("MissionPanel", t, new Color(0.04f, 0.02f, 0.08f, 0.6f),
                new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(30f, -150f), new Vector2(640f, -30f));
            NoRaycast(missionPanel);
            var mTitle = UIFactory.Text("Title", missionPanel.transform, "GÖREV", 24f, UIFactory.Accent, TextAlignmentOptions.TopLeft, FontStyles.Bold);
            Stretch(mTitle.rectTransform, new Vector2(0f, 0.55f), Vector2.one, new Vector2(20f, 0f), new Vector2(-20f, -10f));
            var mObj = UIFactory.Text("Objective", missionPanel.transform, "", 22f, UIFactory.TextMain, TextAlignmentOptions.TopLeft);
            Stretch(mObj.rectTransform, Vector2.zero, new Vector2(1f, 0.6f), new Vector2(20f, 8f), new Vector2(-20f, 0f));
            var mission = canvas.gameObject.AddComponent<MissionHUD>();
            EditorUtil.SetRef(mission, "root", missionPanel.gameObject);
            EditorUtil.SetRef(mission, "title", mTitle);
            EditorUtil.SetRef(mission, "objective", mObj);
            EditorUtil.SetRef(mission, "punchTarget", missionPanel.rectTransform);

            // ---------------- Toast (top-centre)
            var toast = UIFactory.Panel("Toast", t, new Color(0.04f, 0.02f, 0.08f, 0.8f),
                new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(-336f, -144f), new Vector2(336f, -24f));
            NoRaycast(toast);
            var group = toast.gameObject.AddComponent<CanvasGroup>();
            group.blocksRaycasts = false;
            var sender = UIFactory.Text("Sender", toast.transform, "", 20f, new Color(1f, 0.78f, 0.45f), TextAlignmentOptions.TopLeft, FontStyles.Bold);
            Stretch(sender.rectTransform, new Vector2(0f, 0.7f), Vector2.one, new Vector2(20f, 0f), new Vector2(-20f, -8f));
            var body = UIFactory.Text("Body", toast.transform, "", 22f, UIFactory.TextMain, TextAlignmentOptions.Left);
            Stretch(body.rectTransform, Vector2.zero, new Vector2(1f, 0.7f), new Vector2(20f, 8f), new Vector2(-20f, 0f));
            body.enableAutoSizing = true;   // long messages shrink a little instead of leaving the box
            body.fontSizeMin = 18f;
            body.fontSizeMax = 24f;
            var toastC = canvas.gameObject.AddComponent<NotificationToast>();
            EditorUtil.SetRef(toastC, "group", group);
            EditorUtil.SetRef(toastC, "sender", sender);
            EditorUtil.SetRef(toastC, "body", body);

            // ---------------- Health (bottom-left, always visible) + noise (underground only)
            var status = UIFactory.Panel("Status", t, HudBg, Vector2.zero, Vector2.zero, new Vector2(24f, 24f), new Vector2(424f, 104f));
            NoRaycast(status);
            var hpLabel = UIFactory.Text("HealthLabel", status.transform, "CAN", 26f, UIFactory.TextMain, TextAlignmentOptions.Left, FontStyles.Bold);
            Stretch(hpLabel.rectTransform, new Vector2(0f, 0.45f), Vector2.one, new Vector2(18f, 0f), new Vector2(-18f, -4f));
            hpLabel.raycastTarget = false;
            var hpText = UIFactory.Text("HealthNumber", status.transform, "", 28f, Color.white, TextAlignmentOptions.Right, FontStyles.Bold);
            Stretch(hpText.rectTransform, new Vector2(0f, 0.45f), Vector2.one, new Vector2(18f, 0f), new Vector2(-18f, -4f));
            hpText.raycastTarget = false;
            var hpBg = Bar("HealthBg", status.transform, new Color(1f, 1f, 1f, 0.16f), Vector2.zero, new Vector2(1f, 0.45f));
            hpBg.rectTransform.offsetMin = new Vector2(16f, 12f);
            hpBg.rectTransform.offsetMax = new Vector2(-16f, 0f);
            var hpFill = Bar("HealthFill", hpBg.rectTransform, PlayerStatusHUD.HealthColor(1f), Vector2.zero, Vector2.one, filled: true);
            hpFill.fillAmount = 1f;

            var noise = UIFactory.Panel("Noise", t, HudBg, Vector2.zero, Vector2.zero, new Vector2(24f, 110f), new Vector2(424f, 146f));
            NoRaycast(noise);
            var nzLabel = UIFactory.Text("NoiseLabel", noise.transform, "GÜRÜLTÜ", 18f, UIFactory.TextMain, TextAlignmentOptions.Left, FontStyles.Bold);
            Stretch(nzLabel.rectTransform, Vector2.zero, new Vector2(0.36f, 1f), new Vector2(18f, 0f), Vector2.zero);
            nzLabel.raycastTarget = false;
            var nzBg = Bar("NoiseBg", noise.transform, new Color(1f, 1f, 1f, 0.16f), new Vector2(0.36f, 0.3f), new Vector2(1f, 0.7f));
            nzBg.rectTransform.offsetMax = new Vector2(-16f, 0f);
            var nzFill = Bar("NoiseFill", nzBg.rectTransform, UIFactory.Accent2, Vector2.zero, Vector2.one, filled: true);
            nzFill.fillAmount = 0f;
            var flash = UIFactory.Panel("DamageFlash", t, new Color(1f, 0f, 0.1f, 0f), Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            flash.sprite = null;
            NoRaycast(flash);
            var statusC = canvas.gameObject.AddComponent<PlayerStatusHUD>();
            EditorUtil.SetRef(statusC, "health", player.GetComponent<PlayerHealth>());
            EditorUtil.SetRef(statusC, "noise", player.GetComponent<PlayerNoiseEmitter>());
            EditorUtil.SetRef(statusC, "healthFill", hpFill);
            EditorUtil.SetRef(statusC, "healthText", hpText);
            EditorUtil.SetRef(statusC, "noiseFill", nzFill);
            EditorUtil.SetRef(statusC, "noiseRoot", noise.gameObject);
            EditorUtil.SetRef(statusC, "damageFlash", flash);

            // ---------------- Minimap (top-right) + full map
            var mapCamGo = EditorUtil.Empty("MinimapCamera", world, new Vector3(mapCenter.x, 150f, mapCenter.z));
            mapCamGo.transform.rotation = Quaternion.Euler(90f, 0f, 0f);
            var mapCam = mapCamGo.AddComponent<Camera>();
            mapCam.orthographic = true;
            mapCam.orthographicSize = 45f;
            mapCam.nearClipPlane = 1f;
            mapCam.farClipPlane = 400f;
            mapCam.clearFlags = CameraClearFlags.SolidColor;
            mapCam.backgroundColor = new Color(0.04f, 0.05f, 0.12f);
            mapCam.targetTexture = a.MinimapTexture;
            mapCam.cullingMask = ~((1 << EditorUtil.Layer("NPC")) | (1 << EditorUtil.Layer("Player")) | (1 << EditorUtil.Layer("MapHidden")) | (1 << 5));
            var mapData = mapCam.GetUniversalAdditionalCameraData();
            mapData.renderPostProcessing = false;
            mapData.renderShadows = false;
            mapData.antialiasing = AntialiasingMode.None;
            mapCam.allowHDR = false;        // PART 10: keep the alpha channel so the baked street map shows through
            mapCam.allowMSAA = false;

            var miniRoot = UIFactory.Rect("Minimap", t, Vector2.one, Vector2.one, new Vector2(-330f, -330f), new Vector2(-30f, -30f));
            var ring = miniRoot.gameObject.AddComponent<Image>();
            ring.sprite = Sprite("UI/Skin/Knob.psd");
            ring.color = new Color(1f, 0.45f, 0.62f, 0.9f);
            ring.raycastTarget = false;
            var maskRt = UIFactory.Rect("Mask", miniRoot, Vector2.zero, Vector2.one, new Vector2(6f, 6f), new Vector2(-6f, -6f));
            var maskImg = maskRt.gameObject.AddComponent<Image>();
            maskImg.sprite = Sprite("UI/Skin/Knob.psd");
            maskImg.raycastTarget = false;
            maskRt.gameObject.AddComponent<Mask>().showMaskGraphic = false;
            // PART 10: baked street map under the icon layer, 1.42x larger so the rotation never shows its corners
            var bakedMini = UIFactory.Rect("StreetMap", maskRt, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(-205f, -205f), new Vector2(205f, 205f))
                .gameObject.AddComponent<RawImage>();
            bakedMini.raycastTarget = false;
            bakedMini.enabled = false;
            var miniImage = UIFactory.Rect("MapImage", maskRt, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero).gameObject.AddComponent<RawImage>();
            miniImage.texture = a.MinimapTexture;
            miniImage.raycastTarget = false;
            var north = UIFactory.Text("Label", miniRoot, "M: büyük harita", 15f, new Color(1f, 1f, 1f, 0.65f), TextAlignmentOptions.Center);
            Stretch(north.rectTransform, new Vector2(0f, -0.1f), new Vector2(1f, -0.02f), Vector2.zero, Vector2.zero);
            north.raycastTarget = false;

            // PART 10: north marker on the rim, objective arrow on the rim when it is off the map, distance pill
            var nMark = UIFactory.Panel("North", miniRoot, new Color(0.05f, 0.05f, 0.1f, 0.95f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(-15f, -15f), new Vector2(15f, 15f));
            nMark.sprite = Sprite("UI/Skin/Knob.psd");
            nMark.raycastTarget = false;
            var nText = UIFactory.Text("K", nMark.transform, "K", 18f, new Color(1f, 0.35f, 0.4f), TextAlignmentOptions.Center, FontStyles.Bold);
            Stretch(nText.rectTransform, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            nText.raycastTarget = false;
            var arrowRoot = UIFactory.Rect("ObjectiveArrow", miniRoot, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(-16f, -16f), new Vector2(16f, 16f));
            var arrowImgMini = UIFactory.Rect("Arrow", arrowRoot, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero).gameObject.AddComponent<Image>();
            arrowImgMini.sprite = Sprite("UI/Skin/DropdownArrow.psd");   // points down: flip it
            arrowImgMini.rectTransform.localEulerAngles = new Vector3(0f, 0f, 180f);
            arrowImgMini.color = new Color(1f, 0.82f, 0.2f);
            arrowImgMini.raycastTarget = false;
            arrowRoot.gameObject.SetActive(false);
            var pill = UIFactory.Panel("DistancePill", miniRoot, new Color(0.03f, 0.03f, 0.07f, 0.88f), new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(-82f, 10f), new Vector2(82f, 40f));
            pill.raycastTarget = false;
            var distText = UIFactory.Text("Distance", pill.transform, "", 18f, new Color(1f, 0.85f, 0.35f), TextAlignmentOptions.Center, FontStyles.Bold);
            Stretch(distText.rectTransform, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            distText.raycastTarget = false;

            var fullRoot = UIFactory.Panel("FullMap", t, new Color(0.02f, 0.01f, 0.05f, 0.92f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                new Vector2(-470f, -500f), new Vector2(470f, 470f));
            NoRaycast(fullRoot);
            var bakedFull = UIFactory.Rect("StreetMap", fullRoot.transform, Vector2.zero, Vector2.one, new Vector2(20f, 20f), new Vector2(-20f, -60f)).gameObject.AddComponent<RawImage>();
            bakedFull.raycastTarget = false;
            bakedFull.enabled = false;
            var fullImage = UIFactory.Rect("MapImage", fullRoot.transform, Vector2.zero, Vector2.one, new Vector2(20f, 20f), new Vector2(-20f, -60f)).gameObject.AddComponent<RawImage>();
            fullImage.texture = a.MinimapTexture;
            fullImage.raycastTarget = false;
            var legend = UIFactory.Text("Legend", fullRoot.transform,
                "HARİTA   <color=#4CF2FF>• Sen</color>   <color=#FF9A26>• Araç</color>   <color=#FFD133>• Hedef</color>   <color=#FFC71A>• Yan iş</color>   <color=#FF2626>• Düşman</color>   <color=#7690FF>• Sandık</color>   <color=#767E96>— Yol</color>   (M: kapat)",
                20f, UIFactory.TextMain, TextAlignmentOptions.Center, FontStyles.Bold);
            Stretch(legend.rectTransform, new Vector2(0f, 1f), Vector2.one, new Vector2(0f, -55f), new Vector2(0f, -10f));
            legend.raycastTarget = false;
            fullRoot.gameObject.SetActive(false);

            var minimap = canvas.gameObject.AddComponent<MinimapController>();
            EditorUtil.SetRef(minimap, "mapCamera", mapCam);
            EditorUtil.SetRef(minimap, "input", input);
            EditorUtil.SetRef(minimap, "minimapRoot", miniRoot.gameObject);
            EditorUtil.SetRef(minimap, "fullMapRoot", fullRoot.gameObject);
            EditorUtil.SetVector3(minimap, "fullMapCenter", mapCenter);
            EditorUtil.SetFloat(minimap, "fullMapSize", mapSize);
            EditorUtil.SetFloat(minimap, "minimapSize", 60f);   // PART 10: a bit more context around you
            EditorUtil.SetRef(minimap, "bakedMini", bakedMini);
            EditorUtil.SetRef(minimap, "bakedFull", bakedFull);
            EditorUtil.SetRef(minimap, "northMarker", nMark.rectTransform);
            EditorUtil.SetRef(minimap, "edgeArrow", arrowRoot);
            EditorUtil.SetRef(minimap, "distanceText", distText);

            // ---------------- GPS route (map layer)
            var gpsGo = EditorUtil.Empty("GPSRoute", world);
            var line = gpsGo.AddComponent<LineRenderer>();
            line.useWorldSpace = true;
            line.sharedMaterial = a.M("GPS_Line");
            line.widthMultiplier = 2.2f;
            line.numCornerVertices = 2;
            line.shadowCastingMode = ShadowCastingMode.Off;
            line.alignment = LineAlignment.TransformZ;
            gpsGo.transform.rotation = Quaternion.Euler(90f, 0f, 0f); // flat, facing the top-down camera
            gpsGo.AddComponent<GPSRoute>();
            gpsGo.layer = EditorUtil.Layer("MinimapIcon");

            // ---------------- Objective beacon (world light pillar + map icon)
            var beacon = EditorUtil.Empty("ObjectiveBeacon", world).transform;
            var beaconVisual = EditorUtil.Empty("Visual", beacon);
            var beam = EditorUtil.Cylinder("Beam", beaconVisual.transform, Vector3.zero, 0.25f, 70f, a.M("Beacon"), false);
            beam.GetComponent<Renderer>().shadowCastingMode = ShadowCastingMode.Off;
            var ringGo = EditorUtil.Cylinder("GroundRing", beaconVisual.transform, Vector3.zero, 1.6f, 0.05f, a.M("Beacon"), false);
            ringGo.GetComponent<Renderer>().shadowCastingMode = ShadowCastingMode.Off;
            var bl = EditorUtil.Empty("Light", beaconVisual.transform, new Vector3(0f, 2f, 0f)).AddComponent<Light>();
            bl.type = LightType.Point;
            bl.color = new Color(1f, 0.8f, 0.3f);
            bl.range = 9f;
            bl.intensity = 3f;
            bl.shadows = LightShadows.None;
            BTCAssetFactory.AddMapIcon(a, beaconVisual.transform, "Icon_Objective", 5f, null, false);
            var beaconC = beacon.gameObject.AddComponent<ObjectiveBeacon>();
            EditorUtil.SetRef(beaconC, "visual", beaconVisual);
            EditorUtil.SetRef(beaconC, "pulse", ringGo.transform);
            EditorUtil.SetRef(beaconC, "beam", beam);
            EditorUtil.SetRef(beaconC, "glow", bl);

            // ---------------- On-screen objective marker
            var marker = UIFactory.Rect("ObjectiveMarker", t, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(-18f, -18f), new Vector2(18f, 18f));
            var diamond = marker.gameObject.AddComponent<Image>();
            diamond.sprite = Sprite("UI/Skin/UISprite.psd");
            diamond.color = new Color(1f, 0.82f, 0.2f, 0.95f);
            diamond.raycastTarget = false;
            marker.localRotation = Quaternion.Euler(0f, 0f, 45f);
            var dist = UIFactory.Text("Distance", t, "", 18f, new Color(1f, 0.85f, 0.4f), TextAlignmentOptions.Center, FontStyles.Bold);
            dist.rectTransform.SetParent(marker, false);
            dist.rectTransform.localRotation = Quaternion.Euler(0f, 0f, -45f);
            Stretch(dist.rectTransform, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(-60f, -48f), new Vector2(60f, -16f));
            dist.raycastTarget = false;
            var markerC = canvas.gameObject.AddComponent<ObjectiveMarkerHUD>();
            EditorUtil.SetRef(markerC, "marker", marker);
            EditorUtil.SetRef(markerC, "distanceLabel", dist);
            EditorUtil.SetRef(markerC, "canvasRect", (RectTransform)t);

            // ---------------- Phone (Tab)
            var phone = UIFactory.Panel("Phone", t, new Color(0.03f, 0.02f, 0.06f, 0.94f), new Vector2(1f, 0.5f), new Vector2(1f, 0.5f),
                new Vector2(-470f, -380f), new Vector2(-40f, 300f));
            var phoneHeader = UIFactory.Text("Header", phone.transform, "TELEFON   <size=70%><alpha=#88>Tab: kapat", 26f, UIFactory.Accent, TextAlignmentOptions.TopLeft, FontStyles.Bold);
            Stretch(phoneHeader.rectTransform, new Vector2(0f, 0.92f), Vector2.one, new Vector2(24f, 0f), new Vector2(-24f, -12f));
            var phoneMission = UIFactory.Text("Mission", phone.transform, "", 20f, UIFactory.TextMain, TextAlignmentOptions.TopLeft);
            Stretch(phoneMission.rectTransform, new Vector2(0f, 0.5f), new Vector2(1f, 0.92f), new Vector2(24f, 0f), new Vector2(-24f, 0f));
            var phoneMsgs = UIFactory.Text("Messages", phone.transform, "", 18f, UIFactory.TextMain, TextAlignmentOptions.TopLeft);
            Stretch(phoneMsgs.rectTransform, Vector2.zero, new Vector2(1f, 0.48f), new Vector2(24f, 16f), new Vector2(-24f, 0f));
            NoRaycast(phone);
            var phoneC = canvas.gameObject.AddComponent<PhoneUI>();
            EditorUtil.SetRef(phoneC, "input", input);
            EditorUtil.SetRef(phoneC, "root", phone.gameObject);
            EditorUtil.SetRef(phoneC, "missionText", phoneMission);
            EditorUtil.SetRef(phoneC, "messagesText", phoneMsgs);
            phone.gameObject.SetActive(false);

            // ---------------- World-space interaction prompt
            var promptGo = new GameObject("WorldPrompt", typeof(RectTransform), typeof(Canvas));
            promptGo.transform.SetParent(world, false);
            var promptCanvas = promptGo.GetComponent<Canvas>();
            promptCanvas.renderMode = RenderMode.WorldSpace;
            var prt = (RectTransform)promptGo.transform;
            prt.sizeDelta = new Vector2(420f, 70f);
            prt.localScale = Vector3.one * 0.006f;
            var promptBg = UIFactory.Panel("Bg", prt, new Color(0.03f, 0.02f, 0.06f, 0.8f), Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            NoRaycast(promptBg);
            var promptText = UIFactory.Text("Text", prt, "", 30f, UIFactory.TextMain, TextAlignmentOptions.Center, FontStyles.Bold);
            Stretch(promptText.rectTransform, Vector2.zero, Vector2.one, new Vector2(10f, 0f), new Vector2(-10f, 0f));
            promptText.raycastTarget = false;
            var prompt = promptGo.AddComponent<WorldPrompt>();
            EditorUtil.SetRef(prompt, "interactor", player.GetComponent<PlayerInteractor>());
            EditorUtil.SetRef(prompt, "vehicleEnterExit", player.GetComponent<VehicleEnterExit>());
            EditorUtil.SetRef(prompt, "worldCanvas", promptCanvas);
            EditorUtil.SetRef(prompt, "label", promptText);
            promptCanvas.enabled = false;
        }

        // ---------------- helpers

        private static Image Bar(string name, Transform parent, Color c, Vector2 min, Vector2 max, bool filled = false)
        {
            var img = UIFactory.Panel(name, parent, c, min, max, Vector2.zero, Vector2.zero);
            if (filled)
            {
                img.type = Image.Type.Filled;
                img.fillMethod = Image.FillMethod.Horizontal;
            }
            img.raycastTarget = false;
            return img;
        }

        private static void NoRaycast(Image img) => img.raycastTarget = false;

        private static void Stretch(RectTransform rt, Vector2 min, Vector2 max, Vector2 offMin, Vector2 offMax)
        {
            rt.anchorMin = min;
            rt.anchorMax = max;
            rt.offsetMin = offMin;
            rt.offsetMax = offMax;
        }
    }
}
