using System.Collections.Generic;
using System.Linq;
using BelowTheCity.World;
using BelowTheCity.World.RealMap;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

namespace BelowTheCity.EditorTools.RealMap
{
    /// <summary>
    /// PART 7: turns a RealMapWorld (OpenStreetMap Istanbul) into scene geometry: terrain with hills, the sea and
    /// quay walls, real streets, real building footprints with the PART 6 facades, bridges (incl. the 15 Temmuz
    /// suspension bridge if it is in the file), mosques, parks, trees, street lamps, tram rails and neon.
    /// </summary>
    internal static class RealMapBuilder
    {
        public const string GeneratedFolder = BTCPaths.Root + "/Map/Generated";
        private static readonly string[] Historic = { "Facade_Stone", "Facade_Pink", "Facade_Cream", "Facade_Brick", "Facade_Teal" };
        private static readonly string[] Apartments = { "Apt_Cream", "Apt_Gray", "Apt_Sand", "Apt_Mint" };

        public sealed class Result
        {
            public Terrain Terrain;
            public readonly List<Vector3> SidewalkPoints = new List<Vector3>();   // for civilians
            public readonly List<(Vector3 pos, float yaw)> ParkingSpots = new List<(Vector3, float)>();   // PART 8: drivable parked cars
            public readonly List<List<Vector3>> TramLines = new List<List<Vector3>>();
            public List<Vector3> FerryRoute;
            public int Buildings, Roads, Bridges, Mosques, Trees, Lamps;
        }

        // ================================================================ entry

        public static Result Build(BTCAssets a, RealMapWorld w, Transform env, Transform dynamicRoot)
        {
            var res = new Result();
            var root = EditorUtil.Empty("RealMap_Istanbul (OSM, PART 7)", env).transform;
            EditorUtil.EnsureFolder(GeneratedFolder);
            string storePath = GeneratedFolder + "/RealMapMeshes.asset";
            AssetDatabase.DeleteAsset(storePath);
            var store = ScriptableObject.CreateInstance<RealMapAssetStore>();
            store.source = w.Settings.osmFile;
            AssetDatabase.CreateAsset(store, storePath);

            res.Terrain = BuildTerrain(a, w, root);
            Sea(a, w, root);
            Quays(a, w, root, store);

            var roadMask = new bool[w.Water.Length];
            var waterBridges = WaterBridgeWays(w);   // bridges over land (overpasses) are drawn as normal streets
            res.Roads = Roads(a, w, root, store, roadMask, res, waterBridges);
            res.Bridges = Bridges(a, w, root, dynamicRoot, store, waterBridges);
            res.Buildings = Buildings(a, w, root, store, roadMask, res);
            res.Trees = Trees(a, w, root, store);
            res.Lamps = Lamps(a, w, env, store);   // directly under env: the blackout looks for env/StreetLamps
            Rails(a, w, root, store, res);
            Boundaries(w, root);
            Skyline(a, w, root, store);

            store.buildings = res.Buildings;
            store.roads = res.Roads;
            store.trees = res.Trees;
            EditorUtility.SetDirty(store);
            AssetDatabase.SaveAssets();
            w.Log.Add($"Sokak: {res.Roads} • Bina: {res.Buildings} • Köprü: {res.Bridges} • Cami: {res.Mosques} • Ağaç: {res.Trees} • Lamba: {res.Lamps}");
            return res;
        }

        // ================================================================ terrain + sea

        private static Terrain BuildTerrain(BTCAssets a, RealMapWorld w, Transform root)
        {
            const float baseY = -10f, height = 140f;
            Vector2 size = w.Max - w.Min;
            int res = size.x > 3500f || size.y > 3500f ? 2049 : 1025;
            var data = new TerrainData { heightmapResolution = res };
            data.size = new Vector3(size.x, height, size.y);
            var h = new float[res, res];
            for (int z = 0; z < res; z++)
                for (int x = 0; x < res; x++)
                {
                    var p = w.Min + new Vector2(size.x * x / (res - 1), size.y * z / (res - 1));
                    h[z, x] = Mathf.Clamp01((w.HeightAt(p) - baseY) / height);
                }
            data.SetHeights(0, 0, h);

            // Layers: paving everywhere, grass in parks, stone at the shore.
            var paving = Layer("TL_Paving", "T_Paving", 6f);
            var grass = Layer("TL_Grass", "T_Grass", 5f);
            var stone = Layer("TL_Stone", "T_Stone", 4f);
            data.terrainLayers = new[] { paving, grass, stone };
            int ar = 1024;
            data.alphamapResolution = ar;
            var alpha = new float[ar, ar, 3];
            var park = new bool[w.Water.Length];
            foreach (var way in w.Osm.Ways.Values)
                if (way.IsClosed && IsGreen(way)) w.FillPolygon(w.Line(way), park);
            for (int z = 0; z < ar; z++)
                for (int x = 0; x < ar; x++)
                {
                    var p = w.Min + new Vector2(size.x * (x + 0.5f) / ar, size.y * (z + 0.5f) / ar);
                    float g = w.Grid.SampleMask(park, p) ? 1f : 0f;
                    float s = w.HeightAt(p) < 0f ? 1f : 0f;
                    alpha[z, x, 0] = Mathf.Max(0f, 1f - g - s);
                    alpha[z, x, 1] = g * (1f - s);
                    alpha[z, x, 2] = s;
                }
            data.SetAlphamaps(0, 0, alpha);

            string path = BTCPaths.Scenes + "/BTC_Istanbul_RealTerrain.asset";
            AssetDatabase.DeleteAsset(path);
            AssetDatabase.CreateAsset(data, path);

            var go = Terrain.CreateTerrainGameObject(data);
            go.name = "Terrain_Istanbul";
            go.transform.SetParent(root, false);
            go.transform.position = new Vector3(w.Min.x, baseY, w.Min.y);
            go.layer = EditorUtil.Layer("Ground");
            var t = go.GetComponent<Terrain>();
            var pipeline = GraphicsSettings.defaultRenderPipeline;
            var mat = pipeline != null ? pipeline.defaultTerrainMaterial : null;
            if (mat == null)
            {
                var sh = Shader.Find("Universal Render Pipeline/Terrain/Lit");
                if (sh != null) mat = new Material(sh) { name = "M_Terrain" };
            }
            if (mat != null) t.materialTemplate = mat;
            t.heightmapPixelError = 6f;
            t.basemapDistance = 400f;
            t.drawInstanced = true;
            t.shadowCastingMode = ShadowCastingMode.On;
            return t;
        }

        private static bool IsGreen(OsmWay w) =>
            w.Has("leisure", "park") || w.Has("leisure", "garden") || w.Has("landuse", "grass") || w.Has("landuse", "recreation_ground") ||
            w.Has("landuse", "forest") || w.Has("natural", "wood") || w.Has("landuse", "cemetery") || w.Has("leisure", "pitch");

        private static TerrainLayer Layer(string name, string texture, float tile)
        {
            string path = GeneratedFolder + "/" + name + ".terrainlayer";
            var l = AssetDatabase.LoadAssetAtPath<TerrainLayer>(path);
            if (l == null) { l = new TerrainLayer(); AssetDatabase.CreateAsset(l, path); }
            l.diffuseTexture = AssetDatabase.LoadAssetAtPath<Texture2D>(BTCPaths.Root + "/Art/Textures/" + texture + "_A.png");
            l.normalMapTexture = AssetDatabase.LoadAssetAtPath<Texture2D>(BTCPaths.Root + "/Art/Textures/" + texture + "_N.png");
            l.tileSize = new Vector2(tile, tile);
            EditorUtility.SetDirty(l);
            return l;
        }

