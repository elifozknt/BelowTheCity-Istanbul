using System.Collections.Generic;
using System.Linq;
using BelowTheCity.Missions;
using BelowTheCity.Vehicles;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

namespace BelowTheCity.EditorTools
{
    /// <summary>
    /// PART 17: the courier's vehicle becomes an open-wheel race car. Only the look, the seat, the sound and the tuning of
    /// Vehicle_DeliveryVan.prefab change: id "delivery_van", missions, WheelColliders and the driving code stay the same.
    /// Safe to run again.
    /// </summary>
    internal static class RaceCarBuilder
    {
        private const float AxleFront = 1.75f, AxleRear = -1.65f, HalfTrack = 0.85f, WheelRadius = 0.40f;

        public static void Install()
        {
            var bodyModel = Model("BTC_F1_Body");
            var wheelModel = Model("BTC_F1_Wheel");
            if (bodyModel == null || wheelModel == null) return;

            const string path = BTCPaths.Prefabs + "/Vehicle_DeliveryVan.prefab";
            var root = PrefabUtility.LoadPrefabContents(path);
            try
            {
                Body(root, bodyModel);
                Wheels(root.transform, wheelModel);
                Seat(root.transform);
                Drive(root);
                foreach (var part in new[] { "Shell", "Wheels" })
                    EditorUtil.SetLayerRecursive(root.transform.Find(part).gameObject, EditorUtil.Layer("Vehicle"));
                PrefabUtility.SaveAsPrefabAsset(root, path);
            }
            finally { PrefabUtility.UnloadPrefabContents(root); }
            Texts();
        }

        private static GameObject Model(string name)
        {
            var model = AssetDatabase.LoadAssetAtPath<GameObject>($"{BTCPaths.Root}/Models/Props/{name}.fbx");
            if (model == null) Debug.LogError("[BTC Extras] Model missing: " + name);
            return model;
        }

        private static void Body(GameObject root, GameObject model)
        {
            var lods = root.GetComponent<LODGroup>();   // pointed at the old model
            if (lods != null) Object.DestroyImmediate(lods);
            var shell = root.transform.Find("Shell");
            foreach (var old in shell.Cast<Transform>().Where(t => !t.name.StartsWith("Collider_")).ToList()) Object.DestroyImmediate(old.gameObject);
            var body = (GameObject)PrefabUtility.InstantiatePrefab(model, shell);
            body.name = "Model";
            // the lower edge stays as high as on the old car, so kerbs and ramps feel the same
            Box(shell.Find("Collider_Body"), new Vector3(0f, 0.50f, 0.2f), new Vector3(1.9f, 0.50f, 5.0f));
            Box(shell.Find("Collider_Cabin"), new Vector3(0f, 0.93f, -0.85f), new Vector3(0.7f, 0.42f, 1.9f));

            var damage = root.GetComponent<VehicleDamage>();
            EditorUtil.SetRefs(damage, "deformTargets", body.GetComponentsInChildren<MeshFilter>(true));
            Move(root.transform, "EngineSmoke", new Vector3(0f, 0.95f, -1.4f));
            Move(root.transform, "HeadlightBeam_L", new Vector3(-0.8f, 0.42f, 2.7f));
            Move(root.transform, "HeadlightBeam_R", new Vector3(0.8f, 0.42f, 2.7f));
        }

        /// <summary>Sets an invisible collider, whether its size sits in the BoxCollider or in the scale.</summary>
        private static void Box(Transform t, Vector3 centre, Vector3 size)
        {
            var box = t.GetComponent<BoxCollider>();
            t.localPosition = centre;
            t.localScale = Vector3.one;
            box.center = Vector3.zero;
            box.size = size;
        }

        private static void Move(Transform root, string name, Vector3 position)
        {
            var t = root.Find(name);
            if (t != null) t.localPosition = position;
        }

