using UnityEditor;
using UnityEngine;

namespace BelowTheCity.EditorTools
{
    /// <summary>
    /// PART 6: realistic facades (tools/gen_facades.py: windows with frames, shutters, cornices, balconies,
    /// curtain walls, and lit windows in the emission map) and the bridge materials.
    /// One texture tile = 8 bays x 4 floors = 25.6 m x 12.8 m on the world-UV box meshes.
    /// </summary>
    internal static partial class BTCAssetFactory
    {
        public const float FacadeTileU = 25.6f, FacadeTileV = 12.8f, FloorHeight = 3.2f;
        internal static bool HasFacades { get; private set; }

        private static void CreateCityPart6(BTCAssets a)
        {
            // New apartment materials for the "Mixed" districts.
            a.Mat["Apt_Cream"] = Lit("Apt_Cream", new Color(0.82f, 0.76f, 0.66f), 0.2f, 0f, null);
            a.Mat["Apt_Gray"] = Lit("Apt_Gray", new Color(0.64f, 0.65f, 0.66f), 0.2f, 0f, null);
            a.Mat["Apt_Sand"] = Lit("Apt_Sand", new Color(0.78f, 0.64f, 0.5f), 0.2f, 0f, null);
            a.Mat["Apt_Mint"] = Lit("Apt_Mint", new Color(0.58f, 0.7f, 0.64f), 0.2f, 0f, null);

            int applied = 0;
            void Facade(string mat, string tex, Color tint, float emission, float smooth = 0.2f, float metal = 0f)
            {
                var m = a.M(mat);
                if (m == null) return;
                var albedo = LoadTexture($"T_{tex}_A", false);
                var normal = LoadTexture($"T_{tex}_N", true);
                var emit = LoadTexture($"T_{tex}_E", false);
                if (albedo == null) return;
                m.SetTexture("_BaseMap", albedo);
                m.SetColor("_BaseColor", tint);
                m.SetFloat("_Smoothness", smooth);
                m.SetFloat("_Metallic", metal);
                m.SetTextureScale("_BaseMap", new Vector2(1f / FacadeTileU, 1f / FacadeTileV));
                m.SetTextureOffset("_BaseMap", Vector2.zero);
                if (normal != null)
                {
                    m.SetTexture("_BumpMap", normal);
                    m.SetFloat("_BumpScale", 1f);
                    m.EnableKeyword("_NORMALMAP");
                }
                if (emit != null)
                {
                    m.SetTexture("_EmissionMap", emit);
                    m.SetColor("_EmissionColor", Color.white * emission);
                    m.EnableKeyword("_EMISSION");
                    m.globalIlluminationFlags = MaterialGlobalIlluminationFlags.BakedEmissive;
                }
                EditorUtility.SetDirty(m);
                applied++;
            }

            Facade("Facade_Stone", "FacadeHistoric", new Color(0.86f, 0.76f, 0.62f), 2.2f);
            Facade("Facade_Pink", "FacadeHistoric", new Color(0.9f, 0.66f, 0.66f), 2.2f);
            Facade("Facade_Cream", "FacadeHistoric", new Color(0.95f, 0.87f, 0.72f), 2.2f);
            Facade("Facade_Teal", "FacadeHistoric", new Color(0.5f, 0.68f, 0.7f), 2.2f);
            Facade("Facade_Brick", "FacadeBrick", new Color(0.72f, 0.42f, 0.33f), 2.2f);
            Facade("Apt_Cream", "FacadeApartment", new Color(0.86f, 0.8f, 0.7f), 2.0f);
            Facade("Apt_Gray", "FacadeApartment", new Color(0.7f, 0.71f, 0.72f), 2.0f);
            Facade("Apt_Sand", "FacadeApartment", new Color(0.84f, 0.7f, 0.56f), 2.0f);
            Facade("Apt_Mint", "FacadeApartment", new Color(0.64f, 0.77f, 0.7f), 2.0f);
            Facade("Glass_Tower", "FacadeOffice", Color.white, 1.8f, 0.9f, 0.5f);
            HasFacades = applied >= 10;
            if (!HasFacades) Debug.LogWarning("[BTC Setup] Facade textures missing (run tools/gen_facades.py) - keeping the window bands.");

            // Ground-floor shop windows and bridge materials.
            a.Mat["Shop_Glass"] = Lit("Shop_Glass", new Color(0.1f, 0.09f, 0.08f), 0.9f, 0.2f, new Color(1.6f, 1.1f, 0.6f));
            a.Mat["Bridge_Steel"] = Lit("Bridge_Steel", new Color(0.72f, 0.73f, 0.76f), 0.45f, 0.6f, null);
            a.Mat["Bridge_LED"] = Lit("Bridge_LED", new Color(0.1f, 0.05f, 0.2f), 0.5f, 0f, new Color(1.6f, 0.6f, 3.2f));
            a.Mat["Mosque_Stone"] = Lit("Mosque_Stone", new Color(0.82f, 0.78f, 0.72f), 0.2f, 0f, null);
            a.Mat["Mosque_Dome"] = Lit("Mosque_Dome", new Color(0.36f, 0.4f, 0.46f), 0.55f, 0.6f, null);
            a.Mat["Minaret_Light"] = Lit("Minaret_Light", new Color(0.3f, 0.25f, 0.15f), 0.5f, 0f, new Color(3.5f, 2.6f, 1.3f));
            a.Mat["Tree_Leaves"] = Lit("Tree_Leaves", new Color(0.13f, 0.27f, 0.11f), 0.15f, 0f, null);   // PART 7: OSM trees
            a.Mat["Water_Tank"] = Lit("Water_Tank", new Color(0.78f, 0.78f, 0.76f), 0.5f, 0.3f, null);
            var stone = a.M("Mosque_Stone");
            var plaster = LoadTexture("T_Plaster_A", false);
            if (stone != null && plaster != null)
            {
                stone.SetTexture("_BaseMap", plaster);
                stone.SetTextureScale("_BaseMap", new Vector2(1f / 3f, 1f / 3f));
            }
        }
    }
}
