namespace BelowTheCity.EditorTools
{
    internal static class BTCPaths
    {
        public const string Root = "Assets/_BelowTheCity";
        public const string Scenes = Root + "/Scenes";
        public const string Materials = Root + "/Materials/Generated";
        public const string Models = Root + "/Models/Generated";
        public const string Prefabs = Root + "/Prefabs";
        public const string ScriptableObjects = Root + "/ScriptableObjects";
        public const string Events = ScriptableObjects + "/Events";
        public const string Rendering = Root + "/Settings/Rendering";
        public const string Animations = Root + "/Animations";
        public const string Resources = Root + "/Resources";

        public const string InputActions = Root + "/Settings/Input/BTC_Controls.inputactions";
        public const string Credits = Root + "/UI/Credits.txt";
        public const string Mixer = Root + "/Audio/BTC_Mixer.mixer";

        public const string MainMenuScene = Scenes + "/BTC_MainMenu.unity";
        public const string IstanbulScene = Scenes + "/BTC_Istanbul.unity";
        public const string MetroScene = Scenes + "/BTC_Metro.unity";
        public const string DistrictZeroScene = Scenes + "/BTC_DistrictZero.unity";

        public static readonly string[] AllFolders =
        {
            Root + "/Scenes", Root + "/Scripts", Root + "/Prefabs", Root + "/Materials", Materials,
            Root + "/Models", Models, Root + "/Audio", Root + "/Audio/Music", Root + "/Audio/SFX",
            Animations, Root + "/VFX", Root + "/UI", ScriptableObjects, Events, Root + "/Editor",
            Root + "/Tests", Root + "/Settings", Rendering, Resources
        };
    }
}