        private static void Sea(BTCAssets a, RealMapWorld w, Transform root)
        {
            Vector2 c = (w.Min + w.Max) * 0.5f, s = w.Max - w.Min;
            var sea = EditorUtil.Box("Sea_Bosphorus", root, new Vector3(c.x, RealMapWorld.SeaLevel - 0.1f, c.y), new Vector3(s.x + 6000f, 0.2f, s.y + 6000f), a.M("Water"), false);
            sea.layer = EditorUtil.Layer("Water");
            sea.GetComponent<Renderer>().shadowCastingMode = ShadowCastingMode.Off;
        }

        /// <summary>Stone quay walls along the coastline (land is on the left of OSM coastline ways).</summary>
        private static void Quays(BTCAssets a, RealMapWorld w, Transform root, RealMapAssetStore store)
        {
            var meshes = new ChunkedMeshes("Quay", false);
            foreach (var way in w.Osm.Ways.Values)
            {
                if (!way.Has("natural", "coastline")) continue;
                var line = w.Line(way);
                for (int i = 1; i < line.Count; i++)
                {
                    Vector2 p0 = line[i - 1], p1 = line[i];
                    if (!w.InBounds(p0, 1f) && !w.InBounds(p1, 1f)) continue;
                    Vector2 dir = (p1 - p0);
                    float len = dir.magnitude;
                    if (len < 0.2f) continue;
                    dir /= len;
                    Vector2 sea = new Vector2(dir.y, -dir.x) * 0.8f;      // right side = water
                    float top = Elevation.ShoreHeight + 0.35f;
                    Vector3 a0 = new Vector3(p0.x + sea.x, top, p0.y + sea.y), a1 = new Vector3(p1.x + sea.x, top, p1.y + sea.y);
                    var m = meshes.For("Quay_Stone", a0);
                    Vector3 down = Vector3.up * (RealMapWorld.SeaBed - top);
                    m.Quad(a0 + down, a0, a1, a1 + down, new Vector2(0, 0), new Vector2(0, 7), new Vector2(len, 7), new Vector2(len, 0));
                    // coping stone on top of the wall
                    Vector3 inl = new Vector3(-sea.x, 0f, -sea.y) * 1.2f;
                    m.Quad(a0 + inl, a1 + inl, a1, a0, new Vector2(0, 0), new Vector2(len, 0), new Vector2(len, 1), new Vector2(0, 1));
                }
            }
            meshes.Emit(a, EditorUtil.Empty("Quays", root).transform, store, 0.004f);
        }

        // ================================================================ roads

        private static string SurfaceMat(RoadSurface s) => s switch
        {
            RoadSurface.Cobble => "Cobblestone",
            RoadSurface.Paving => "Sidewalk",
            _ => "Asphalt_Wet",
        };

        private static bool IsBridge(OsmWay w) => w.Tag("bridge") != null && w.Tag("bridge") != "no";
        private static bool IsTunnel(OsmWay w) => w.Tag("tunnel") != null && w.Tag("tunnel") != "no" || w.Tag("layer") != null && w.Tag("layer").StartsWith("-");

        /// <summary>Highway ways tagged as bridges that actually cross the sea.</summary>
        private static HashSet<long> WaterBridgeWays(RealMapWorld w)
        {
            var set = new HashSet<long>();
            foreach (var way in w.Osm.Ways.Values)
            {
                if (way.Tag("highway") == null || !IsBridge(way) || IsTunnel(way)) continue;
                var line = Poly.Densify(w.Line(way), 4f);
                int wet = 0;
                foreach (var p in line) if (w.IsWater(p)) wet++;
                if (wet >= 2) set.Add(way.Id);
            }
            return set;
        }

        private static int Roads(BTCAssets a, RealMapWorld w, Transform root, RealMapAssetStore store, bool[] roadMask, Result res, HashSet<long> waterBridges)
        {
            var meshes = new ChunkedMeshes("Road", false, EditorUtil.Layer("Ground"), ShadowCastingMode.Off);
            var left = new List<Vector2>();
            var right = new List<Vector2>();
            int n = 0;
            foreach (var way in w.Osm.Ways.Values)
            {
                string hw = way.Tag("highway");
                if (hw == null || IsTunnel(way) || waterBridges.Contains(way.Id)) continue;
                var style = RoadStyle.For(hw, way.Tag("surface"), way.Tag("lanes"));
                if (style == null) continue;
                var st = style.Value;
                var line = w.Line(way);
                if (line.Count < 2) continue;
                if (way.IsClosed && (way.Has("area", "yes") || hw == "pedestrian"))
                {
                    Area(w, meshes, line, SurfaceMat(st.Surface), 0.05f + st.Priority * 0.006f);
                    n++;
                    continue;
                }
                line = Poly.Densify(line, w.Grid.Cell * 1.5f);
                float lift = 0.06f + st.Priority * 0.008f;
                Ribbon(w, meshes, line, st.Width * w.Settings.scale * 0.5f + 0.25f, SurfaceMat(st.Surface), lift, left, right);
                if (st.Markings && st.Width >= 8f) Dashes(w, meshes, line, lift + 0.004f);
                MarkRoad(w, roadMask, line, st.Width * 0.5f);
                if (st.Priority >= 1 && st.Priority <= 3 && n % 3 == 0)
                    for (int i = 0; i < line.Count; i += 12)
                        if (!w.IsWater(line[i])) res.SidewalkPoints.Add(w.Ground(line[i] + Perp(line, i) * (st.Width * 0.5f + 1.2f), 0.2f));
                // PART 8: kerbside parking on ordinary streets (cars you can get into)
                float hw2 = st.Width * w.Settings.scale * 0.5f;
                if (st.Priority >= 1 && st.Priority <= 4 && hw2 >= 3f && n % 2 == 0)
                    for (int i = 6; i < line.Count - 6; i += 22)
                    {
                        Vector2 pp = line[i] + Perp(line, i) * (hw2 - 1.25f);
                        if (w.IsWater(pp) || w.IsWater(line[i])) continue;
                        Vector2 d = line[i + 1] - line[i];
                        res.ParkingSpots.Add((w.Ground(pp, 0.35f), Mathf.Atan2(d.x, d.y) * Mathf.Rad2Deg));
                    }
                n++;
            }
            meshes.Emit(a, EditorUtil.Empty("Streets", root).transform, store, 0.006f);
            return n;
        }

        private static Vector2 Perp(List<Vector2> l, int i)
        {
            Vector2 d = i < l.Count - 1 ? l[i + 1] - l[i] : l[i] - l[i - 1];
            d.Normalize();
            return new Vector2(-d.y, d.x);
        }

        private static void Ribbon(RealMapWorld w, ChunkedMeshes meshes, List<Vector2> line, float half, string mat, float lift,
            List<Vector2> left, List<Vector2> right, System.Func<int, float> heightOf = null)
        {
            Poly.Offsets(line, half, left, right);
            float u = 0f;
            for (int i = 1; i < line.Count; i++)
            {
                float seg = Vector2.Distance(line[i - 1], line[i]);
                float h0 = heightOf != null ? heightOf(i - 1) : float.NaN, h1 = heightOf != null ? heightOf(i) : float.NaN;
                Vector3 V(Vector2 p, float hh) => new Vector3(p.x, (float.IsNaN(hh) ? w.HeightAt(p) : hh) + lift, p.y);
                var m = meshes.For(mat, new Vector3(line[i].x, 0f, line[i].y));
                m.Quad(V(left[i - 1], h0), V(left[i], h1), V(right[i], h1), V(right[i - 1], h0),
                    new Vector2(0, u), new Vector2(0, u + seg), new Vector2(half * 2f, u + seg), new Vector2(half * 2f, u));
                u += seg;
            }
        }

