using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace BelowTheCity.EditorTools
{
    /// <summary>Small helpers shared by the setup builders. Serialized fields are set through
    /// SerializedObject so private [SerializeField]s can be wired and missing names only warn.</summary>
    internal static class EditorUtil
    {
        // ---------------- Folders & assets ----------------

        public static void EnsureFolder(string path)
        {
            path = path.Replace('\\', '/').TrimEnd('/');
            if (AssetDatabase.IsValidFolder(path)) return;
            string parent = Path.GetDirectoryName(path)?.Replace('\\', '/');
            if (!string.IsNullOrEmpty(parent)) EnsureFolder(parent);
            AssetDatabase.CreateFolder(parent, Path.GetFileName(path));
        }

        public static T GetOrCreateSO<T>(string path) where T : ScriptableObject
        {
            var asset = AssetDatabase.LoadAssetAtPath<T>(path);
            if (asset != null) return asset;
            EnsureFolder(Path.GetDirectoryName(path));
            asset = ScriptableObject.CreateInstance<T>();
            AssetDatabase.CreateAsset(asset, path);
            return asset;
        }

        // ---------------- Serialized field setters ----------------

        private static bool Find(Object target, string field, out SerializedObject so, out SerializedProperty prop, bool warn = true)
        {
            so = new SerializedObject(target);
            prop = so.FindProperty(field);
            if (prop == null && warn)
                Debug.LogWarning($"[BTC Setup] Field '{field}' not found on {target.GetType().Name} ({target.name}). Set it manually in the Inspector.");
            return prop != null;
        }

        public static void SetRef(Object target, string field, Object value)
        {
            if (target == null || !Find(target, field, out var so, out var p)) return;
            if (value == null && !ReferenceEquals(value, null))   // destroyed or unloaded, not "left empty on purpose"
                Debug.LogError($"[BTC Setup] '{field}' on {target.GetType().Name} ({target.name}): the asset was unloaded before it was assigned.");
            p.objectReferenceValue = value;
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        public static void SetRefs<T>(Object target, string field, IList<T> values) where T : Object
        {
            if (target == null || !Find(target, field, out var so, out var p)) return;
            p.arraySize = values.Count;
            for (int i = 0; i < values.Count; i++) p.GetArrayElementAtIndex(i).objectReferenceValue = values[i];
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        public static void SetStrings(Object target, string field, IList<string> values)
        {
            if (target == null || !Find(target, field, out var so, out var p)) return;
            p.arraySize = values.Count;
            for (int i = 0; i < values.Count; i++) p.GetArrayElementAtIndex(i).stringValue = values[i];
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        /// <summary>GetComponent returns a "fake null" in the Editor, so never use ?? with it.</summary>
        public static T GetOrAdd<T>(GameObject go) where T : Component
        {
            var c = go.GetComponent<T>();
            return c != null ? c : go.AddComponent<T>();
        }

        public static bool SetFloat(Object target, string field, float value, bool warn = true)
        {
            if (target == null || !Find(target, field, out var so, out var p, warn)) return false;
            p.floatValue = value;
            so.ApplyModifiedPropertiesWithoutUndo();
            return true;
        }

        public static bool SetInt(Object target, string field, int value, bool warn = true)
        {
            if (target == null || !Find(target, field, out var so, out var p, warn)) return false;
            p.intValue = value;
            so.ApplyModifiedPropertiesWithoutUndo();
            return true;
        }

        public static bool SetBool(Object target, string field, bool value, bool warn = true)
        {
            if (target == null || !Find(target, field, out var so, out var p, warn)) return false;
            p.boolValue = value;
            so.ApplyModifiedPropertiesWithoutUndo();
            return true;
        }

        public static bool SetString(Object target, string field, string value, bool warn = true)
        {
            if (target == null || !Find(target, field, out var so, out var p, warn)) return false;
            p.stringValue = value;
            so.ApplyModifiedPropertiesWithoutUndo();
            return true;
        }

        public static bool SetVector3(Object target, string field, Vector3 value, bool warn = true)
        {
            if (target == null || !Find(target, field, out var so, out var p, warn)) return false;
            p.vector3Value = value;
            so.ApplyModifiedPropertiesWithoutUndo();
            return true;
        }

        public static bool SetLayerMask(Object target, string field, int mask, bool warn = true)
        {
            if (target == null || !Find(target, field, out var so, out var p, warn)) return false;
            p.intValue = mask;
            so.ApplyModifiedPropertiesWithoutUndo();
            return true;
        }

        public static bool SetEnumByName(Object target, string field, string enumName, bool warn = true)
        {
            if (target == null || !Find(target, field, out var so, out var p, warn)) return false;
            int idx = System.Array.IndexOf(p.enumNames, enumName);
            if (idx < 0) { if (warn) Debug.LogWarning($"[BTC Setup] Enum value '{enumName}' not found on {field}."); return false; }
            p.enumValueIndex = idx;
            so.ApplyModifiedPropertiesWithoutUndo();
            return true;
        }

        // ---------------- Layers & tags ----------------

        private static SerializedObject TagManager() =>
            new SerializedObject(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/TagManager.asset")[0]);

        public static void EnsureLayer(string layerName)
        {
            var tm = TagManager();
            var layers = tm.FindProperty("layers");
            for (int i = 0; i < layers.arraySize; i++)
                if (layers.GetArrayElementAtIndex(i).stringValue == layerName) return;
            for (int i = 8; i < layers.arraySize; i++)
            {
                var e = layers.GetArrayElementAtIndex(i);
                if (!string.IsNullOrEmpty(e.stringValue)) continue;
                e.stringValue = layerName;
                tm.ApplyModifiedPropertiesWithoutUndo();
                return;
            }
            Debug.LogError($"[BTC Setup] No free user layer for '{layerName}'.");
        }

        /// <summary>Names a NavMesh area (Window > AI > Navigation). Cost stays 1: only cars treat it differently.</summary>
        public static void EnsureNavArea(int index, string areaName)
        {
            var assets = AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/NavMeshAreas.asset");
            if (assets.Length == 0) return;
            var so = new SerializedObject(assets[0]);
            var areas = so.FindProperty("areas");
            if (areas == null || index >= areas.arraySize) return;
            var n = areas.GetArrayElementAtIndex(index).FindPropertyRelative("name");
            if (n == null || n.stringValue == areaName) return;
            n.stringValue = areaName;
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        public static void EnsureTag(string tag)
        {
            var tm = TagManager();
            var tags = tm.FindProperty("tags");
            for (int i = 0; i < tags.arraySize; i++)
                if (tags.GetArrayElementAtIndex(i).stringValue == tag) return;
            tags.InsertArrayElementAtIndex(tags.arraySize);
            tags.GetArrayElementAtIndex(tags.arraySize - 1).stringValue = tag;
            tm.ApplyModifiedPropertiesWithoutUndo();
        }

        public static int Layer(string name)
        {
            int l = LayerMask.NameToLayer(name);
            return l < 0 ? 0 : l;
        }

        public static void SetLayerRecursive(GameObject go, int layer)
        {
            go.layer = layer;
            foreach (Transform c in go.transform) SetLayerRecursive(c.gameObject, layer);
        }

        // ---------------- Geometry ----------------

        public static GameObject Empty(string name, Transform parent, Vector3 localPos = default)
        {
            var go = new GameObject(name);
            if (parent != null) go.transform.SetParent(parent, false);
            go.transform.localPosition = localPos;
            return go;
        }

        public static GameObject Prim(PrimitiveType type, string name, Transform parent, Vector3 localPos, Vector3 scale,
            Material mat, bool collider = true, Quaternion? rotation = null)
        {
            var go = GameObject.CreatePrimitive(type);
            go.name = name;
            if (parent != null) go.transform.SetParent(parent, false);
            go.transform.localPosition = localPos;
            go.transform.localRotation = rotation ?? Quaternion.identity;
            go.transform.localScale = scale;
            if (type == PrimitiveType.Cube) go.GetComponent<MeshFilter>().sharedMesh = BoxMeshLibrary.Get(scale); // world-size UVs
            if (mat != null) go.GetComponent<Renderer>().sharedMaterial = mat;
            if (!collider) Object.DestroyImmediate(go.GetComponent<Collider>());
            return go;
        }

        /// <summary>Axis-aligned (or rotated) box from center and size.</summary>
        public static GameObject Box(string name, Transform parent, Vector3 center, Vector3 size, Material mat,
            bool collider = true, Quaternion? rotation = null) =>
            Prim(PrimitiveType.Cube, name, parent, center, size, mat, collider, rotation);

        /// <summary>Unity cylinder primitive is 2 m tall: this takes real radius/height and the base Y.</summary>
        public static GameObject Cylinder(string name, Transform parent, Vector3 basePos, float radius, float height,
            Material mat, bool collider = true) =>
            Prim(PrimitiveType.Cylinder, name, parent, basePos + Vector3.up * (height * 0.5f),
                new Vector3(radius * 2f, height * 0.5f, radius * 2f), mat, collider);

        public static GameObject Invisible(string name, Transform parent, Vector3 center, Vector3 size)
        {
            var go = Empty(name, parent, center);
            go.AddComponent<BoxCollider>().size = size;
            return go;
        }

        public static void MarkStaticRecursive(GameObject root)
        {
            const StaticEditorFlags flags = StaticEditorFlags.ContributeGI | StaticEditorFlags.OccluderStatic |
                                            StaticEditorFlags.OccludeeStatic | StaticEditorFlags.BatchingStatic |
                                            StaticEditorFlags.ReflectionProbeStatic;
            foreach (var t in root.GetComponentsInChildren<Transform>(true))
            {
                // Small props and lights should not occlude; keep them batchable only.
                bool big = t.lossyScale.x * t.lossyScale.z > 16f && t.lossyScale.y > 2f;
                GameObjectUtility.SetStaticEditorFlags(t.gameObject, big ? flags : flags & ~StaticEditorFlags.OccluderStatic);
            }
        }
    }
}
