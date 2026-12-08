using System.Linq;
using System.Text;
using UnityEditor;
using UnityEngine;

namespace BelowTheCity.EditorTools
{
    /// <summary>PART 6 helpers: folders for the teacher avatar, a checker that says what is missing, accessory toggle.</summary>
    internal static class Part6Menu
    {
        private const string Root = "Below The City/Part 6/";

        [MenuItem(Root + "1 - Create Teacher Folders", priority = 60)]
        private static void CreateFolders()
        {
            EditorUtil.EnsureFolder(BTCAssetFactory.TeacherFolder);
            EditorUtil.EnsureFolder(BTCAssetFactory.MixamoFolder);
            AssetDatabase.Refresh();
            EditorUtility.RevealInFinder(BTCAssetFactory.TeacherFolder);
            Debug.Log($"[BTC] Put the MetaPerson FBX (+ textures) in {BTCAssetFactory.TeacherFolder} and the Mixamo FBX files in {BTCAssetFactory.MixamoFolder}.");
        }

        [MenuItem(Root + "2 - Check Teacher Files", priority = 61)]
        private static void Check()
        {
            var sb = new StringBuilder();
            string model = BTCAssetFactory.FindTeacherModelPath();
            sb.AppendLine(model != null ? "✔ Model: " + model : "✘ No .fbx in " + BTCAssetFactory.TeacherFolder);
            var files = AssetDatabase.IsValidFolder(BTCAssetFactory.MixamoFolder)
                ? AssetDatabase.FindAssets("t:Model", new[] { BTCAssetFactory.MixamoFolder }).Select(AssetDatabase.GUIDToAssetPath).ToList()
                : new System.Collections.Generic.List<string>();
            foreach (var (role, keys, _) in BTCAssetFactory.TeacherClipRoles)
            {
                var hit = files.FirstOrDefault(f => BTCAssetFactory.TeacherRoleFor(f) == role);
                bool required = role == "idle" || role == "walk" || role == "run";
                sb.AppendLine(hit != null ? $"✔ {role}: {System.IO.Path.GetFileName(hit)}"
                                          : $"{(required ? "✘" : "–")} {role}: file name with '{keys[0]}' {(required ? "(REQUIRED)" : "(optional)")}");
            }
            sb.AppendLine();
            sb.AppendLine("Then: Below The City → Run Full Setup (All Parts).");
            EditorUtility.DisplayDialog("Teacher character", sb.ToString(), "OK");
        }

        [MenuItem(Root + "Teacher Accessories (lanyard + sunglasses)", priority = 62)]
        private static void ToggleAccessories()
        {
            BTCAssetFactory.TeacherAccessories = !BTCAssetFactory.TeacherAccessories;
            Debug.Log("[BTC] Teacher accessories " + (BTCAssetFactory.TeacherAccessories ? "ON" : "OFF") + " (applies on the next setup run).");
        }

        [MenuItem(Root + "Teacher Accessories (lanyard + sunglasses)", true)]
        private static bool ToggleAccessoriesValidate()
        {
            Menu.SetChecked(Root + "Teacher Accessories (lanyard + sunglasses)", BTCAssetFactory.TeacherAccessories);
            return true;
        }
    }
}