        private static void Dashes(RealMapWorld w, ChunkedMeshes meshes, List<Vector2> line, float lift)
        {
            float acc = 0f;
            for (int i = 1; i < line.Count; i++)
            {
                Vector2 a = line[i - 1], b = line[i];
                float seg = Vector2.Distance(a, b);
                if (seg < 0.01f) continue;
                Vector2 d = (b - a) / seg, n = new Vector2(-d.y, d.x) * 0.09f;
                for (float t = (6f - acc % 6f) % 6f; t < seg; t += 6f)
                {
                    Vector2 p0 = a + d * t, p1 = a + d * Mathf.Min(seg, t + 3f);
                    var m = meshes.For("Road_Marking", new Vector3(p0.x, 0f, p0.y));
                    Vector3 V(Vector2 p) => new Vector3(p.x, w.HeightAt(p) + lift, p.y);
                    m.Quad(V(p0 + n), V(p1 + n), V(p1 - n), V(p0 - n), Vector2.zero, Vector2.up, Vector2.one, Vector2.right);
                }
                acc += seg;
            }
        }

        private static void Area(RealMapWorld w, ChunkedMeshes meshes, List<Vector2> ring, string mat, float lift)
        {
            var poly = Poly.Clean(ring);
            if (poly.Count < 3) return;
            var tris = Poly.Triangulate(poly);
            var m = meshes.For(mat, new Vector3(poly[0].x, 0f, poly[0].y));
            int baseIndex = m.Count;
            foreach (var p in poly)
            {
                m.V.Add(new Vector3(p.x, w.HeightAt(p) + lift, p.y));
                m.UV.Add(p * 0.25f);
            }
            for (int i = 0; i < tris.Count; i += 3) { m.T.Add(baseIndex + tris[i]); m.T.Add(baseIndex + tris[i + 2]); m.T.Add(baseIndex + tris[i + 1]); }
        }

        private static void MarkRoad(RealMapWorld w, bool[] mask, List<Vector2> line, float half)
        {
            var g = w.Grid;
            for (int i = 1; i < line.Count; i++)
            {
                Vector2 d = line[i] - line[i - 1];
                Vector2 n = new Vector2(-d.y, d.x).normalized;
                for (float o = -half; o <= half; o += g.Cell * 0.9f) g.RasterLine(mask, line[i - 1] + n * o, line[i] + n * o);
            }
        }

        // ================================================================ bridges

        private static int Bridges(BTCAssets a, RealMapWorld w, Transform root, Transform dynamicRoot, RealMapAssetStore store, HashSet<long> waterBridges)
        {
            var ways = w.Osm.Ways.Values.Where(x => waterBridges.Contains(x.Id)).ToList();
            if (ways.Count == 0) return 0;

            // Group bridge ways that share nodes (one crossing = one chain).
            var parent = new Dictionary<long, long>();
            long Find(long v) { while (parent.TryGetValue(v, out var p) && p != v) v = p; return v; }
            void Union(long x, long y) { x = Find(x); y = Find(y); if (x != y) parent[x] = y; }
            var nodeOwner = new Dictionary<long, long>();
            foreach (var way in ways)
            {
                parent[way.Id] = way.Id;
                foreach (var nd in way.Nodes)
                {
                    if (nodeOwner.TryGetValue(nd, out var other)) Union(way.Id, other);
                    else nodeOwner[nd] = way.Id;
                }
            }
            var chains = ways.GroupBy(x => Find(x.Id)).ToList();

            var deck = new ChunkedMeshes("BridgeDeck", true, EditorUtil.Layer("Ground"));
            var walls = new ChunkedMeshes("BridgeSafetyWall", true);
            var structure = new ChunkedMeshes("BridgeStructure", false);
            var leds = new ChunkedMeshes("Tube_BridgeLED", false, 0, ShadowCastingMode.Off);
            var left = new List<Vector2>();
            var right = new List<Vector2>();
            int built = 0;
            var bigDecks = new List<(List<Vector2> line, List<float> hs)>();

            foreach (var chain in chains)
            {
                var decks = new List<(List<Vector2> line, List<float> hs)>();
                // node heights: clearance over water, ramps from land ends at a drivable grade
                var adj = new Dictionary<long, List<(long to, float d)>>();
                var pos = new Dictionary<long, Vector2>();
                float waterSpan = 0f;
                foreach (var way in chain)
                {
                    for (int i = 0; i < way.Nodes.Count; i++)
                    {
                        if (!w.Osm.Nodes.TryGetValue(way.Nodes[i], out var g)) continue;
                        pos[way.Nodes[i]] = w.Local(g);
                    }
                    for (int i = 1; i < way.Nodes.Count; i++)
                    {
                        long n0 = way.Nodes[i - 1], n1 = way.Nodes[i];
                        if (!pos.ContainsKey(n0) || !pos.ContainsKey(n1)) continue;
                        float d = Vector2.Distance(pos[n0], pos[n1]);
                        if (!adj.ContainsKey(n0)) adj[n0] = new List<(long, float)>();
                        if (!adj.ContainsKey(n1)) adj[n1] = new List<(long, float)>();
                        adj[n0].Add((n1, d)); adj[n1].Add((n0, d));
                        int steps = Mathf.Max(1, Mathf.CeilToInt(d / 4f));
                        for (int k = 0; k < steps; k++)
                            if (w.IsWater(Vector2.Lerp(pos[n0], pos[n1], (k + 0.5f) / steps))) waterSpan += d / steps;
                    }
                }
                if (waterSpan < 8f) continue;   // overpasses on land stay at street level
                // two directions of a dual carriageway double the span: use the longest single way's share
                float span = waterSpan / Mathf.Max(1, chain.Count(x => x.Tag("oneway") == "yes") >= 2 ? 2 : 1);
                float clearance = BridgeProfile.ClearanceFor(span);

                var ends = adj.Where(kv => kv.Value.Count == 1 && !w.IsWater(pos[kv.Key])).Select(kv => kv.Key).ToList();
                var endHeights = ends.Select(e => w.HeightAt(pos[e])).ToList();
                var distFromEnd = ends.Select(e => Dijkstra(adj, e)).ToList();
                var heights = new Dictionary<long, float>();
                foreach (var nd in pos.Keys)
                {
                    var ds = distFromEnd.Select(m => m.TryGetValue(nd, out var dd) ? dd : 1e6f).ToList();
                    float hgt = ends.Count == 0 ? clearance : BridgeProfile.Height(clearance, endHeights, ds);
                    if (!w.IsWater(pos[nd])) hgt = Mathf.Max(hgt, w.HeightAt(pos[nd]));
                    heights[nd] = hgt;
                }

                foreach (var way in chain)
                {
                    var ids = way.Nodes.Where(pos.ContainsKey).ToList();
                    if (ids.Count < 2) continue;
                    // densify with interpolated heights
                    var line = new List<Vector2>();
                    var hs = new List<float>();
                    for (int i = 0; i < ids.Count; i++)
                    {
                        if (i > 0)
                        {
                            float d = Vector2.Distance(pos[ids[i - 1]], pos[ids[i]]);
                            int steps = Mathf.FloorToInt(d / 6f);
                            for (int k = 1; k <= steps; k++)
                            {
                                float t = k / (float)(steps + 1);
                                line.Add(Vector2.Lerp(pos[ids[i - 1]], pos[ids[i]], t));
                                hs.Add(Mathf.Lerp(heights[ids[i - 1]], heights[ids[i]], t));
                            }
                        }
                        line.Add(pos[ids[i]]);
                        hs.Add(heights[ids[i]]);
                    }
                    decks.Add((line, hs));
                    var style = RoadStyle.For(way.Tag("highway"), way.Tag("surface"), way.Tag("lanes")) ?? new RoadStyle(7f, RoadSurface.Asphalt, 2, false);
                    float half = style.Width * w.Settings.scale * 0.5f + 0.6f;
                    // road surface (with collider) + deck box sides
                    Ribbon(w, deck, line, half, SurfaceMat(style.Surface), 0.0f, left, right, i => hs[i]);
                    Poly.Offsets(line, half, left, right);
                    for (int i = 1; i < line.Count; i++)
                    {
                        Vector3 L0 = new Vector3(left[i - 1].x, hs[i - 1], left[i - 1].y), L1 = new Vector3(left[i].x, hs[i], left[i].y);
                        Vector3 R0 = new Vector3(right[i - 1].x, hs[i - 1], right[i - 1].y), R1 = new Vector3(right[i].x, hs[i], right[i].y);
                        Vector3 dn = Vector3.down * 1.6f;
                        float seg = Vector2.Distance(line[i - 1], line[i]);
                        var s = structure.For("Concrete", L0);
                        s.Quad(L1 + dn, L1, L0, L0 + dn, Vector2.zero, Vector2.up, Vector2.one * seg, Vector2.right * seg);           // left side
                        s.Quad(R0 + dn, R0, R1, R1 + dn, Vector2.zero, Vector2.up, Vector2.one * seg, Vector2.right * seg);           // right side
                        s.Quad(L0 + dn, R0 + dn, R1 + dn, L1 + dn, Vector2.zero, Vector2.up, Vector2.one * seg, Vector2.right * seg); // underside
                        // railings (visible) and invisible safety walls
                        var rl = structure.For("Metal_Dark", L0);
                        Vector3 up = Vector3.up * 1.15f;
                        rl.Quad(L0, L0 + up, L1 + up, L1, Vector2.zero, Vector2.up, Vector2.one, Vector2.right);
                        rl.Quad(L1, L1 + up, L0 + up, L0, Vector2.zero, Vector2.up, Vector2.one, Vector2.right);
                        rl.Quad(R1, R1 + up, R0 + up, R0, Vector2.zero, Vector2.up, Vector2.one, Vector2.right);
                        rl.Quad(R0, R0 + up, R1 + up, R1, Vector2.zero, Vector2.up, Vector2.one, Vector2.right);
                        var sw = walls.For("Metal_Dark", L0);
                        Vector3 tall = Vector3.up * 4f;
                        sw.Quad(L0, L0 + tall, L1 + tall, L1, Vector2.zero, Vector2.up, Vector2.one, Vector2.right);
                        sw.Quad(L1, L1 + tall, L0 + tall, L0, Vector2.zero, Vector2.up, Vector2.one, Vector2.right);
                        sw.Quad(R1, R1 + tall, R0 + tall, R0, Vector2.zero, Vector2.up, Vector2.one, Vector2.right);
                        sw.Quad(R0, R0 + tall, R1 + tall, R1, Vector2.zero, Vector2.up, Vector2.one, Vector2.right);
                        // neon fascia under the deck edge (the PART 6 bridge look)
                        var led = leds.For("Bridge_Lights", L0);
                        Vector3 f = Vector3.down * 0.45f, f2 = Vector3.down * 0.7f;
                        led.Quad(L1 + f2, L1 + f, L0 + f, L0 + f2, Vector2.zero, Vector2.up, Vector2.one, Vector2.right);
                        led.Quad(R0 + f2, R0 + f, R1 + f, R1 + f2, Vector2.zero, Vector2.up, Vector2.one, Vector2.right);
                    }
                    // piers under city bridges / approach viaducts (not under a suspension span)
                    float acc = 0f;
                    for (int i = 1; i < line.Count; i++)
                    {
                        acc += Vector2.Distance(line[i - 1], line[i]);
                        if (acc < 35f) continue;
                        acc = 0f;
                        float top = hs[i] - 1.6f, bottom = w.IsWater(line[i]) ? RealMapWorld.SeaBed : w.HeightAt(line[i]) - 0.5f;
                        if (top - bottom < 2f || (clearance > 40f && w.IsWater(line[i]))) continue;
                        var dir = (line[i] - line[i - 1]).normalized;
                        Vector3 c = new Vector3(line[i].x, (top + bottom) * 0.5f, line[i].y);
                        structure.For("Concrete", c).Box(c, new Vector3(dir.y, 0f, -dir.x) * (half * 0.6f), Vector3.up * ((top - bottom) * 0.5f), new Vector3(dir.x, 0f, dir.y) * 1.2f);
                    }
                }

                if (clearance > 40f) bigDecks.AddRange(decks);
                built++;
            }

            // strait bridges: the two carriageways are separate OSM ways - one set of towers straddles both
            while (bigDecks.Count > 0)
            {
                var seed = bigDecks.OrderByDescending(d => Poly.Length(d.line)).First();
                Vector2 c0 = Poly.Centroid(seed.line);
                var group = bigDecks.Where(d => Vector2.Distance(Poly.Centroid(d.line), c0) < 150f).ToList();
                foreach (var g in group) bigDecks.Remove(g);
                if (Poly.Length(seed.line) > 300f) SuspensionTowers(w, group, structure, leds);
            }

            var broot = EditorUtil.Empty("Bridges", root).transform;
            deck.Emit(a, broot, store, 0f);
            walls.Emit(a, broot, store, 0f);
            foreach (Transform t in broot) if (t.name.StartsWith("BridgeSafetyWall")) Object.DestroyImmediate(t.GetComponent<MeshRenderer>());
            structure.Emit(a, broot, store, 0.003f);
            var ledRoot = EditorUtil.Empty("Bridge_LEDs (PART 7)", dynamicRoot).transform;
            leds.Emit(a, ledRoot, store, 0f);
            var show = ledRoot.gameObject.AddComponent<BridgeLightShow>();
            EditorUtil.SetRefs(show, "targets", ledRoot.GetComponentsInChildren<Renderer>().Where(r => r.name.Contains("Bridge_LED")).ToArray());
            return built;
        }

