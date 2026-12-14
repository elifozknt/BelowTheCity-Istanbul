using System.Collections.Generic;
using System.IO;
using System.Text;
using BelowTheCity.World.RealMap;
using NUnit.Framework;
using UnityEngine;

namespace BelowTheCity.Tests
{
    /// <summary>PART 7: OpenStreetMap reading, projection, coast/sea raster, hills, polygons, roads, bridges.</summary>
    public class Part7MapTests
    {
        private const string SampleOsm = @"<?xml version='1.0' encoding='UTF-8'?>
<osm version='0.6'>
 <bounds minlat='41.0200' minlon='28.9700' maxlat='41.0300' maxlon='28.9850'/>
 <node id='1' lat='41.0210' lon='28.9710'/>
 <node id='2' lat='41.0210' lon='28.9840'/>
 <node id='3' lat='41.0250' lon='28.9760'/>
 <node id='4' lat='41.0251' lon='28.9760'/>
 <node id='5' lat='41.0251' lon='28.9762'/>
 <node id='6' lat='41.0250' lon='28.9762'/>
 <node id='7' lat='41.0260' lon='28.9710'><tag k='natural' v='tree'/></node>
 <node id='8' lat='41.0270' lon='28.9720'><tag k='amenity' v='bench'/></node>
 <way id='10'><nd ref='1'/><nd ref='2'/><tag k='natural' v='coastline'/></way>
 <way id='11'><nd ref='3'/><nd ref='4'/><nd ref='5'/><nd ref='6'/><nd ref='3'/><tag k='building' v='apartments'/><tag k='building:levels' v='6'/></way>
 <way id='12'><nd ref='4'/><nd ref='5'/></way>
 <way id='13'><nd ref='5'/><nd ref='6'/><nd ref='3'/><nd ref='4'/></way>
 <relation id='20'><member type='way' ref='12' role='outer'/><member type='way' ref='13' role='outer'/><tag k='type' v='multipolygon'/><tag k='building' v='yes'/></relation>
</osm>";

        private static OsmData Sample() => OsmData.Parse(new MemoryStream(Encoding.UTF8.GetBytes(SampleOsm)));

        [Test]
        public void Parser_ReadsBoundsNodesWaysRelationsAndUsefulPois()
        {
            var d = Sample();
            Assert.IsTrue(d.HasBounds);
            Assert.AreEqual(41.03, d.MaxLat, 1e-9);
            Assert.AreEqual(8, d.Nodes.Count);
            Assert.AreEqual(4, d.Ways.Count);
            Assert.IsTrue(d.Ways[10].Has("natural", "coastline"));
            Assert.IsTrue(d.Ways[11].IsClosed);
            Assert.AreEqual("6", d.Ways[11].Tag("building:levels"));
            Assert.AreEqual(1, d.Relations.Count);
            Assert.AreEqual(1, d.Pois.Count, "tree kept, bench dropped");
            Assert.AreEqual("tree", d.Pois[0].Tag("natural"));
        }

        [Test]
        public void Multipolygon_OuterWaysAreJoinedIntoARing()
        {
            var d = Sample();
            var rings = d.OuterRings(d.Relations[0]);
            Assert.AreEqual(1, rings.Count);
            Assert.AreEqual(rings[0][0], rings[0][rings[0].Count - 1]);
            Assert.AreEqual(5, rings[0].Count);
        }

        [Test]
        public void ParseMeters_HandlesUnitsAndCommas()
        {
            Assert.AreEqual(12f, OsmData.ParseMeters("12", 0f));
            Assert.AreEqual(12.5f, OsmData.ParseMeters("12.5 m", 0f));
            Assert.AreEqual(7.25f, OsmData.ParseMeters("7,25", 0f));
            Assert.AreEqual(3f, OsmData.ParseMeters("yes", 3f));
            Assert.AreEqual(3f, OsmData.ParseMeters(null, 3f));
        }

        [Test]
        public void Projection_MatchesRealDistances_KarakoyToGalataAndTaksim()
        {
            var proj = new GeoProjection(41.0218, 28.9763);
            Vector2 galata = proj.ToLocal(41.02562, 28.97418), taksim = proj.ToLocal(41.0369, 28.9851);
            Assert.AreEqual(460.5f, galata.magnitude, 2f);      // haversine distance
            Assert.AreEqual(1834.1f, taksim.magnitude, 6f);
            Assert.Less(galata.x, 0f, "Galata is west of the pier");
            Assert.Greater(galata.y, 0f, "and north (uphill)");
            var back = proj.ToGeo(taksim);
            Assert.AreEqual(41.0369, back.Lat, 1e-6);
            Assert.AreEqual(28.9851, back.Lon, 1e-6);
            var half = new GeoProjection(41.0218, 28.9763, 0.5f);
            Assert.AreEqual(galata.magnitude * 0.5f, half.ToLocal(41.02562, 28.97418).magnitude, 0.5f);
        }

        [Test]
        public void Raster_ClosedWallStopsTheFloodFill_EvenOnDiagonals()
        {
            var g = new MapGrid(Vector2.zero, new Vector2(100f, 100f), 1f);
            var walls = new bool[g.W * g.H];
            // diamond-shaped closed wall: only diagonal segments (the classic 8-connected leak)
            var pts = new[] { new Vector2(50, 20), new Vector2(80, 50), new Vector2(50, 80), new Vector2(20, 50), new Vector2(50, 20) };
            for (int i = 1; i < pts.Length; i++) g.RasterLine(walls, pts[i - 1], pts[i]);
            var filled = new bool[walls.Length];
            int n = g.FloodFill(walls, filled, new[] { new Vector2(50, 50) });
            Assert.Greater(n, 1000);
            Assert.Less(n, 2000, "inside the diamond only (~1800 cells)");
            Assert.IsFalse(g.SampleMask(filled, new Vector2(5, 5)));
        }

