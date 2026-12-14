using System;
using System.Collections.Generic;
using UnityEngine;

namespace BelowTheCity.World.RealMap
{
    /// <summary>Local tangent-plane projection: metres east (x) and north (z) of an origin, optionally scaled.</summary>
    public readonly struct GeoProjection
    {
        public readonly double Lat0, Lon0;
        public readonly float Scale;
        private readonly double mPerDegLat, mPerDegLon;

        public GeoProjection(double lat0, double lon0, float scale = 1f)
        {
            Lat0 = lat0; Lon0 = lon0; Scale = scale <= 0f ? 1f : scale;
            double phi = lat0 * Math.PI / 180.0;
            // WGS84 metres per degree at the origin latitude
            mPerDegLat = 111132.92 - 559.82 * Math.Cos(2 * phi) + 1.175 * Math.Cos(4 * phi);
            mPerDegLon = 111412.84 * Math.Cos(phi) - 93.5 * Math.Cos(3 * phi);
        }

        public Vector2 ToLocal(GeoPoint p) => ToLocal(p.Lat, p.Lon);
        public Vector2 ToLocal(double lat, double lon) =>
            new Vector2((float)((lon - Lon0) * mPerDegLon * Scale), (float)((lat - Lat0) * mPerDegLat * Scale));
        public GeoPoint ToGeo(Vector2 v) => new GeoPoint(Lat0 + v.y / Scale / mPerDegLat, Lon0 + v.x / Scale / mPerDegLon);
    }

    /// <summary>Regular grid over the map (row-major, x = east, y = north).</summary>
    public sealed class MapGrid
    {
        public readonly int W, H;
        public readonly float Cell;
        public readonly Vector2 Origin;   // world xz of cell (0,0) corner

        public MapGrid(Vector2 min, Vector2 max, float cell)
        {
            Cell = cell;
            Origin = min;
            W = Math.Max(2, (int)Math.Ceiling((max.x - min.x) / cell));
            H = Math.Max(2, (int)Math.Ceiling((max.y - min.y) / cell));
        }

        public int Index(int x, int y) => y * W + x;
        public bool Inside(int x, int y) => x >= 0 && y >= 0 && x < W && y < H;
        public Vector2 CellCenter(int x, int y) => Origin + new Vector2((x + 0.5f) * Cell, (y + 0.5f) * Cell);
        public void ToCell(Vector2 p, out int x, out int y) { x = (int)Math.Floor((p.x - Origin.x) / Cell); y = (int)Math.Floor((p.y - Origin.y) / Cell); }

        /// <summary>Marks every cell a segment passes through (4-connected supercover: no diagonal leaks).</summary>
        public void RasterLine(bool[] mask, Vector2 a, Vector2 b)
        {
            float fx0 = (a.x - Origin.x) / Cell, fy0 = (a.y - Origin.y) / Cell, fx1 = (b.x - Origin.x) / Cell, fy1 = (b.y - Origin.y) / Cell;
            float len = Math.Max(Math.Abs(fx1 - fx0), Math.Abs(fy1 - fy0));
            int steps = Math.Max(1, (int)Math.Ceiling(len * 2f));
            int px = int.MinValue, py = int.MinValue;
            for (int i = 0; i <= steps; i++)
            {
                float t = i / (float)steps;
                int x = (int)Math.Floor(fx0 + (fx1 - fx0) * t), y = (int)Math.Floor(fy0 + (fy1 - fy0) * t);
                if (px != int.MinValue && x != px && y != py && Inside(px, y)) mask[Index(px, y)] = true;   // close the diagonal step
                if (Inside(x, y)) mask[Index(x, y)] = true;
                px = x; py = y;
            }
        }