        private static Dictionary<long, float> Dijkstra(Dictionary<long, List<(long to, float d)>> adj, long start)
        {
            var dist = new Dictionary<long, float> { [start] = 0f };
            var open = new SortedSet<(float, long)> { (0f, start) };
            while (open.Count > 0)
            {
                var (d, n) = open.Min;
                open.Remove(open.Min);
                if (d > dist[n]) continue;
                foreach (var (to, len) in adj[n])
                {
                    float nd = d + len;
                    if (!dist.TryGetValue(to, out var old) || nd < old)
                    {
                        dist[to] = nd;
                        open.Add((nd, to));
                    }
                }
            }
            return dist;
        }

        /// <summary>Towers where the long bridge meets the shore, LED main cables between them, hangers down to the deck.</summary>
        private static void SuspensionTowers(RealMapWorld w, List<(List<Vector2> line, List<float> hs)> decks,
            ChunkedMeshes structure, ChunkedMeshes leds)
        {
            var main = decks.OrderByDescending(d => Poly.Length(d.line)).First();
            var line = main.line;
            if (line.Count < 4) return;
            float DeckAt(Vector2 p)
            {
                int best = 0; float bd = float.MaxValue;
                for (int i = 0; i < line.Count; i++) { float d = (line[i] - p).sqrMagnitude; if (d < bd) { bd = d; best = i; } }
                return main.hs[best];
            }
            int first = -1, last = -1;
            for (int i = 0; i < line.Count; i++) if (w.IsWater(line[i])) { if (first < 0) first = i; last = i; }
            if (first < 0 || last - first < 10) return;
            Vector2 dir = (line[last] - line[first]).normalized, side = new Vector2(-dir.y, dir.x);
            Vector2 t0 = line[Mathf.Max(0, first - 2)], t1 = line[Mathf.Min(line.Count - 1, last + 2)];
            float spread = 16f;
            if (decks.Count > 1)
            {   // the other carriageway runs beside this one: the towers straddle both
                var other = decks.Where(d => d.line != line).OrderByDescending(d => Poly.Length(d.line)).First();
                float off = Vector2.Dot(Poly.Centroid(other.line) - (t0 + t1) * 0.5f, side);
                if (Mathf.Abs(off) < 60f)
                {
                    t0 += side * (off * 0.5f); t1 += side * (off * 0.5f);
                    spread = Mathf.Abs(off) * 0.5f + 16f;
                }
            }
            float h0 = DeckAt(t0), h1 = DeckAt(t1);
            float towerTop = Mathf.Max(h0, h1) + 100f;
            foreach (var (t, dh) in new[] { (t0, h0), (t1, h1) })
            {
                float baseY = w.IsWater(t) ? RealMapWorld.SeaBed : w.HeightAt(t) - 1f;
                foreach (float s in new[] { -1f, 1f })
                {
                    Vector2 leg = t + side * (spread * s);
                    Vector3 c = new Vector3(leg.x, (towerTop + baseY) * 0.5f, leg.y);
                    structure.For("Bridge_Steel", c).Box(c, new Vector3(side.x, 0f, side.y) * 2.6f, Vector3.up * ((towerTop - baseY) * 0.5f), new Vector3(dir.x, 0f, dir.y) * 3.4f);
                    Vector3 sc = new Vector3(leg.x - dir.x * 3.45f, (towerTop + dh) * 0.5f, leg.y - dir.y * 3.45f);
                    leds.For("Bridge_LED", sc).Box(sc, new Vector3(side.x, 0f, side.y) * 0.25f, Vector3.up * ((towerTop - dh) * 0.5f - 4f), new Vector3(dir.x, 0f, dir.y) * 0.08f);
                }
                foreach (float by in new[] { towerTop - 3f, (towerTop + dh) * 0.5f, dh - 4f })
                {
                    Vector3 c = new Vector3(t.x, by, t.y);
                    structure.For("Bridge_Steel", c).Box(c, new Vector3(side.x, 0f, side.y) * (spread + 2.6f), Vector3.up * 1.8f, new Vector3(dir.x, 0f, dir.y) * 2.6f);
                }
            }
            float span = Vector2.Distance(t0, t1);
            foreach (float s in new[] { -1f, 1f })
            {
                Vector2 o = side * (spread * s);
                Vector3 Cable(float u)   // u in [-0.3, 1.3]; outside [0,1] = back-stays down to the deck
                {
                    Vector2 p = Vector2.LerpUnclamped(t0, t1, u);
                    float deck = DeckAt(p);
                    float y;
                    if (u < 0f) y = Mathf.Lerp(towerTop - 2f, deck + 2f, -u / 0.3f);
                    else if (u > 1f) y = Mathf.Lerp(towerTop - 2f, deck + 2f, (u - 1f) / 0.3f);
                    else { float k = (u - 0.5f) * 2f; float low = deck + 5f; y = low + (towerTop - 2f - low) * k * k; }
                    return new Vector3(p.x + o.x, y, p.y + o.y);
                }
                const int segs = 90;
                for (int i = 0; i < segs; i++)
                {
                    float u0 = -0.3f + 1.6f * i / segs, u1 = -0.3f + 1.6f * (i + 1) / segs;
                    Vector3 p0 = Cable(u0), p1 = Cable(u1);
                    Vector3 d = p1 - p0, c = (p0 + p1) * 0.5f;
                    Vector3 r = Vector3.Cross(Vector3.up, d).normalized * 0.45f, up = Vector3.Cross(d, r).normalized * 0.45f;
                    leds.For("Bridge_LED", c).Box(c, r, up, d * 0.5f);
                }
                for (float u = 0.03f; u < 0.97f; u += 14f / Mathf.Max(100f, span))
                {
                    Vector3 top = Cable(u);
                    float deck = DeckAt(new Vector2(top.x - o.x, top.z - o.y));
                    if (top.y - deck < 2f) continue;
                    Vector3 c = new Vector3(top.x, (top.y + deck) * 0.5f, top.z);
                    structure.For("Bridge_Steel", c).Box(c, Vector3.right * 0.08f, Vector3.up * ((top.y - deck) * 0.5f), Vector3.forward * 0.08f);
                }
            }
        }