        [Test]
        public void DistanceField_IsCloseToEuclidean()
        {
            var g = new MapGrid(Vector2.zero, new Vector2(200f, 200f), 2f);
            var src = new bool[g.W * g.H];
            src[g.Index(0, 0)] = true;
            var d = g.DistanceTo(src);
            float measured = d[g.Index(60, 80)];
            float truth = Mathf.Sqrt(60 * 60 + 80 * 80) * 2f;
            Assert.AreEqual(truth, measured, truth * 0.09f);
        }

        [Test]
        public void Hills_FlatAtTheShore_RiseInland_LikeKarakoyGalataTaksim()
        {
            Assert.AreEqual(Elevation.ShoreHeight, Elevation.FromCoastDistance(10f, 70f, 450f), 1e-4f);
            float galata = Elevation.FromCoastDistance(380f, 70f, 450f), taksim = Elevation.FromCoastDistance(1500f, 70f, 450f);
            Assert.That(galata, Is.InRange(28f, 42f));
            Assert.That(taksim, Is.InRange(60f, 75f));
            for (float d = 30f; d < 2000f; d += 10f)
            {
                float slope = (Elevation.FromCoastDistance(d + 10f, 70f, 450f) - Elevation.FromCoastDistance(d, 70f, 450f)) / 10f;
                Assert.LessOrEqual(slope, 0.17f, "steep like Yüksek Kaldırım, but drivable");
            }
        }

        [Test]
        public void Polygon_CleanMakesCounterClockwise_AndTriangulationCoversAConcaveShape()
        {
            // L-shaped footprint given clockwise with a duplicate closing point
            var l = new List<Vector2> { new Vector2(0, 0), new Vector2(0, 20), new Vector2(10, 20), new Vector2(10, 10), new Vector2(20, 10), new Vector2(20, 0), new Vector2(0, 0) };
            var p = Poly.Clean(l);
            Assert.AreEqual(6, p.Count);
            Assert.Greater(Poly.SignedArea(p), 0f);
            Assert.AreEqual(300f, Poly.SignedArea(p), 1e-3f);
            var tris = Poly.Triangulate(p);
            Assert.AreEqual(12, tris.Count);
            float sum = 0f;
            for (int i = 0; i < tris.Count; i += 3) sum += Poly.SignedArea(new[] { p[tris[i]], p[tris[i + 1]], p[tris[i + 2]] });
            Assert.AreEqual(300f, sum, 1e-2f, "no overlap, no hole");
            Assert.IsTrue(Poly.Contains(p, new Vector2(5, 15)));
            Assert.IsFalse(Poly.Contains(p, new Vector2(15, 15)));
        }

        [Test]
        public void RoadOffsets_KeepTheWidth_AndDensifyLimitsSegments()
        {
            var line = new List<Vector2> { new Vector2(0, 0), new Vector2(10, 0), new Vector2(10, 10) };
            var l = new List<Vector2>(); var r = new List<Vector2>();
            Poly.Offsets(line, 3f, l, r);
            Assert.AreEqual(6f, Vector2.Distance(l[0], r[0]), 1e-4f);
            Assert.AreEqual(new Vector2(0, 3), l[0]);
            Assert.Greater(Vector2.Distance(l[1], r[1]), 6f, "mitred corner");
            var dense = Poly.Densify(line, 2f);
            for (int i = 1; i < dense.Count; i++) Assert.LessOrEqual(Vector2.Distance(dense[i - 1], dense[i]), 2.0001f);
            Assert.AreEqual(20f, Poly.Length(dense), 1e-3f);
        }

        [Test]
        public void RoadStyles_RealisticWidths_AndCobbleForIstiklal()
        {
            Assert.AreEqual(11f, RoadStyle.For("primary").Value.Width);
            Assert.IsNull(RoadStyle.For("steps"));
            Assert.IsNull(RoadStyle.For("proposed"));
            Assert.AreEqual(RoadSurface.Cobble, RoadStyle.For("pedestrian").Value.Surface);
            Assert.AreEqual(RoadSurface.Cobble, RoadStyle.For("residential", "sett").Value.Surface);
            Assert.AreEqual(13.2f, RoadStyle.For("secondary", null, "4").Value.Width, 1e-3f);
            Assert.Greater(RoadStyle.For("motorway").Value.Priority, RoadStyle.For("service").Value.Priority);
        }

        [Test]
        public void Bridges_ClearanceByCrossing_AndDrivableRamps()
        {
            Assert.AreEqual(64f, BridgeProfile.ClearanceFor(1100f));      // 15 Temmuz Şehitler Köprüsü
            Assert.AreEqual(6f, BridgeProfile.ClearanceFor(450f));        // Galata Köprüsü
            Assert.AreEqual(0.5f, BridgeProfile.Height(64f, new[] { 0.5f, 20f }, new[] { 0f, 1000f }), 1e-4f);
            Assert.AreEqual(64f, BridgeProfile.Height(64f, new[] { 0.5f, 20f }, new[] { 1000f, 1000f }), 1e-4f);
            float mid = BridgeProfile.Height(64f, new[] { 0.5f }, new[] { 200f });
            Assert.AreEqual(0.5f + 200f * BridgeProfile.Grade, mid, 1e-3f);
            Assert.AreEqual(64f, BridgeProfile.Height(64f, new float[0], new float[0]), 1e-4f, "all over water: clearance");
        }
    }
}
