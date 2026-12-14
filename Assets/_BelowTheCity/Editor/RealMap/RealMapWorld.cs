using System.Collections.Generic;
using BelowTheCity.World.RealMap;
using UnityEngine;

namespace BelowTheCity.EditorTools.RealMap
{
    /// <summary>
    /// PART 7: the analysed map - projection, land/water mask (from the OSM coastline), hills and flattened
    /// areas for the hand-made set pieces. Pure data; RealMapBuilder turns it into the scene.
    /// </summary>
    internal sealed class RealMapWorld
    {
        public readonly OsmData Osm;
        public readonly RealMapSettings Settings;
        public readonly GeoProjection Proj;
        public readonly MapGrid Grid;
        public readonly bool[] Water;
        public readonly float[] Height;
        public readonly Vector2 Min, Max;
        public readonly List<string> Log = new List<string>();
        public const float SeaLevel = -1f, SeaBed = -7f;

        private readonly List<(Vector2 c, float cos, float sin, Vector2 half)> exclusions = new List<(Vector2, float, float, Vector2)>();

        /// <summary>Known sea points (lat, lon) used to start the water fill: Bosphorus, Golden Horn, Marmara.</summary>
        public static readonly (double lat, double lon)[] DefaultSeaPoints =
        {
            (41.0270, 29.0000), (41.0205, 28.9720), (41.0120, 28.9950), (41.0400, 29.0120), (41.0250, 28.9900),
        };

        public RealMapWorld(OsmData osm, RealMapSettings s)
        {
            Osm = osm;
            Settings = s;
            Proj = new GeoProjection(s.originLat, s.originLon, s.scale);
            Min = Proj.ToLocal(osm.MinLat, osm.MinLon);
            Max = Proj.ToLocal(osm.MaxLat, osm.MaxLon);
            Grid = new MapGrid(Min, Max, s.gridCell * Mathf.Max(0.5f, s.scale));
            Water = new bool[Grid.W * Grid.H];
            Height = new float[Grid.W * Grid.H];
            BuildWater();
            BuildHeights();
        }

        public Vector2 Local(GeoPoint g) => Proj.ToLocal(g);
        public Vector2 Local(double lat, double lon) => Proj.ToLocal(lat, lon);
        public bool IsWater(Vector2 p) => Grid.SampleMask(Water, p);
        public float HeightAt(Vector2 p) => Grid.Sample(Height, p);
        public Vector3 Ground(Vector2 p, float lift = 0f) => new Vector3(p.x, HeightAt(p) + lift, p.y);
        public bool InBounds(Vector2 p, float margin = 0f) =>
            p.x > Min.x + margin && p.x < Max.x - margin && p.y > Min.y + margin && p.y < Max.y - margin;

        public List<Vector2> Line(OsmWay w)
        {
            var g = Osm.Geometry(w);
            var l = new List<Vector2>(g.Count);
            foreach (var p in g) l.Add(Proj.ToLocal(p));
            return l;
        }

        // ---------------------------------------------------------------- water