        /// <summary>4-connected flood fill from the seeds over cells that are not walls. Returns the number filled.</summary>
        public int FloodFill(bool[] walls, bool[] filled, IEnumerable<Vector2> seeds)
        {
            var q = new Queue<int>();
            foreach (var s in seeds)
            {
                ToCell(s, out int x, out int y);
                if (!Inside(x, y)) continue;
                int i = Index(x, y);
                if (walls[i] || filled[i]) continue;
                filled[i] = true;
                q.Enqueue(i);
            }
            int count = q.Count;
            while (q.Count > 0)
            {
                int i = q.Dequeue();
                int x = i % W, y = i / W;
                for (int k = 0; k < 4; k++)
                {
                    int nx = x + (k == 0 ? 1 : k == 1 ? -1 : 0), ny = y + (k == 2 ? 1 : k == 3 ? -1 : 0);
                    if (!Inside(nx, ny)) continue;
                    int j = Index(nx, ny);
                    if (walls[j] || filled[j]) continue;
                    filled[j] = true;
                    q.Enqueue(j);
                    count++;
                }
            }
            return count;
        }

        /// <summary>Approximate Euclidean distance (metres) from every cell to the nearest source cell (chamfer 3-4).</summary>
        public float[] DistanceTo(bool[] source)
        {
            var d = new float[W * H];
            const float big = 1e9f;
            for (int i = 0; i < d.Length; i++) d[i] = source[i] ? 0f : big;
            float a = Cell, b = Cell * 1.41421356f;
            for (int y = 0; y < H; y++)
                for (int x = 0; x < W; x++)
                {
                    int i = Index(x, y);
                    float v = d[i];
                    if (x > 0) v = Math.Min(v, d[i - 1] + a);
                    if (y > 0)
                    {
                        v = Math.Min(v, d[i - W] + a);
                        if (x > 0) v = Math.Min(v, d[i - W - 1] + b);
                        if (x < W - 1) v = Math.Min(v, d[i - W + 1] + b);
                    }
                    d[i] = v;
                }
            for (int y = H - 1; y >= 0; y--)
                for (int x = W - 1; x >= 0; x--)
                {
                    int i = Index(x, y);
                    float v = d[i];
                    if (x < W - 1) v = Math.Min(v, d[i + 1] + a);
                    if (y < H - 1)
                    {
                        v = Math.Min(v, d[i + W] + a);
                        if (x < W - 1) v = Math.Min(v, d[i + W + 1] + b);
                        if (x > 0) v = Math.Min(v, d[i + W - 1] + b);
                    }
                    d[i] = v;
                }
            return d;
        }

        /// <summary>Bilinear sample of a per-cell field at a world xz position (cell centres hold the values).</summary>
        public float Sample(float[] field, Vector2 p)
        {
            float fx = (p.x - Origin.x) / Cell - 0.5f, fy = (p.y - Origin.y) / Cell - 0.5f;
            int x0 = Mathf.Clamp((int)Math.Floor(fx), 0, W - 1), y0 = Mathf.Clamp((int)Math.Floor(fy), 0, H - 1);
            int x1 = Math.Min(x0 + 1, W - 1), y1 = Math.Min(y0 + 1, H - 1);
            float tx = Mathf.Clamp01(fx - x0), ty = Mathf.Clamp01(fy - y0);
            float a = Mathf.Lerp(field[Index(x0, y0)], field[Index(x1, y0)], tx);
            float b = Mathf.Lerp(field[Index(x0, y1)], field[Index(x1, y1)], tx);
            return Mathf.Lerp(a, b, ty);
        }

        public bool SampleMask(bool[] mask, Vector2 p)
        {
            ToCell(p, out int x, out int y);
            return Inside(x, y) && mask[Index(x, y)];
        }

