using System.Collections.Generic;
using BelowTheCity.Audio;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace BelowTheCity.EditorTools
{
    /// <summary>
    /// PART 4: surface textures on the generated materials, the audio library (import settings + Resources asset)
    /// and URP / player settings tuned for this game. All inputs are files made in this project (tools/gen_*.py).
    /// </summary>
    internal static partial class BTCAssetFactory
    {
        private const string TextureFolder = BTCPaths.Root + "/Art/Textures";
        private const string AudioFolder = BTCPaths.Root + "/Audio";

        private static void CreatePart4Data(BTCAssets a)
        {
            ApplySurfaceTextures(a);
            a.AudioLib = CreateAudioLibrary();
            ConfigureRenderPipeline();
        }

        // ---------------------------------------------------------------- textures

        private readonly struct Surface
        {
            public readonly string Texture; public readonly float TileMetres; public readonly float Bump; public readonly Color? Emission;
            public Surface(string texture, float tileMetres, float bump, Color? emission = null)
            { Texture = texture; TileMetres = tileMetres; Bump = bump; Emission = emission; }
        }

        private static readonly Dictionary<string, Surface> Surfaces = new Dictionary<string, Surface>
        {
            { "Asphalt_Wet", new Surface("Asphalt", 3f, 0.5f) },
            { "Sidewalk", new Surface("Paving", 1.6f, 0.6f) },
            { "Cobblestone", new Surface("Cobble", 1.6f, 1f) },
            { "Quay_Stone", new Surface("Stone", 2.5f, 0.8f) },
            { "Galata_Stone", new Surface("Stone", 3f, 0.8f) },
            { "Cistern_Stone", new Surface("Stone", 2.5f, 0.9f) },
            { "Facade_Stone", new Surface("Plaster", 3.2f, 0.4f) },
            { "Facade_Pink", new Surface("Plaster", 3.2f, 0.4f) },
            { "Facade_Cream", new Surface("Plaster", 3.2f, 0.4f) },
            { "Facade_Teal", new Surface("Plaster", 3.2f, 0.4f) },
            { "Facade_Brick", new Surface("Brick", 1.2f, 0.8f) },
            { "Concrete", new Surface("Concrete", 3f, 0.5f) },
            { "Roof_Dark", new Surface("Concrete", 3f, 0.4f) },
            { "Metro_Wall", new Surface("Concrete", 3f, 0.5f) },
            { "Metro_Tile", new Surface("Paving", 1f, 0.6f) },
            { "Metal_Dark", new Surface("Metal", 2f, 0.6f) },
            { "DZ_Metal", new Surface("Metal", 2f, 0.6f) },
            { "DZ_Tower", new Surface("Concrete", 4f, 0.3f) },
            { "DZ_Floor", new Surface("DZFloor", 3f, 0.6f, new Color(0.25f, 1.6f, 2.0f)) },
            { "DZ_Rock", new Surface("Rock", 6f, 1f) },
            { "Hill_Dark", new Surface("Rock", 6f, 0.8f) },
        };

        private static void ApplySurfaceTextures(BTCAssets a)
        {
            int applied = 0;
            foreach (var kv in Surfaces)
            {
                var m = a.M(kv.Key);
                if (m == null) continue;
                var s = kv.Value;
                var albedo = LoadTexture($"T_{s.Texture}_A", false);
                var normal = LoadTexture($"T_{s.Texture}_N", true);
                if (albedo == null && normal == null) continue;

                var scale = new Vector2(1f / s.TileMetres, 1f / s.TileMetres);
                if (albedo != null)
                {
                    m.SetTexture("_BaseMap", albedo);
                    // The detail textures average ~0.8: lift the tint so the overall colour stays as designed.
                    // Lit() has just reset _BaseColor this run, so this is not cumulative across setup runs.
                    var c = m.GetColor("_BaseColor");
                    if (c.maxColorComponent < 0.8f)
                        m.SetColor("_BaseColor", new Color(Mathf.Min(1f, c.r * 1.2f), Mathf.Min(1f, c.g * 1.2f), Mathf.Min(1f, c.b * 1.2f), c.a));
                }
                if (normal != null)
                {
                    m.SetTexture("_BumpMap", normal);
                    m.SetFloat("_BumpScale", s.Bump);
                    m.EnableKeyword("_NORMALMAP");
                }
                if (s.Emission.HasValue)
                {
                    var emission = LoadTexture($"T_{s.Texture}_E", false);
                    if (emission != null)
                    {
                        m.SetTexture("_EmissionMap", emission);
                        m.SetColor("_EmissionColor", s.Emission.Value);
                        m.EnableKeyword("_EMISSION");
                        m.globalIlluminationFlags = MaterialGlobalIlluminationFlags.BakedEmissive;
                    }
                }
                m.SetTextureScale("_BaseMap", scale);
                EditorUtility.SetDirty(m);
                applied++;
            }

            // Water: animated ripple normals (SurfaceScroll moves them at runtime)
            var water = a.M("Water");
            var waterNormal = LoadTexture("T_Water_N", true);
            if (water != null && waterNormal != null)
            {
                water.SetTexture("_BumpMap", waterNormal);
                water.SetFloat("_BumpScale", 0.35f);
                water.EnableKeyword("_NORMALMAP");
                water.SetTextureScale("_BaseMap", new Vector2(0.1f, 0.1f));
                EditorUtility.SetDirty(water);
                applied++;
            }
            Debug.Log($"[BTC Setup] Surface textures on {applied} materials.");
        }

        private static Texture2D LoadTexture(string name, bool normalMap)
        {
            string path = $"{TextureFolder}/{name}.png";
            var importer = AssetImporter.GetAtPath(path) as TextureImporter;
            if (importer == null) return null;
            bool dirty = false;
            var wantType = normalMap ? TextureImporterType.NormalMap : TextureImporterType.Default;
            if (importer.textureType != wantType) { importer.textureType = wantType; dirty = true; }
            if (importer.wrapMode != TextureWrapMode.Repeat) { importer.wrapMode = TextureWrapMode.Repeat; dirty = true; }
            if (importer.anisoLevel != 4) { importer.anisoLevel = 4; dirty = true; }
            if (!importer.mipmapEnabled) { importer.mipmapEnabled = true; dirty = true; }
            if (dirty) importer.SaveAndReimport();
            return AssetDatabase.LoadAssetAtPath<Texture2D>(path);
        }

        // ---------------------------------------------------------------- audio

        private static AudioLibrary CreateAudioLibrary()
        {
            var lib = EditorUtil.GetOrCreateSO<AudioLibrary>(BTCPaths.Resources + "/" + AudioLibrary.ResourcePath + ".asset");

            AudioClip Clip(string folder, string file, bool stream)
            {
                string path = $"{AudioFolder}/{folder}/{file}";
                var importer = AssetImporter.GetAtPath(path) as AudioImporter;
                if (importer == null) { Debug.LogWarning($"[BTC Setup] Missing audio file {path}"); return null; }
                var settings = importer.defaultSampleSettings;
                var load = stream ? AudioClipLoadType.Streaming : AudioClipLoadType.DecompressOnLoad;
                bool wantMono = !stream;
                if (settings.loadType != load || settings.compressionFormat != AudioCompressionFormat.Vorbis || importer.forceToMono != wantMono)
                {
                    settings.loadType = load;
                    settings.compressionFormat = AudioCompressionFormat.Vorbis;
                    settings.quality = stream ? 0.55f : 0.7f;
                    importer.defaultSampleSettings = settings;
                    importer.forceToMono = wantMono;     // 3D effects must be mono; music keeps its channels
                    importer.loadInBackground = stream;
                    importer.SaveAndReimport();
                }
                return AssetDatabase.LoadAssetAtPath<AudioClip>(path);
            }

            AudioClip Sfx(string n) => Clip("SFX", n + ".wav", false);

            AudioLibrary.Sound S(SoundId id, float volume, float spatial, float maxDistance, params string[] files)
            {
                var clips = new List<AudioClip>();
                foreach (var f in files) { var c = Sfx(f); if (c != null) clips.Add(c); }
                return new AudioLibrary.Sound { id = id, clips = clips.ToArray(), volume = volume, spatial = spatial, maxDistance = maxDistance };
            }

            lib.sounds = new[]
            {
                S(SoundId.Footstep, 0.5f, 1f, 18f, "footstep_1", "footstep_2", "footstep_3", "footstep_4"),
                S(SoundId.Land, 0.8f, 1f, 22f, "land"),
                S(SoundId.Jump, 0.5f, 1f, 15f, "jump"),
                S(SoundId.UIClick, 0.7f, 0f, 10f, "ui_click"),
                S(SoundId.UIHover, 0.4f, 0f, 10f, "ui_hover"),
                S(SoundId.Notify, 0.7f, 0f, 10f, "notify"),
                S(SoundId.PhoneMessage, 0.8f, 0f, 10f, "phone_message"),
                S(SoundId.Pickup, 0.7f, 1f, 15f, "pickup"),
                S(SoundId.Throw, 0.7f, 1f, 20f, "throw"),
                S(SoundId.Impact, 0.9f, 1f, 40f, "impact_1", "impact_2"),
                S(SoundId.DoorSlide, 0.9f, 1f, 30f, "door_slide"),
                S(SoundId.Lever, 1f, 1f, 30f, "lever"),
                S(SoundId.ScanPulse, 0.8f, 0.6f, 30f, "scan_pulse"),
                S(SoundId.SentinelSuspicious, 0.9f, 1f, 35f, "sentinel_suspicious"),
                S(SoundId.SentinelAlert, 1f, 1f, 50f, "sentinel_alert"),
                S(SoundId.Capture, 1f, 0.5f, 30f, "capture"),
                S(SoundId.MenderBeep, 0.9f, 0f, 30f, "mender_beep"),
                S(SoundId.NodeRepaired, 0.9f, 0f, 10f, "node_repaired"),
                S(SoundId.CellInsert, 1f, 1f, 30f, "cell_insert"),
                S(SoundId.BarrierDown, 0.9f, 0f, 10f, "barrier_down"),
                S(SoundId.CoreAwake, 1f, 0f, 10f, "core_awake"),
                S(SoundId.Firework, 1f, 0.85f, 400f, "firework"),
                S(SoundId.Checkpoint, 0.7f, 0f, 10f, "checkpoint"),
                S(SoundId.MissionComplete, 0.9f, 0f, 10f, "mission_complete"),
                S(SoundId.GameOver, 1f, 0f, 10f, "game_over"),
                S(SoundId.Victory, 1f, 0f, 10f, "victory"),
                S(SoundId.Horn, 1f, 1f, 60f, "horn"),
                S(SoundId.Damage, 0.8f, 0f, 10f, "damage"),
                // PART 6: vehicle crashes
                S(SoundId.CarCrash, 1f, 1f, 70f, "car_crash_1", "car_crash_2", "car_crash_3"),
                S(SoundId.CarBump, 0.85f, 1f, 40f, "car_bump_1", "car_bump_2"),
                S(SoundId.GlassBreak, 0.9f, 1f, 35f, "glass_break"),
                S(SoundId.CarScrape, 0.7f, 1f, 30f, "car_scrape"),
                // PART 8: gunfights + side jobs
                S(SoundId.Gunshot, 1f, 0.7f, 90f, "gunshot_1", "gunshot_2"),
                S(SoundId.GunshotEnemy, 0.9f, 1f, 110f, "gunshot_enemy_1", "gunshot_enemy_2"),
                S(SoundId.Reload, 0.8f, 0.8f, 15f, "reload"),
                S(SoundId.EmptyClick, 0.8f, 0.8f, 10f, "empty_click"),
                S(SoundId.BulletImpact, 0.7f, 1f, 30f, "bullet_impact_1", "bullet_impact_2"),
                S(SoundId.HitMarker, 0.6f, 0f, 10f, "hit_marker"),
                S(SoundId.BulletWhiz, 0.8f, 1f, 15f, "bullet_whiz"),
                S(SoundId.JobStart, 0.8f, 0f, 10f, "job_start"),
                S(SoundId.JobComplete, 0.9f, 0f, 10f, "job_complete"),
                S(SoundId.JobFail, 0.9f, 0f, 10f, "job_fail"),
                // PART 9
                S(SoundId.Explosion, 1f, 0.85f, 260f, "explosion_1", "explosion_2"),
                S(SoundId.SlowMoWhoosh, 0.8f, 0f, 10f, "slowmo_whoosh"),
                // PART 10
                S(SoundId.CrateOpen, 0.9f, 0.8f, 30f, "crate_open"),
                S(SoundId.ReelTick, 0.5f, 0f, 10f, "reel_tick"),
            };
            foreach (var s in lib.sounds) if (s.id == SoundId.Gunshot || s.id == SoundId.GunshotEnemy || s.id == SoundId.BulletImpact) s.cooldown = 0.03f;
            foreach (var s in lib.sounds) if (s.id == SoundId.Firework || s.id == SoundId.Footstep) s.cooldown = 0.08f;
            foreach (var s in lib.sounds) if (s.id == SoundId.CarCrash || s.id == SoundId.CarBump) s.cooldown = 0.12f;
            foreach (var s in lib.sounds) if (s.id == SoundId.UIClick || s.id == SoundId.Notify || s.id == SoundId.Capture) s.pitch = Vector2.one;

            lib.music = new[]
            {
                new AudioLibrary.MusicLoop { id = MusicId.Istanbul, clip = Clip("Music", "music_istanbul.ogg", true) },
                new AudioLibrary.MusicLoop { id = MusicId.Metro, clip = Clip("Music", "music_metro.ogg", true) },
                new AudioLibrary.MusicLoop { id = MusicId.DistrictZero, clip = Clip("Music", "music_district.ogg", true) },
                new AudioLibrary.MusicLoop { id = MusicId.Finale, clip = Clip("Music", "music_finale.ogg", true) },
            };
            lib.ambience = new[]
            {
                new AudioLibrary.AmbienceLoop { id = AmbienceId.City, clip = Clip("Ambience", "amb_city.ogg", true) },
                new AudioLibrary.AmbienceLoop { id = AmbienceId.Sea, clip = Clip("Ambience", "amb_sea.ogg", true) },
                new AudioLibrary.AmbienceLoop { id = AmbienceId.Metro, clip = Clip("Ambience", "amb_metro.ogg", true) },
                new AudioLibrary.AmbienceLoop { id = AmbienceId.DistrictZero, clip = Clip("Ambience", "amb_district.ogg", true) },
            };
            lib.engineLoop = Sfx("engine_loop");
            lib.sparkLoop = Sfx("spark_loop");
            lib.elevatorLoop = Sfx("elevator_loop");
            EditorUtility.SetDirty(lib);
            return lib;
        }

        // ---------------------------------------------------------------- render pipeline + player

        private static void ConfigureRenderPipeline()
        {
            var assets = new List<UniversalRenderPipelineAsset>();
            if (GraphicsSettings.defaultRenderPipeline is UniversalRenderPipelineAsset d) assets.Add(d);
            if (QualitySettings.renderPipeline is UniversalRenderPipelineAsset q && !assets.Contains(q)) assets.Add(q);
            if (assets.Count == 0)
            {
                Debug.LogWarning("[BTC Setup] No URP asset found in Graphics/Quality settings - skipped pipeline tuning.");
                return;
            }
            foreach (var urp in assets)
            {
                urp.useSRPBatcher = true;           // fewer CPU draw-call costs for our many small boxes
                urp.supportsHDR = true;             // emissive neon + bloom
                urp.shadowDistance = 110f;          // open city; quality presets lower it at runtime
                urp.shadowCascadeCount = 4;
                urp.maxAdditionalLightsCount = 8;
                urp.msaaSampleCount = 1;            // SMAA on the camera instead
                urp.renderScale = 1f;
                EditorUtility.SetDirty(urp);
                Debug.Log($"[BTC Setup] URP asset '{urp.name}' tuned (SRP Batcher, HDR, shadows 110 m x4, 8 extra lights).");
            }
        }
    }
}