        private void BuildWater()
        {
            var walls = new bool[Water.Length];
            int coastWays = 0;
            foreach (var w in Osm.Ways.Values)
            {
                if (!w.Has("natural", "coastline")) continue;
                coastWays++;
                var l = Line(w);
                for (int i = 1; i < l.Count; i++) Grid.RasterLine(walls, l[i - 1], l[i]);
            }
            Log.Add($"Kıyı çizgisi: {coastWays} parça");

            // Cells holding a building can never be sea: used to reject a seed that leaked onto land.
            var landProof = new bool[Water.Length];
            foreach (var w in Osm.Ways.Values)
            {
                if (w.Tags == null || !w.Tags.ContainsKey("building") || w.Nodes.Count < 4) continue;
                var c = Poly.Centroid(Line(w));
                Grid.ToCell(c, out int x, out int y);
                if (Grid.Inside(x, y)) landProof[Grid.Index(x, y)] = true;
            }

            var seeds = new List<Vector2>();
            foreach (var w in Osm.Ways.Values)
                if (w.Has("route", "ferry"))
                {
                    var l = Line(w);
                    for (int i = 1; i < l.Count - 1; i++) seeds.Add(l[i]);
                    if (l.Count == 2) seeds.Add((l[0] + l[1]) * 0.5f);
                }
            foreach (var p in DefaultSeaPoints) seeds.Add(Local(p.lat, p.lon));
            foreach (var p in Settings.waterSeedsLatLon) seeds.Add(Local(p.x, p.y));

            int accepted = 0, rejected = 0;
            var tmp = new bool[Water.Length];
            foreach (var s in seeds)
            {
                if (!InBounds(s) || Grid.SampleMask(Water, s) || Grid.SampleMask(walls, s)) continue;
                System.Array.Clear(tmp, 0, tmp.Length);
                int n = Grid.FloodFill(walls, tmp, new[] { s });
                int buildings = 0;
                for (int i = 0; i < tmp.Length && buildings < 4; i++) if (tmp[i] && landProof[i]) buildings++;
                if (buildings >= 4 || n > Water.Length * 0.85f) { rejected++; continue; }   // leaked onto land
                for (int i = 0; i < tmp.Length; i++) if (tmp[i]) Water[i] = true;
                accepted++;
            }

            // Lakes, pools, fountains drawn as water areas.
            foreach (var w in Osm.Ways.Values)
                if (w.IsClosed && (w.Has("natural", "water") || w.Has("waterway", "riverbank"))) FillPolygon(Line(w), Water);

            int count = 0;
            foreach (var b in Water) if (b) count++;
            Log.Add($"Deniz: {100f * count / Water.Length:F0}% ({accepted} başlangıç noktası, {rejected} reddedildi)");
            if (coastWays == 0) Log.Add("UYARI: dosyada kıyı çizgisi (natural=coastline) yok - deniz çizilemedi.");
        }

        public void FillPolygon(List<Vector2> poly, bool[] mask)
        {
            if (poly.Count < 3) return;
            Vector2 mn = poly[0], mx = poly[0];
            foreach (var p in poly) { mn = Vector2.Min(mn, p); mx = Vector2.Max(mx, p); }
            Grid.ToCell(mn, out int x0, out int y0);
            Grid.ToCell(mx, out int x1, out int y1);
            for (int y = Mathf.Max(0, y0); y <= Mathf.Min(Grid.H - 1, y1); y++)
                for (int x = Mathf.Max(0, x0); x <= Mathf.Min(Grid.W - 1, x1); x++)
                    if (Poly.Contains(poly, Grid.CellCenter(x, y))) mask[Grid.Index(x, y)] = true;
        }

        // ---------------------------------------------------------------- hills

        private void BuildHeights()
        {
            var dist = Grid.DistanceTo(Water);
            bool anyWater = false;
            foreach (var b in Water) if (b) { anyWater = true; break; }
            float s = Mathf.Max(0.3f, Settings.scale);
            for (int i = 0; i < Height.Length; i++)
            {
                float d = anyWater ? dist[i] / s : 0f;   // hills keep their real height when distances are scaled
                Height[i] = Settings.hills ? Elevation.FromCoastDistance(d, Settings.maxHillHeight, Settings.hillDistance) : Elevation.ShoreHeight;
            }
            Grid.Blur(Height, Mathf.Max(1, Mathf.RoundToInt(6f / Grid.Cell)));
            ApplySea();
        }

        private void ApplySea()
        {
            for (int i = 0; i < Height.Length; i++)
                if (Water[i]) Height[i] = SeaBed;
                else Height[i] = Mathf.Max(Height[i], Elevation.ShoreHeight);
        }

        // ---------------------------------------------------------------- set pieces