        /// <summary>Box blur (separable, radius in cells), in place. Used to soften the hills.</summary>
        public void Blur(float[] f, int radius)
        {
            if (radius <= 0) return;
            var tmp = new float[f.Length];
            for (int y = 0; y < H; y++)
            {
                float acc = 0f; int n = 0;
                for (int x = -radius; x < W + radius; x++)
                {
                    int add = x + radius, rem = x - radius - 1;
                    if (add >= 0 && add < W) { acc += f[Index(add, y)]; n++; }
                    if (rem >= 0 && rem < W) { acc -= f[Index(rem, y)]; n--; }
                    if (x >= 0 && x < W) tmp[Index(x, y)] = acc / Math.Max(1, n);
                }
            }
            for (int x = 0; x < W; x++)
            {
                float acc = 0f; int n = 0;
                for (int y = -radius; y < H + radius; y++)
                {
                    int add = y + radius, rem = y - radius - 1;
                    if (add >= 0 && add < H) { acc += tmp[Index(x, add)]; n++; }
                    if (rem >= 0 && rem < H) { acc -= tmp[Index(x, rem)]; n--; }
                    if (y >= 0 && y < H) f[Index(x, y)] = acc / Math.Max(1, n);
                }
            }
        }
    }

    /// <summary>Polygon helpers for building footprints and parks (xz plane).</summary>
    public static class Poly
    {
        public static float SignedArea(IList<Vector2> p)
        {
            float a = 0f;
            for (int i = 0, j = p.Count - 1; i < p.Count; j = i++) a += (p[j].x * p[i].y) - (p[i].x * p[j].y);
            return a * 0.5f;
        }

        public static Vector2 Centroid(IList<Vector2> p)
        {
            Vector2 s = Vector2.zero;
            foreach (var v in p) s += v;
            return p.Count > 0 ? s / p.Count : s;
        }

        public static bool Contains(IList<Vector2> poly, Vector2 pt)
        {
            bool inside = false;
            for (int i = 0, j = poly.Count - 1; i < poly.Count; j = i++)
            {
                if ((poly[i].y > pt.y) != (poly[j].y > pt.y) &&
                    pt.x < (poly[j].x - poly[i].x) * (pt.y - poly[i].y) / (poly[j].y - poly[i].y) + poly[i].x)
                    inside = !inside;
            }
            return inside;
        }

        /// <summary>Removes the closing duplicate, repeated points and (nearly) collinear points; makes it counter-clockwise.</summary>
        public static List<Vector2> Clean(IList<Vector2> input, float minEdge = 0.15f)
        {
            var p = new List<Vector2>();
            foreach (var v in input)
                if (p.Count == 0 || (v - p[p.Count - 1]).sqrMagnitude > minEdge * minEdge) p.Add(v);
            if (p.Count > 1 && (p[0] - p[p.Count - 1]).sqrMagnitude <= minEdge * minEdge) p.RemoveAt(p.Count - 1);
            for (int i = 0; i < p.Count && p.Count > 3;)
            {
                Vector2 a = p[(i - 1 + p.Count) % p.Count], b = p[i], c = p[(i + 1) % p.Count];
                float cross = (b.x - a.x) * (c.y - b.y) - (b.y - a.y) * (c.x - b.x);
                if (Mathf.Abs(cross) < 1e-3f * (b - a).magnitude * (c - b).magnitude + 1e-6f) p.RemoveAt(i);
                else i++;
            }
            if (p.Count >= 3 && SignedArea(p) < 0f) p.Reverse();
            return p;
        }

        /// <summary>Ear clipping for a simple counter-clockwise polygon. Returns triangle indices (CCW); falls back to a fan.</summary>
        public static List<int> Triangulate(IList<Vector2> p)
        {
            var tris = new List<int>();
            int n = p.Count;
            if (n < 3) return tris;
            var idx = new List<int>(n);
            for (int i = 0; i < n; i++) idx.Add(i);
            int guard = n * n + 10;
            while (idx.Count > 3 && guard-- > 0)
            {
                bool clipped = false;
                for (int k = 0; k < idx.Count; k++)
                {
                    int i0 = idx[(k - 1 + idx.Count) % idx.Count], i1 = idx[k], i2 = idx[(k + 1) % idx.Count];
                    Vector2 a = p[i0], b = p[i1], c = p[i2];
                    if ((b.x - a.x) * (c.y - a.y) - (b.y - a.y) * (c.x - a.x) <= 1e-7f) continue;   // reflex
                    bool any = false;
                    foreach (int j in idx)
                    {
                        if (j == i0 || j == i1 || j == i2) continue;
                        if (InTriangle(p[j], a, b, c)) { any = true; break; }
                    }
                    if (any) continue;
                    tris.Add(i0); tris.Add(i1); tris.Add(i2);
                    idx.RemoveAt(k);
                    clipped = true;
                    break;
                }
                if (!clipped) break;
            }
            if (idx.Count == 3) { tris.Add(idx[0]); tris.Add(idx[1]); tris.Add(idx[2]); }
            else if (idx.Count > 3)
                for (int k = 1; k < idx.Count - 1; k++) { tris.Add(idx[0]); tris.Add(idx[k]); tris.Add(idx[k + 1]); }
            return tris;
        }

