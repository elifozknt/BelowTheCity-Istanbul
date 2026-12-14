using System.IO;
using System.Linq;
using BelowTheCity.World.RealMap;
using UnityEditor;
using UnityEngine;

namespace BelowTheCity.EditorTools.RealMap
{
    /// <summary>PART 7 menu: Below The City → Gerçek Harita (PART 7).</summary>
    internal static class RealMapMenu
    {
        private const string Root = "Below The City/Gerçek Harita (PART 7)/";

        /// <summary>Overpass "map" call: the whole OSM data of the box, downloadable from the browser.
        /// Box: Eminönü + Sultanahmet silhouettes, Karaköy, Galata, Taksim, Beşiktaş, 15 Temmuz Bridge, Üsküdar.</summary>
        public const string DownloadUrl = "https://overpass-api.de/api/map?bbox=28.958,41.003,29.042,41.048";
        public const string DownloadUrlSmall = "https://overpass-api.de/api/map?bbox=28.962,41.012,29.022,41.040";

        [MenuItem(Root + "1 - Harita klasörünü ve ayarları oluştur", priority = 70)]
        private static void CreateFolder()
        {
            var s = RealMapScene.LoadSettings(true);
            AssetDatabase.Refresh();
            Selection.activeObject = s;
            EditorUtility.RevealInFinder(RealMapScene.SettingsPath);
            Debug.Log("[BTC Map] Haritayı indirip " + s.osmFile + " olarak kaydet. İndirme bağlantısı: " + DownloadUrl);
        }

        [MenuItem(Root + "2 - OSM haritasını indir (tarayıcı)", priority = 71)]
        private static void Download()
        {
            Application.OpenURL(DownloadUrl);
            EditorUtility.DisplayDialog("Harita indiriliyor",
                "Tarayıcıda 'map' adlı bir dosya iner (yaklaşık 1-3 dakika, 100-250 MB).\n\n" +
                "Adını istanbul.osm yap ve şu klasöre koy:\n" + RealMapScene.MapFolder + "\n\n" +
                "İndirme hata verirse daha küçük alanı dene (Console'daki ikinci bağlantı).", "Tamam");
            Debug.Log("[BTC Map] Büyük alan: " + DownloadUrl + "\nKüçük alan (Karaköy-Taksim-Üsküdar): " + DownloadUrlSmall);
        }

        [MenuItem(Root + "3 - OSM dosyasını kontrol et", priority = 72)]
        private static void Check()
        {
            var s = RealMapScene.LoadSettings(true);
            string file = RealMapScene.FindOsmFile(s);
            if (file == null)
            {
                EditorUtility.DisplayDialog("Harita dosyası yok", "Map klasöründe .osm dosyası bulunamadı.\nMenü: 2 - OSM haritasını indir.", "Tamam");
                return;
            }
            try
            {
                EditorUtility.DisplayProgressBar("Harita kontrolü", "Okunuyor: " + file, 0.2f);
                var osm = OsmData.Load(file);
                EditorUtility.DisplayProgressBar("Harita kontrolü", "Kıyı ve tepeler hesaplanıyor", 0.6f);
                var w = new RealMapWorld(osm, s);
                int roads = osm.Ways.Values.Count(x => x.Tag("highway") != null);
                int buildings = osm.Ways.Values.Count(x => x.Tags != null && x.Tags.ContainsKey("building"));
                int bridges = osm.Ways.Values.Count(x => x.Tag("highway") != null && x.Tag("bridge") == "yes");
                bool bosphorusBridge = osm.Ways.Values.Any(x => x.Tag("bridge") == "yes" &&
                    ((x.Tag("name") ?? "").Contains("15 Temmuz") || (x.Tag("name") ?? "").Contains("Boğaziçi Köprüsü")));
                string png = RealMapBuilder.GeneratedFolder + "/map_preview.png";
                EditorUtil.EnsureFolder(RealMapBuilder.GeneratedFolder);
                File.WriteAllBytes(png, Preview(w, 1024).EncodeToPNG());
                AssetDatabase.ImportAsset(png);
                string msg = $"{Path.GetFileName(file)}\n" +
                             $"Alan: {(w.Max - w.Min).x / 1000f:F1} × {(w.Max - w.Min).y / 1000f:F1} km\n" +
                             $"Sokak: {roads}   Bina: {buildings}   Köprü parçası: {bridges}\n" +
                             $"15 Temmuz Köprüsü: {(bosphorusBridge ? "var" : "yok (alan dışında)")}\n\n" +
                             string.Join("\n", w.Log) + $"\n\nÖnizleme: {png}\n\nSonraki adım: 4 - İstanbul sahnesini gerçek haritayla kur.";
                EditorUtility.ClearProgressBar();
                Selection.activeObject = AssetDatabase.LoadAssetAtPath<Texture2D>(png);
                EditorUtility.DisplayDialog("Harita kontrolü", msg, "Tamam");
            }
            finally { EditorUtility.ClearProgressBar(); }
        }

