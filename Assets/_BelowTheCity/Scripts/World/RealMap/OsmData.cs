using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.IO.Compression;
using System.Xml;

namespace BelowTheCity.World.RealMap
{
    /// <summary>PART 7: a latitude/longitude pair (degrees, WGS84).</summary>
    public readonly struct GeoPoint
    {
        public readonly double Lat, Lon;
        public GeoPoint(double lat, double lon) { Lat = lat; Lon = lon; }
        public override string ToString() => $"({Lat:F6}, {Lon:F6})";
    }

    public sealed class OsmWay
    {
        public long Id;
        public readonly List<long> Nodes = new List<long>();
        public Dictionary<string, string> Tags;   // null when untagged
        public string Tag(string key) => Tags != null && Tags.TryGetValue(key, out var v) ? v : null;
        public bool Has(string key, string value = null) => Tags != null && Tags.TryGetValue(key, out var v) && (value == null || v == value);
        public bool IsClosed => Nodes.Count > 3 && Nodes[0] == Nodes[Nodes.Count - 1];
    }

    public sealed class OsmMember
    {
        public string Type, Role;
        public long Ref;
    }

    public sealed class OsmRelation
    {
        public long Id;
        public readonly List<OsmMember> Members = new List<OsmMember>();
        public Dictionary<string, string> Tags;
        public string Tag(string key) => Tags != null && Tags.TryGetValue(key, out var v) ? v : null;
        public bool Has(string key, string value = null) => Tags != null && Tags.TryGetValue(key, out var v) && (value == null || v == value);
    }

    /// <summary>A tagged node we care about (tree, street lamp, named landmark).</summary>
    public sealed class OsmPoi
    {
        public long Id;
        public GeoPoint Pos;
        public Dictionary<string, string> Tags;
        public string Tag(string key) => Tags != null && Tags.TryGetValue(key, out var v) ? v : null;
    }

    /// <summary>
    /// PART 7: OpenStreetMap data read from an .osm (XML) or .osm.gz file. Streaming reader, so a 200 MB export
    /// from openstreetmap.org / Overpass works. Map data © OpenStreetMap contributors (ODbL).
    /// </summary>
    public sealed class OsmData
    {
        public readonly Dictionary<long, GeoPoint> Nodes = new Dictionary<long, GeoPoint>();
        public readonly Dictionary<long, OsmWay> Ways = new Dictionary<long, OsmWay>();
        public readonly List<OsmRelation> Relations = new List<OsmRelation>();
        public readonly List<OsmPoi> Pois = new List<OsmPoi>();
        public bool HasBounds;
        public double MinLat, MinLon, MaxLat, MaxLon;

        private static readonly HashSet<string> PoiKeys = new HashSet<string> { "natural", "highway", "amenity", "man_made", "tourism", "historic", "name" };

        public static OsmData Load(string path)
        {
            using (var fs = File.OpenRead(path))
            {
                Stream s = fs;
                if (path.EndsWith(".gz", StringComparison.OrdinalIgnoreCase)) s = new GZipStream(fs, CompressionMode.Decompress);
                return Parse(s);
            }
        }

        public static OsmData Parse(Stream stream)
        {
            var data = new OsmData();
            var settings = new XmlReaderSettings { IgnoreComments = true, IgnoreWhitespace = true, DtdProcessing = DtdProcessing.Ignore };
            using (var r = XmlReader.Create(stream, settings))
            {
                OsmWay way = null;
                OsmRelation rel = null;
                OsmPoi poi = null;
                while (r.Read())
                {
                    if (r.NodeType == XmlNodeType.EndElement)
                    {
                        if (r.Name == "way" && way != null) { data.Ways[way.Id] = way; way = null; }
                        else if (r.Name == "relation" && rel != null) { data.Relations.Add(rel); rel = null; }
                        else if (r.Name == "node" && poi != null) { if (IsUsefulPoi(poi)) data.Pois.Add(poi); poi = null; }
                        continue;
                    }
                    if (r.NodeType != XmlNodeType.Element) continue;
                    switch (r.Name)
                    {
                        case "bounds":
                            data.HasBounds = true;
                            data.MinLat = D(r, "minlat"); data.MinLon = D(r, "minlon");
                            data.MaxLat = D(r, "maxlat"); data.MaxLon = D(r, "maxlon");
                            break;
                        case "node":
                        {
                            long id = L(r, "id");
                            var p = new GeoPoint(D(r, "lat"), D(r, "lon"));
                            data.Nodes[id] = p;
                            if (!r.IsEmptyElement) poi = new OsmPoi { Id = id, Pos = p };
                            break;
                        }
                        case "way":
                            way = new OsmWay { Id = L(r, "id") };
                            if (r.IsEmptyElement) { data.Ways[way.Id] = way; way = null; }
                            break;
                        case "nd":
                            way?.Nodes.Add(L(r, "ref"));
                            break;
                        case "relation":
                            rel = new OsmRelation { Id = L(r, "id") };
                            if (r.IsEmptyElement) { data.Relations.Add(rel); rel = null; }
                            break;
                        case "member":
                            rel?.Members.Add(new OsmMember { Type = r.GetAttribute("type"), Ref = L(r, "ref"), Role = r.GetAttribute("role") ?? "" });
                            break;
                        case "tag":
                        {
                            string k = r.GetAttribute("k"), v = r.GetAttribute("v");
                            if (k == null) break;
                            if (way != null) (way.Tags ??= new Dictionary<string, string>())[k] = v;
                            else if (rel != null) (rel.Tags ??= new Dictionary<string, string>())[k] = v;
                            else if (poi != null && (PoiKeys.Contains(k) || k == "religion" || k == "height")) (poi.Tags ??= new Dictionary<string, string>())[k] = v;
                            break;
                        }
                    }
                }
            }
            if (!data.HasBounds) data.ComputeBounds();
            return data;
        }