        /// <summary>Levels a rotated rectangle (blended at the border) and keeps OSM buildings out of it.</summary>
        public void Flatten(Vector2 center, float yawDeg, Vector2 halfSize, float height, float blend = 10f)
        {
            float r = yawDeg * Mathf.Deg2Rad, cos = Mathf.Cos(r), sin = Mathf.Sin(r);
            exclusions.Add((center, cos, sin, halfSize + Vector2.one * 2f));
            Vector2 ext = halfSize + Vector2.one * blend;
            float rad = ext.magnitude;
            Grid.ToCell(center - Vector2.one * rad, out int x0, out int y0);
            Grid.ToCell(center + Vector2.one * rad, out int x1, out int y1);
            for (int y = Mathf.Max(0, y0); y <= Mathf.Min(Grid.H - 1, y1); y++)
                for (int x = Mathf.Max(0, x0); x <= Mathf.Min(Grid.W - 1, x1); x++)
                {
                    int i = Grid.Index(x, y);
                    if (Water[i]) continue;
                    Vector2 d = Grid.CellCenter(x, y) - center;
                    // into the rectangle's frame (yaw is clockwise from +z like Unity)
                    float lx = d.x * cos - d.y * sin, lz = d.x * sin + d.y * cos;
                    float ox = Mathf.Max(0f, Mathf.Abs(lx) - halfSize.x), oz = Mathf.Max(0f, Mathf.Abs(lz) - halfSize.y);
                    float outside = Mathf.Sqrt(ox * ox + oz * oz);
                    if (outside >= blend) continue;
                    float t = outside / blend;
                    t = t * t * (3f - 2f * t);
                    Height[i] = Mathf.Lerp(height, Height[i], t);
                }
        }

        public bool Excluded(Vector2 p)
        {
            foreach (var (c, cos, sin, half) in exclusions)
            {
                Vector2 d = p - c;
                float lx = d.x * cos - d.y * sin, lz = d.x * sin + d.y * cos;
                if (Mathf.Abs(lx) <= half.x && Mathf.Abs(lz) <= half.y) return true;
            }
            return false;
        }

        /// <summary>Nearest shore point (land side) to p, and the direction from it to the sea.</summary>
        public bool NearestShore(Vector2 p, float searchRadius, out Vector2 shore, out Vector2 toSea)
        {
            shore = p; toSea = Vector2.up;
            Grid.ToCell(p, out int cx, out int cy);
            int r = Mathf.CeilToInt(searchRadius / Grid.Cell);
            float best = float.MaxValue;
            bool found = false;
            for (int y = cy - r; y <= cy + r; y++)
                for (int x = cx - r; x <= cx + r; x++)
                {
                    if (!Grid.Inside(x, y) || Water[Grid.Index(x, y)]) continue;
                    bool coast = false;
                    for (int k = 0; k < 4 && !coast; k++)
                    {
                        int nx = x + (k == 0 ? 1 : k == 1 ? -1 : 0), ny = y + (k == 2 ? 1 : k == 3 ? -1 : 0);
                        if (Grid.Inside(nx, ny) && Water[Grid.Index(nx, ny)]) coast = true;
                    }
                    if (!coast) continue;
                    var c = Grid.CellCenter(x, y);
                    float d = (c - p).sqrMagnitude;
                    if (d < best) { best = d; shore = c; found = true; }
                }
            if (!found) return false;
            // sea direction: average of water cells around the shore point
            Vector2 acc = Vector2.zero;
            Grid.ToCell(shore, out int sx, out int sy);
            int rr = Mathf.CeilToInt(25f / Grid.Cell);
            for (int y = sy - rr; y <= sy + rr; y++)
                for (int x = sx - rr; x <= sx + rr; x++)
                    if (Grid.Inside(x, y) && Water[Grid.Index(x, y)]) acc += (Grid.CellCenter(x, y) - shore).normalized;
            if (acc.sqrMagnitude > 1e-4f) toSea = acc.normalized;
            return true;
        }

        public float WaterFraction
        {
            get { int n = 0; foreach (var b in Water) if (b) n++; return n / (float)Water.Length; }
        }
    }
}