        private static bool InTriangle(Vector2 p, Vector2 a, Vector2 b, Vector2 c)
        {
            float d1 = (p.x - b.x) * (a.y - b.y) - (a.x - b.x) * (p.y - b.y);
            float d2 = (p.x - c.x) * (b.y - c.y) - (b.x - c.x) * (p.y - c.y);
            float d3 = (p.x - a.x) * (c.y - a.y) - (c.x - a.x) * (p.y - a.y);
            bool neg = d1 < 0 || d2 < 0 || d3 < 0, pos = d1 > 0 || d2 > 0 || d3 > 0;
            return !(neg && pos);
        }

        /// <summary>Left/right offset points of a polyline (miter joins, limited) for road ribbons.</summary>
        public static void Offsets(IList<Vector2> line, float halfWidth, List<Vector2> left, List<Vector2> right)
        {
            left.Clear(); right.Clear();
            int n = line.Count;
            for (int i = 0; i < n; i++)
            {
                Vector2 dPrev = i > 0 ? (line[i] - line[i - 1]).normalized : Vector2.zero;
                Vector2 dNext = i < n - 1 ? (line[i + 1] - line[i]).normalized : Vector2.zero;
                Vector2 dir = (dPrev + dNext);
                if (dir.sqrMagnitude < 1e-6f) dir = dNext.sqrMagnitude > 0 ? dNext : dPrev;
                dir.Normalize();
                Vector2 normal = new Vector2(-dir.y, dir.x);
                float miter = 1f;
                if (i > 0 && i < n - 1)
                {
                    Vector2 nPrev = new Vector2(-dPrev.y, dPrev.x);
                    float cos = Vector2.Dot(normal, nPrev);
                    miter = Mathf.Clamp(1f / Mathf.Max(0.25f, cos), 1f, 2.5f);
                }
                left.Add(line[i] + normal * (halfWidth * miter));
                right.Add(line[i] - normal * (halfWidth * miter));
            }
        }

        /// <summary>Inserts points so no segment is longer than maxStep (lets ribbons follow the terrain).</summary>
        public static List<Vector2> Densify(IList<Vector2> line, float maxStep)
        {
            var o = new List<Vector2>();
            for (int i = 0; i < line.Count; i++)
            {
                if (i > 0)
                {
                    float d = Vector2.Distance(line[i - 1], line[i]);
                    int n = (int)(d / maxStep);
                    for (int k = 1; k <= n; k++) o.Add(Vector2.Lerp(line[i - 1], line[i], k / (float)(n + 1)));
                }
                o.Add(line[i]);
            }
            return o;
        }

        public static float Length(IList<Vector2> line)
        {
            float l = 0f;
            for (int i = 1; i < line.Count; i++) l += Vector2.Distance(line[i - 1], line[i]);
            return l;
        }
    }

    public enum RoadSurface { Asphalt, Cobble, Paving }