        // ================================================================ buildings

        private sealed class Footprint
        {
            public long Id;
            public List<Vector2> Ring;
            public Dictionary<string, string> Tags;
            public string Tag(string k) => Tags != null && Tags.TryGetValue(k, out var v) ? v : null;
        }

        private static int Buildings(BTCAssets a, RealMapWorld w, Transform root, RealMapAssetStore store, bool[] roadMask, Result res)
        {
            var list = new List<Footprint>();
            foreach (var way in w.Osm.Ways.Values)
            {
                if (way.Tags == null || !way.Tags.ContainsKey("building") || !way.IsClosed) continue;
                list.Add(new Footprint { Id = way.Id, Ring = w.Line(way), Tags = way.Tags });
            }
            foreach (var rel in w.Osm.Relations)
            {
                if (!rel.Has("type", "multipolygon") || rel.Tags == null || !rel.Tags.ContainsKey("building")) continue;
                foreach (var ring in w.Osm.OuterRings(rel))
                {
                    var pts = new List<Vector2>();
                    foreach (var id in ring) if (w.Osm.Nodes.TryGetValue(id, out var g)) pts.Add(w.Local(g));
                    list.Add(new Footprint { Id = rel.Id, Ring = pts, Tags = rel.Tags });
                }
            }
            float radius = w.Settings.buildingRadius * w.Settings.scale;
            var chosen = list.Select(f => (f, c: Poly.Centroid(f.Ring)))
                             .Where(x => x.c.magnitude < radius && w.InBounds(x.c) && !w.Excluded(x.c) && !w.IsWater(x.c))
                             .OrderBy(x => x.c.sqrMagnitude).Take(w.Settings.maxBuildings).ToList();

            var meshes = new ChunkedMeshes("Building", true);
            var shops = new ChunkedMeshes("Shop_Glass", false, 0, ShadowCastingMode.Off);
            var neon = new ChunkedMeshes("Tube_RoofNeon", false, 0, ShadowCastingMode.Off);
            var galata = w.Local(41.02562, 28.97418);
            int built = 0, mosqueModels = 0, signs = 0;
            var signRoot = EditorUtil.Empty("NeonSigns", root).transform;
            var mosqueRoot = EditorUtil.Empty("Mosques", root).transform;
            string[] neonMats = { "Neon_Cyan", "Neon_Pink", "Neon_Gold", "Neon_Orange" };

            foreach (var (f, c) in chosen)
            {
                var poly = Poly.Clean(f.Ring, 0.3f);
                if (poly.Count < 3) continue;
                float area = Poly.SignedArea(poly);
                if (area < 12f) continue;
                string type = f.Tag("building");
                if (type == "roof" || type == "construction" || f.Tag("name") == "Galata Kulesi") continue;
                var rng = new System.Random((int)(f.Id ^ (f.Id >> 32)));

                float minH = float.MaxValue, maxH = float.MinValue, sum = 0f;
                foreach (var p in poly) { float h = w.HeightAt(p); minH = Mathf.Min(minH, h); maxH = Mathf.Max(maxH, h); sum += h; }
                float avg = sum / poly.Count;
                float height = BuildingHeight(f, type, rng) * Mathf.Lerp(1f, w.Settings.scale, 0.5f);
                bool mosque = type == "mosque" || (f.Tag("amenity") == "place_of_worship" && f.Tag("religion") == "muslim");
                if (mosque)
                {
                    res.Mosques++;
                    if (mosqueModels < w.Settings.fullMosqueModels && area > 150f)
                    {
                        mosqueModels++;
                        OrientedBox(poly, out var oc, out var oSize, out float oYaw);
                        float scale = Mathf.Clamp(Mathf.Min(oSize.x, oSize.y) / 34f, 0.3f, 2.2f);
                        IstanbulScenery.Mosque(a, mosqueRoot, new Vector3(oc.x, minH, oc.y), scale, new System.Random((int)f.Id), true, area > 1500f ? 4 : area > 500f ? 2 : 1);
                        mosqueRoot.GetChild(mosqueRoot.childCount - 1).rotation = Quaternion.Euler(0f, oYaw, 0f);
                        continue;
                    }
                    height = Mathf.Min(height, 10f);
                }

                string mat = PickMaterial(f, type, height, c, galata, rng);
                float baseY = minH - 0.4f, top = Mathf.Max(avg + height, maxH + 3f);
                if (BTCAssetFactory.HasFacades && !mat.StartsWith("Mosque"))
                    top = baseY + Mathf.Max(2f, Mathf.Round((top - baseY - 0.6f) / BTCAssetFactory.FloorHeight)) * BTCAssetFactory.FloorHeight + 0.6f;

                var m = meshes.For(mat, new Vector3(c.x, 0f, c.y));
                float u = 0f;
                for (int i = 0; i < poly.Count; i++)
                {
                    Vector2 p0 = poly[i], p1 = poly[(i + 1) % poly.Count];
                    float len = Vector2.Distance(p0, p1);
                    Vector3 b0 = new Vector3(p0.x, baseY, p0.y), b1 = new Vector3(p1.x, baseY, p1.y);
                    Vector3 h0 = new Vector3(p0.x, top, p0.y), h1 = new Vector3(p1.x, top, p1.y);
                    m.Quad(b0, h0, h1, b1, new Vector2(u, 0f), new Vector2(u, top - baseY), new Vector2(u + len, top - baseY), new Vector2(u + len, 0f));

                    // lit shop window on walls that face a street
                    if (len > 3.5f && !mosque)
                    {
                        Vector2 d = (p1 - p0) / len, outN = new Vector2(d.y, -d.x);
                        Vector2 midP = (p0 + p1) * 0.5f;
                        if (w.Grid.SampleMask(roadMask, midP + outN * 5f) && w.Grid.SampleMask(roadMask, midP + outN * 3f) == true)
                        {
                            float g0 = w.HeightAt(p0) + 0.3f, g1 = w.HeightAt(p1) + 0.3f;
                            Vector2 a0 = p0 + d * 0.4f + outN * 0.06f, a1 = p1 - d * 0.4f + outN * 0.06f;
                            var s = shops.For("Shop_Glass", b0);
                            s.Quad(new Vector3(a0.x, g0, a0.y), new Vector3(a0.x, g0 + 2.6f, a0.y), new Vector3(a1.x, g1 + 2.6f, a1.y), new Vector3(a1.x, g1, a1.y),
                                Vector2.zero, Vector2.up, Vector2.one, Vector2.right);
                        }
                    }
                    u += len;
                }
                // roof
                var roof = meshes.For(mosque ? "Mosque_Dome" : "Roof_Dark", new Vector3(c.x, 0f, c.y));
                var tris = Poly.Triangulate(poly);
                int bi = roof.Count;
                foreach (var p in poly) { roof.V.Add(new Vector3(p.x, top, p.y)); roof.UV.Add(p * 0.2f); }
                for (int i = 0; i < tris.Count; i += 3) { roof.T.Add(bi + tris[i]); roof.T.Add(bi + tris[i + 2]); roof.T.Add(bi + tris[i + 1]); }

                if (mosque)   // small mosque: dome on the roof
                {
                    float r = Mathf.Sqrt(area / Mathf.PI) * 0.6f;
                    Vector3 dc = new Vector3(c.x, top, c.y);
                    roof.Box(dc + Vector3.up * r * 0.35f, Vector3.right * r * 0.7f, Vector3.up * r * 0.35f, Vector3.forward * r * 0.7f);
                }
                else if (height >= 12f && rng.NextDouble() < 0.07)   // neon crown
                {
                    string nm = neonMats[rng.Next(neonMats.Length)];
                    for (int i = 0; i < poly.Count; i++)
                    {
                        Vector2 p0 = poly[i], p1 = poly[(i + 1) % poly.Count];
                        Vector3 cc = new Vector3((p0.x + p1.x) * 0.5f, top + 0.35f, (p0.y + p1.y) * 0.5f);
                        Vector2 d = (p1 - p0) * 0.5f;
                        neon.For(nm, cc).Box(cc, new Vector3(d.x, 0f, d.y), Vector3.up * 0.07f, new Vector3(-d.y, 0f, d.x).normalized * 0.07f);
                    }
                }

                // neon signs on the street side of mid-rise buildings close to the action
                if (signs < w.Settings.neonSigns && height >= 9f && c.magnitude < 1800f * w.Settings.scale && rng.NextDouble() < 0.12)
                {
                    int best = -1; float bestLen = 4f;
                    for (int i = 0; i < poly.Count; i++)
                    {
                        Vector2 p0 = poly[i], p1 = poly[(i + 1) % poly.Count];
                        float len = Vector2.Distance(p0, p1);
                        Vector2 d = (p1 - p0) / Mathf.Max(0.01f, len), outN = new Vector2(d.y, -d.x);
                        if (len > bestLen && w.Grid.SampleMask(roadMask, (p0 + p1) * 0.5f + outN * 5f)) { bestLen = len; best = i; }
                    }
                    if (best >= 0)
                    {
                        Vector2 p0 = poly[best], p1 = poly[(best + 1) % poly.Count];
                        Vector2 d = (p1 - p0).normalized, outN = new Vector2(d.y, -d.x), mp = (p0 + p1) * 0.5f;
                        var at = new Vector3(mp.x + outN.x * 0.15f, w.HeightAt(mp) + 4.4f + (float)rng.NextDouble() * 2f, mp.y + outN.y * 0.15f);
                        SceneCommon.NeonSign(a, signRoot, at, new Vector3(outN.x, 0f, outN.y), SceneCommon.NeonTexts[rng.Next(SceneCommon.NeonTexts.Length)],
                            rng.Next(4), Mathf.Min(bestLen - 1.5f, 6f), 1.1f);
                        signs++;
                    }
                }
                built++;
            }
            meshes.Emit(a, EditorUtil.Empty("Buildings", root).transform, store, 0.008f);
            shops.Emit(a, EditorUtil.Empty("ShopFronts", root).transform, store, 0.01f);
            neon.Emit(a, EditorUtil.Empty("RoofNeon", root).transform, store, 0.003f);
            return built;
        }