        private static void Wheels(Transform root, GameObject model)
        {
            var wheels = root.Find("Wheels");
            foreach (var id in new[] { "FL", "FR", "RL", "RR" })
            {
                bool left = id[1] == 'L', rear = id[0] == 'R';
                float x = left ? -HalfTrack : HalfTrack, z = rear ? AxleRear : AxleFront;
                var collider = wheels.Find("WC_" + id);
                collider.localPosition = new Vector3(x, collider.localPosition.y, z);
                var tyre = collider.GetComponent<WheelCollider>();   // racing tyres: the power reaches the road
                var grip = tyre.forwardFriction;
                grip.stiffness = 2.4f;
                tyre.forwardFriction = grip;
                grip = tyre.sidewaysFriction;
                grip.stiffness = 1.5f;
                tyre.sidewaysFriction = grip;
                var old = wheels.Find("Wheel_" + id);
                if (old != null) Object.DestroyImmediate(old.gameObject);

                var wheel = (GameObject)PrefabUtility.InstantiatePrefab(model, wheels);
                wheel.name = "Wheel_" + id;
                wheel.transform.localPosition = new Vector3(x, WheelRadius, z);
                wheel.transform.localRotation = Quaternion.Euler(0f, left ? 180f : 0f, 0f);
                wheel.transform.localScale = new Vector3(rear ? 1.15f : 1f, 1f, 1f);
                var visual = wheel.AddComponent<WheelVisual>();
                EditorUtil.SetRef(visual, "wheel", collider.GetComponent<WheelCollider>());
                EditorUtil.SetVector3(visual, "meshRotationOffset", new Vector3(0f, left ? 180f : 0f, 0f));
            }
        }

        private static void Seat(Transform root)
        {
            Move(root, "SeatPoint", new Vector3(0f, 0.43f, 0.05f));   // in the middle, high enough to see the driver, hands on the race wheel
            Move(root, "CameraTarget", new Vector3(0f, 1.3f, 0f));
        }

        private static void Drive(GameObject root)
        {
            const string path = BTCPaths.ScriptableObjects + "/SO_Vehicle_RaceCar.asset";
            var settings = AssetDatabase.LoadAssetAtPath<VehicleSettings>(path);
            if (settings == null)
            {
                settings = Object.Instantiate(AssetDatabase.LoadAssetAtPath<VehicleSettings>(BTCPaths.ScriptableObjects + "/SO_Vehicle_Van.asset"));
                settings.motorTorque = 1900f;
                settings.maxForwardSpeedKmh = 165f;
                settings.brakeTorque = 4200f;
                settings.highSpeedSteerFactor = 0.32f;
                settings.downforce = 90f;
                AssetDatabase.CreateAsset(settings, path);
            }
            EditorUtil.SetRef(root.GetComponent<VehicleController>(), "settings", settings);

            var clip = AssetDatabase.LoadAssetAtPath<AudioClip>(BTCPaths.Root + "/Audio/SFX/f1_engine_loop.wav");
            if (clip == null) { Debug.LogError("[BTC Extras] Sound missing: f1_engine_loop"); return; }
            root.GetComponent<AudioSource>().clip = clip;
            var engine = new SerializedObject(root.GetComponent<VehicleEngineAudio>());
            engine.FindProperty("pitchRange").vector2Value = new Vector2(0.55f, 2.3f);
            engine.FindProperty("volumeRange").vector2Value = new Vector2(0.18f, 0.6f);
            engine.ApplyModifiedPropertiesWithoutUndo();
        }

        /// <summary>Only the words: the objective still asks for "delivery_van".</summary>
        private static void Texts()
        {
            var mission = AssetDatabase.LoadAssetAtPath<ScriptableObject>(BTCPaths.ScriptableObjects + "/Missions/MS_01_LastDelivery.asset");
            if (mission == null) return;
            var so = new SerializedObject(mission);
            var p = so.GetIterator();
            while (p.Next(true))
                if (p.propertyType == SerializedPropertyType.String && p.stringValue.Contains("amyonete bin"))
                    p.stringValue = p.stringValue.Replace("kamyonete bin", "yarış arabana bin").Replace("Kamyonete bin", "Yarış arabana bin");
            so.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(mission);
        }

        // ================================================================ scarf

        /// <summary>A striped scarf on the chest bone. Clothes, hair and skin of the avatar are not touched.</summary>
        public static void Scarf(GameObject player)
        {
            foreach (var old in player.GetComponentsInChildren<Transform>(true).Where(t => t.name == "Scarf").ToList()) Object.DestroyImmediate(old.gameObject);
            var teacher = player.GetComponentsInChildren<Transform>(true).FirstOrDefault(t => t.name == "Teacher");
            var chest = teacher == null ? null : teacher.GetComponentsInChildren<Transform>(true).FirstOrDefault(t => t.name == "Spine2");
            var model = Model("BTC_Scarf");
            if (chest == null || model == null) { Debug.LogWarning("[BTC Extras] No teacher avatar on the player: no scarf."); return; }

            var scarf = (GameObject)PrefabUtility.InstantiatePrefab(model, teacher);   // modelled in the avatar's own rest pose
            scarf.name = "Scarf";
            scarf.transform.SetParent(chest, true);
            foreach (var r in scarf.GetComponentsInChildren<Renderer>()) r.shadowCastingMode = ShadowCastingMode.On;
        }
    }
}