    /// <summary>How each OSM highway type looks in the game.</summary>
    public readonly struct RoadStyle
    {
        public readonly float Width;
        public readonly RoadSurface Surface;
        public readonly int Priority;     // drawn higher on overlaps (avoids z-fighting at junctions)
        public readonly bool Markings;
        public RoadStyle(float w, RoadSurface s, int p, bool m) { Width = w; Surface = s; Priority = p; Markings = m; }

        /// <summary>Null for ways that are not drawn (steps, tracks under construction, proposals...).</summary>
        public static RoadStyle? For(string highway, string surface = null, string lanes = null)
        {
            RoadStyle? s = highway switch
            {
                "motorway" => new RoadStyle(14f, RoadSurface.Asphalt, 6, true),
                "trunk" => new RoadStyle(13f, RoadSurface.Asphalt, 6, true),
                "primary" => new RoadStyle(11f, RoadSurface.Asphalt, 5, true),
                "secondary" => new RoadStyle(9.5f, RoadSurface.Asphalt, 4, true),
                "tertiary" => new RoadStyle(8f, RoadSurface.Asphalt, 3, true),
                "motorway_link" or "trunk_link" or "primary_link" or "secondary_link" or "tertiary_link" => new RoadStyle(6.5f, RoadSurface.Asphalt, 3, false),
                "residential" or "unclassified" => new RoadStyle(6.5f, RoadSurface.Asphalt, 2, false),
                "living_street" => new RoadStyle(5f, RoadSurface.Cobble, 2, false),
                "service" => new RoadStyle(4.5f, RoadSurface.Asphalt, 1, false),
                "pedestrian" => new RoadStyle(7f, RoadSurface.Cobble, 1, false),
                "footway" or "path" or "cycleway" => new RoadStyle(2.4f, RoadSurface.Paving, 0, false),
                _ => (RoadStyle?)null
            };
            if (s == null) return null;
            var v = s.Value;
            float w = v.Width;
            if (!string.IsNullOrEmpty(lanes) && int.TryParse(lanes, out int n) && n > 0 && v.Priority >= 2) w = Mathf.Clamp(n * 3.3f, v.Width * 0.7f, 18f);
            var surf = v.Surface;
            if (surface == "sett" || surface == "cobblestone" || surface == "unhewn_cobblestone") surf = RoadSurface.Cobble;
            else if (surface == "paving_stones") surf = surf == RoadSurface.Asphalt ? RoadSurface.Cobble : RoadSurface.Paving;
            return new RoadStyle(w, surf, v.Priority, v.Markings);
        }
    }

    /// <summary>Hills: Istanbul rises steeply from the shore (Karaköy 0 m, Galata ~35 m, Taksim ~75 m).</summary>
    public static class Elevation
    {
        public const float ShoreHeight = 0.45f;     // quay level above the water (water plane at -1 m)
        public const float ShoreFlat = 30f;         // flat coastal strip (promenade, coastal road)

        public static float FromCoastDistance(float d, float maxHeight, float scale)
        {
            if (d <= ShoreFlat) return ShoreHeight;
            float x = d - ShoreFlat;
            return ShoreHeight + maxHeight * (1f - Mathf.Exp(-x / Mathf.Max(1f, scale)));
        }
    }

    /// <summary>
    /// Deck height of a bridge network: climbs from each land end at a drivable grade and levels off at the clearance.
    /// height(node) = min(clearance, min over land ends e of (h_e + grade * pathDistance(e, node))).
    /// </summary>
    public static class BridgeProfile
    {
        public const float Grade = 0.065f;   // 6.5 %: drivable, like a real motorway approach

        /// <summary>Clearance above the water for a crossing of this length (strait bridge vs. city bridge).</summary>
        public static float ClearanceFor(float waterSpan) => waterSpan > 700f ? 64f : waterSpan > 120f ? 6f : 4.5f;

        public static float Height(float clearance, IList<float> landEndHeights, IList<float> distancesFromEnds, float grade = Grade)
        {
            float h = clearance;
            for (int i = 0; i < landEndHeights.Count; i++) h = Mathf.Min(h, landEndHeights[i] + grade * distancesFromEnds[i]);
            return h;
        }
    }
}