        private static float BuildingHeight(Footprint f, string type, System.Random rng)
        {
            float h = OsmData.ParseMeters(f.Tag("height"), -1f);
            if (h > 0f) return h;
            float levels = OsmData.ParseMeters(f.Tag("building:levels"), -1f);
            if (levels > 0f) return levels * BTCAssetFactory.FloorHeight + 1f + OsmData.ParseMeters(f.Tag("roof:levels"), 0f) * 2.5f;
            switch (type)
            {
                case "house": case "detached": case "terrace": return 7f + (float)rng.NextDouble() * 4f;
                case "garage": case "garages": case "shed": case "kiosk": case "service": return 3.5f;
                case "mosque": case "church": case "synagogue": return 12f;
                case "industrial": case "warehouse": return 9f;
                case "commercial": case "office": case "hotel": return 16f + (float)rng.NextDouble() * 16f;
                case "apartments": case "residential": return 13f + (float)rng.NextDouble() * 9f;
                default: return 10f + (float)rng.NextDouble() * 12f;   // typical 3-7 storey Beyoğlu block
            }
        }

        private static string PickMaterial(Footprint f, string type, float height, Vector2 c, Vector2 galata, System.Random rng)
        {
            if (height >= 32f || type == "office" && height > 20f) return rng.NextDouble() < 0.75 ? "Glass_Tower" : "Apt_Gray";
            bool historicQuarter = Vector2.Distance(c, galata) < 1300f || f.Tag("historic") != null || f.Tag("heritage") != null;
            if (type == "palace" || f.Tag("historic") == "palace") return "Facade_Cream";
            if (historicQuarter) return rng.NextDouble() < 0.85 ? Historic[rng.Next(Historic.Length)] : Apartments[rng.Next(Apartments.Length)];
            return rng.NextDouble() < 0.7 ? Apartments[rng.Next(Apartments.Length)] : Historic[rng.Next(Historic.Length)];
        }