        [MenuItem(Root + "4 - İstanbul sahnesini gerçek haritayla kur", priority = 73)]
        private static void Rebuild()
        {
            var a = BTCAssetFactory.CreateAll();
            IstanbulSceneBuilder.Build(a);
        }

        [MenuItem(Root + "Gerçek haritayı kullan (açık - kapalı)", priority = 90)]
        private static void Toggle()
        {
            var s = RealMapScene.LoadSettings(true);
            s.useRealMap = !s.useRealMap;
            EditorUtility.SetDirty(s);
            AssetDatabase.SaveAssets();
            Debug.Log("[BTC Map] Gerçek harita " + (s.useRealMap ? "AÇIK" : "KAPALI") + ". Sahneyi yeniden kurmak için: 4 - İstanbul sahnesini kur.");
        }

        /// <summary>Top view: sea blue, land shaded by height, streets white, buildings grey, red dots = set pieces.</summary>
        internal static Texture2D Preview(RealMapWorld w, int size)
        {
            Vector2 ext = w.Max - w.Min;
            int tw = size, th = Mathf.Max(64, Mathf.RoundToInt(size * ext.y / ext.x));
            var px = new Color32[tw * th];
            for (int y = 0; y < th; y++)
                for (int x = 0; x < tw; x++)
                {
                    var p = w.Min + new Vector2(ext.x * (x + 0.5f) / tw, ext.y * (y + 0.5f) / th);
                    if (w.IsWater(p)) { px[y * tw + x] = new Color32(24, 52, 96, 255); continue; }
                    float h = Mathf.Clamp01(w.HeightAt(p) / 90f);
                    byte v = (byte)(60 + h * 120);
                    px[y * tw + x] = new Color32(v, (byte)(v * 0.95f), (byte)(v * 0.85f), 255);
                }
            void Plot(Vector2 p, Color32 c, int r = 0)
            {
                int cx = Mathf.RoundToInt((p.x - w.Min.x) / ext.x * tw), cy = Mathf.RoundToInt((p.y - w.Min.y) / ext.y * th);
                for (int dy = -r; dy <= r; dy++)
                    for (int dx = -r; dx <= r; dx++)
                    {
                        int xx = cx + dx, yy = cy + dy;
                        if (xx >= 0 && yy >= 0 && xx < tw && yy < th) px[yy * tw + xx] = c;
                    }
            }
            foreach (var way in w.Osm.Ways.Values)
            {
                bool road = way.Tag("highway") != null, building = way.Tags != null && way.Tags.ContainsKey("building");
                bool coast = way.Has("natural", "coastline");
                if (!road && !building && !coast) continue;
                var c = coast ? new Color32(250, 220, 80, 255) : road ? new Color32(235, 235, 235, 255) : new Color32(120, 110, 105, 255);
                foreach (var p in Poly.Densify(w.Line(way), ext.x / tw)) Plot(p, c);
            }
            foreach (var (lat, lon) in new[] { RealMapScene.KarakoyPier, RealMapScene.GalataTower, RealMapScene.TaksimSquare, RealMapScene.GaragePlace, RealMapScene.UskudarPier })
                Plot(w.Local(lat, lon), new Color32(255, 40, 60, 255), 3);
            var tex = new Texture2D(tw, th, TextureFormat.RGBA32, false);
            tex.SetPixels32(px);
            tex.Apply();
            return tex;
        }
    }
}