        private static bool IsUsefulPoi(OsmPoi p)
        {
            if (p.Tags == null) return false;
            string n = p.Tag("natural"), h = p.Tag("highway");
            return n == "tree" || h == "street_lamp" || p.Tag("name") != null;
        }

        public void ComputeBounds()
        {
            MinLat = MinLon = double.MaxValue;
            MaxLat = MaxLon = double.MinValue;
            foreach (var p in Nodes.Values)
            {
                MinLat = Math.Min(MinLat, p.Lat); MaxLat = Math.Max(MaxLat, p.Lat);
                MinLon = Math.Min(MinLon, p.Lon); MaxLon = Math.Max(MaxLon, p.Lon);
            }
            HasBounds = Nodes.Count > 0;
        }

        /// <summary>Node positions of a way (nodes missing from the file are skipped).</summary>
        public List<GeoPoint> Geometry(OsmWay w)
        {
            var list = new List<GeoPoint>(w.Nodes.Count);
            foreach (var id in w.Nodes) if (Nodes.TryGetValue(id, out var p)) list.Add(p);
            return list;
        }

        /// <summary>Outer rings of a multipolygon relation, joined from its member ways.</summary>
        public List<List<long>> OuterRings(OsmRelation rel)
        {
            var parts = new List<List<long>>();
            foreach (var m in rel.Members)
                if (m.Type == "way" && (m.Role == "outer" || m.Role == "") && Ways.TryGetValue(m.Ref, out var w) && w.Nodes.Count > 1)
                    parts.Add(new List<long>(w.Nodes));
            return JoinRings(parts);
        }

        /// <summary>Joins way node lists end to end into closed rings (unclosed leftovers are dropped).</summary>
        public static List<List<long>> JoinRings(List<List<long>> parts)
        {
            var rings = new List<List<long>>();
            var open = new List<List<long>>();
            foreach (var p in parts)
            {
                if (p.Count > 3 && p[0] == p[p.Count - 1]) rings.Add(p);
                else open.Add(p);
            }
            while (open.Count > 0)
            {
                var cur = open[0];
                open.RemoveAt(0);
                bool grew = true;
                while (grew && cur[0] != cur[cur.Count - 1])
                {
                    grew = false;
                    for (int i = 0; i < open.Count; i++)
                    {
                        var o = open[i];
                        long end = cur[cur.Count - 1];
                        if (o[0] == end) { cur.AddRange(o.GetRange(1, o.Count - 1)); }
                        else if (o[o.Count - 1] == end) { var rv = new List<long>(o); rv.Reverse(); cur.AddRange(rv.GetRange(1, rv.Count - 1)); }
                        else continue;
                        open.RemoveAt(i);
                        grew = true;
                        break;
                    }
                }
                if (cur.Count > 3 && cur[0] == cur[cur.Count - 1]) rings.Add(cur);
            }
            return rings;
        }

        private static double D(XmlReader r, string a) => double.Parse(r.GetAttribute(a) ?? "0", CultureInfo.InvariantCulture);
        private static long L(XmlReader r, string a) => long.Parse(r.GetAttribute(a) ?? "0", CultureInfo.InvariantCulture);

        /// <summary>Numeric tag value ("12", "12 m", "12.5") or fallback.</summary>
        public static float ParseMeters(string v, float fallback)
        {
            if (string.IsNullOrEmpty(v)) return fallback;
            int end = 0;
            while (end < v.Length && (char.IsDigit(v[end]) || v[end] == '.' || v[end] == ',')) end++;
            if (end == 0) return fallback;
            return float.TryParse(v.Substring(0, end).Replace(',', '.'), NumberStyles.Float, CultureInfo.InvariantCulture, out var f) ? f : fallback;
        }
    }
}