        /// <summary>Smallest-area rectangle aligned with one of the polygon's edges.</summary>
        private static void OrientedBox(List<Vector2> poly, out Vector2 center, out Vector2 size, out float yawDeg)
        {
            float best = float.MaxValue;
            center = Poly.Centroid(poly); size = Vector2.one; yawDeg = 0f;
            for (int i = 0; i < poly.Count; i++)
            {
                Vector2 e = (poly[(i + 1) % poly.Count] - poly[i]).normalized;
                if (e.sqrMagnitude < 0.5f) continue;
                Vector2 n = new Vector2(-e.y, e.x);
                float minU = float.MaxValue, maxU = float.MinValue, minV = float.MaxValue, maxV = float.MinValue;
                foreach (var p in poly)
                {
                    float uu = Vector2.Dot(p, e), vv = Vector2.Dot(p, n);
                    minU = Mathf.Min(minU, uu); maxU = Mathf.Max(maxU, uu); minV = Mathf.Min(minV, vv); maxV = Mathf.Max(maxV, vv);
                }
                float ar = (maxU - minU) * (maxV - minV);
                if (ar < best)
                {
                    best = ar;
                    size = new Vector2(maxU - minU, maxV - minV);
                    center = e * ((minU + maxU) * 0.5f) + n * ((minV + maxV) * 0.5f);
                    yawDeg = Mathf.Atan2(e.x, e.y) * Mathf.Rad2Deg;
                }
            }
        }

        // ================================================================ trees, lamps, rails

        private static int Trees(BTCAssets a, RealMapWorld w, Transform root, RealMapAssetStore store)
        {
            var spots = new List<Vector2>();
            foreach (var p in w.Osm.Pois) if (p.Tag("natural") == "tree") spots.Add(w.Local(p.Pos));
            var rng = new System.Random(77);
            foreach (var way in w.Osm.Ways.Values)
            {
                if (way.Has("natural", "tree_row"))
                    foreach (var p in Poly.Densify(w.Line(way), 7f)) spots.Add(p);
                if (!way.IsClosed || !IsGreen(way) || way.Has("leisure", "pitch")) continue;
                var poly = Poly.Clean(w.Line(way));
                if (poly.Count < 3) continue;
                float area = Poly.SignedArea(poly);
                int n = Mathf.Min(400, Mathf.RoundToInt(area / 110f));
                Vector2 mn = poly[0], mx = poly[0];
                foreach (var p in poly) { mn = Vector2.Min(mn, p); mx = Vector2.Max(mx, p); }
                for (int i = 0, tries = 0; i < n && tries < n * 4; tries++)
                {
                    var p = new Vector2(Mathf.Lerp(mn.x, mx.x, (float)rng.NextDouble()), Mathf.Lerp(mn.y, mx.y, (float)rng.NextDouble()));
                    if (!Poly.Contains(poly, p)) continue;
                    spots.Add(p);
                    i++;
                }
            }
            var chosen = spots.Where(p => w.InBounds(p) && !w.IsWater(p) && !w.Excluded(p)).OrderBy(p => p.sqrMagnitude).Take(w.Settings.maxTrees).ToList();
            var meshes = new ChunkedMeshes("Trees", false);
            foreach (var p in chosen)
            {
                float s = 0.8f + (float)rng.NextDouble() * 0.6f;
                Vector3 g = w.Ground(p);
                meshes.For("Palm_Trunk", g).Box(g + Vector3.up * 1.6f * s, Vector3.right * 0.16f * s, Vector3.up * 1.6f * s, Vector3.forward * 0.16f * s);
                Canopy(meshes.For("Tree_Leaves", g), g + Vector3.up * 4.3f * s, 2.1f * s, rng);
            }
            meshes.Emit(a, EditorUtil.Empty("Trees", root).transform, store, 0.004f);
            return chosen.Count;
        }

        private static readonly Vector3[] Ico =
        {
            new Vector3(0, 1, 0), new Vector3(0.894f, 0.447f, 0), new Vector3(0.276f, 0.447f, 0.851f), new Vector3(-0.724f, 0.447f, 0.526f),
            new Vector3(-0.724f, 0.447f, -0.526f), new Vector3(0.276f, 0.447f, -0.851f), new Vector3(0.724f, -0.447f, 0.526f),
            new Vector3(-0.276f, -0.447f, 0.851f), new Vector3(-0.894f, -0.447f, 0), new Vector3(-0.276f, -0.447f, -0.851f),
            new Vector3(0.724f, -0.447f, -0.526f), new Vector3(0, -1, 0),
        };
        private static readonly int[] IcoTris =
        {
            0,2,1, 0,3,2, 0,4,3, 0,5,4, 0,1,5, 1,2,6, 2,3,7, 3,4,8, 4,5,9, 5,1,10,
            6,2,7, 7,3,8, 8,4,9, 9,5,10, 10,1,6, 11,6,7, 11,7,8, 11,8,9, 11,9,10, 11,10,6,
        };

        private static void Canopy(MeshData m, Vector3 c, float r, System.Random rng)
        {
            int bi = m.Count;
            for (int i = 0; i < Ico.Length; i++)
            {
                float k = 0.85f + 0.3f * (float)rng.NextDouble();
                m.V.Add(c + new Vector3(Ico[i].x * r * k, Ico[i].y * r * 0.85f * k, Ico[i].z * r * k));
                m.UV.Add(new Vector2(Ico[i].x, Ico[i].z));
            }
            for (int i = 0; i < IcoTris.Length; i++) m.T.Add(bi + IcoTris[i]);
        }

        private static int Lamps(BTCAssets a, RealMapWorld w, Transform root, RealMapAssetStore store)
        {
            var spots = new List<(Vector2 p, Vector2 face)>();
            foreach (var p in w.Osm.Pois) if (p.Tag("highway") == "street_lamp") spots.Add((w.Local(p.Pos), Vector2.zero));
            foreach (var way in w.Osm.Ways.Values)
            {
                string hw = way.Tag("highway");
                if (hw == null || IsBridge(way) || IsTunnel(way)) continue;
                var st = RoadStyle.For(hw);
                if (st == null || st.Value.Priority < 3) continue;
                var line = w.Line(way);
                float acc = 0f; int side = 1;
                for (int i = 1; i < line.Count; i++)
                {
                    float seg = Vector2.Distance(line[i - 1], line[i]);
                    if (seg < 0.01f) continue;
                    Vector2 d = (line[i] - line[i - 1]) / seg, n = new Vector2(-d.y, d.x);
                    for (float t = (32f - acc % 32f) % 32f; t < seg; t += 32f)
                    {
                        spots.Add((line[i - 1] + d * t + n * (side * (st.Value.Width * 0.5f + 0.8f)), -n * side));
                        side = -side;
                    }
                    acc += seg;
                }
            }
            var chosen = spots.Where(s => w.InBounds(s.p) && !w.IsWater(s.p) && !w.Excluded(s.p)).OrderBy(s => s.p.sqrMagnitude).Take(w.Settings.maxStreetLamps).ToList();
            var meshes = new ChunkedMeshes("StreetLamp", false);
            var heads = new ChunkedMeshes("StreetLamp_Lamp_Head", false, 0, ShadowCastingMode.Off);
            var lroot = EditorUtil.Empty("StreetLamps", root).transform;
            int lights = 0;
            foreach (var (p, face) in chosen)
            {
                Vector3 g = w.Ground(p);
                Vector3 f = face.sqrMagnitude > 0.1f ? new Vector3(face.x, 0f, face.y) : Vector3.forward;
                meshes.For("Metal_Dark", g).Box(g + Vector3.up * 3.5f, Vector3.right * 0.08f, Vector3.up * 3.5f, Vector3.forward * 0.08f);
                meshes.For("Metal_Dark", g).Box(g + Vector3.up * 6.9f + f * 0.8f, Vector3.Cross(Vector3.up, f) * 0.06f, Vector3.up * 0.06f, f * 0.85f);
                Vector3 head = g + Vector3.up * 6.8f + f * 1.6f;
                heads.For("Lamp_Head", head).Box(head, Vector3.Cross(Vector3.up, f) * 0.18f, Vector3.up * 0.06f, f * 0.32f);
                if (lights < w.Settings.realLampLights)
                {
                    var l = EditorUtil.Empty("StreetLampLight", lroot, head - Vector3.up * 0.3f).AddComponent<Light>();
                    l.type = LightType.Point;
                    l.range = 18f;
                    l.intensity = 2.6f;
                    l.color = new Color(1f, 0.78f, 0.5f);
                    l.shadows = LightShadows.None;
                    lights++;
                }
            }
            meshes.Emit(a, lroot, store, 0.003f);
            heads.Emit(a, lroot, store, 0.003f);
            return chosen.Count;
        }

        private static void Rails(BTCAssets a, RealMapWorld w, Transform root, RealMapAssetStore store, Result res)
        {
            var meshes = new ChunkedMeshes("TramRail", false, 0, ShadowCastingMode.Off);
            var left = new List<Vector2>();
            var right = new List<Vector2>();
            var tramWays = w.Osm.Ways.Values.Where(x => x.Has("railway", "tram") && !IsTunnel(x)).ToList();
            foreach (var way in tramWays)
            {
                if (IsBridge(way)) continue;
                var line = Poly.Densify(w.Line(way), 3f);
                if (line.Count < 2) continue;
                foreach (float off in new[] { -0.72f, 0.72f })
                {
                    Poly.Offsets(line, Mathf.Abs(off), left, right);
                    var rail = off < 0 ? right : left;
                    Ribbon(w, meshes, rail, 0.05f, "Metal_Dark", 0.12f, new List<Vector2>(), new List<Vector2>());
                }
            }
            meshes.Emit(a, EditorUtil.Empty("TramRails", root).transform, store, 0.004f);

            // longest connected tram line near the origin -> the nostalgic tram's route
            var chain = LongestChain(tramWays, w);
            if (chain.Count > 1)
            {
                var pts = new List<Vector3>();
                foreach (var p in Poly.Densify(chain, 25f))
                    pts.Add(new Vector3(p.x, w.IsWater(p) ? BridgeHeightGuess(w) : w.HeightAt(p) + 0.05f, p.y));
                res.TramLines.Add(pts);
            }
        }

        private static float BridgeHeightGuess(RealMapWorld w) => BridgeProfile.ClearanceFor(400f);

        private static List<Vector2> LongestChain(List<OsmWay> ways, RealMapWorld w)
        {
            var parts = ways.Where(x => x.Nodes.Count > 1).Select(x => new List<long>(x.Nodes)).ToList();
            // join end-to-end greedily (reuses the ring joiner logic but keeps open lines)
            var lines = new List<List<long>>();
            while (parts.Count > 0)
            {
                var cur = parts[0]; parts.RemoveAt(0);
                bool grew = true;
                while (grew)
                {
                    grew = false;
                    for (int i = 0; i < parts.Count; i++)
                    {
                        var o = parts[i];
                        if (o[0] == cur[cur.Count - 1]) cur.AddRange(o.Skip(1));
                        else if (o[o.Count - 1] == cur[cur.Count - 1]) cur.AddRange(Enumerable.Reverse(o).Skip(1));
                        else if (o[o.Count - 1] == cur[0]) cur.InsertRange(0, o.Take(o.Count - 1));
                        else if (o[0] == cur[0]) cur.InsertRange(0, Enumerable.Reverse(o).Take(o.Count - 1));
                        else continue;
                        parts.RemoveAt(i); grew = true; break;
                    }
                }
                lines.Add(cur);
            }
            List<Vector2> best = new List<Vector2>();
            float bestScore = 0f;
            foreach (var l in lines)
            {
                var pts = new List<Vector2>();
                foreach (var id in l) if (w.Osm.Nodes.TryGetValue(id, out var g)) { var p = w.Local(g); if (w.InBounds(p)) pts.Add(p); }
                if (pts.Count < 2) continue;
                float near = pts.Min(p => p.magnitude);
                float score = Poly.Length(pts) / (1f + near / 500f);
                if (score > bestScore) { bestScore = score; best = pts; }
            }
            return best;
        }

        // ================================================================ edges

        private static void Boundaries(RealMapWorld w, Transform root)
        {
            var b = EditorUtil.Empty("Boundaries", root).transform;
            Vector2 c = (w.Min + w.Max) * 0.5f, s = w.Max - w.Min;
            const float inset = 6f, h = 160f;
            EditorUtil.Invisible("Edge_W", b, new Vector3(w.Min.x + inset, h * 0.5f - 10f, c.y), new Vector3(2f, h, s.y));
            EditorUtil.Invisible("Edge_E", b, new Vector3(w.Max.x - inset, h * 0.5f - 10f, c.y), new Vector3(2f, h, s.y));
            EditorUtil.Invisible("Edge_S", b, new Vector3(c.x, h * 0.5f - 10f, w.Min.y + inset), new Vector3(s.x, h, 2f));
            EditorUtil.Invisible("Edge_N", b, new Vector3(c.x, h * 0.5f - 10f, w.Max.y - inset), new Vector3(s.x, h, 2f));
        }

        /// <summary>Low-detail city outside the map edges where the edge is land (the city goes on beyond).</summary>
        private static void Skyline(BTCAssets a, RealMapWorld w, Transform root, RealMapAssetStore store)
        {
            var meshes = new ChunkedMeshes("Skyline", false, 0, ShadowCastingMode.Off);
            var rng = new System.Random(9);
            Vector2 size = w.Max - w.Min;
            for (int side = 0; side < 4; side++)
            {
                float len = side < 2 ? size.x : size.y;
                for (float t = 0f; t < len; t += 45f)
                {
                    Vector2 edge, outward;
                    switch (side)
                    {
                        case 0: edge = new Vector2(w.Min.x + t, w.Min.y); outward = Vector2.down; break;
                        case 1: edge = new Vector2(w.Min.x + t, w.Max.y); outward = Vector2.up; break;
                        case 2: edge = new Vector2(w.Min.x, w.Min.y + t); outward = Vector2.left; break;
                        default: edge = new Vector2(w.Max.x, w.Min.y + t); outward = Vector2.right; break;
                    }
                    var probe = edge - outward * 20f;
                    if (w.IsWater(probe)) continue;
                    float gh = w.HeightAt(probe);
                    for (int row = 0; row < 4; row++)
                    {
                        Vector2 p = edge + outward * (40f + row * 70f + (float)rng.NextDouble() * 30f) + new Vector2(outward.y, -outward.x) * ((float)rng.NextDouble() * 30f);
                        float hgt = 12f + (float)rng.NextDouble() * (row == 3 ? 60f : 28f);
                        Vector3 c = new Vector3(p.x, gh + hgt * 0.5f - 2f, p.y);
                        string mat = rng.NextDouble() < 0.25 ? "Glass_Tower" : Apartments[rng.Next(Apartments.Length)];
                        meshes.For(mat, c).Box(c, Vector3.right * (8f + (float)rng.NextDouble() * 8f), Vector3.up * (hgt * 0.5f + 2f), Vector3.forward * (8f + (float)rng.NextDouble() * 8f));
                    }
                }
            }
            meshes.Emit(a, EditorUtil.Empty("Skyline_Beyond", root).transform, store, 0f);
        }
    }
}
