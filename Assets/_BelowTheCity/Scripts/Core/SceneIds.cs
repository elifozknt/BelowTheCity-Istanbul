namespace BelowTheCity.Core
{
    /// <summary>Scene names in one place. Must match files in Assets/_BelowTheCity/Scenes and Build Settings.</summary>
    public static class SceneIds
    {
        public const string MainMenu = "BTC_MainMenu";
        public const string Istanbul = "BTC_Istanbul";
        public const string Metro = "BTC_Metro";
        public const string DistrictZero = "BTC_DistrictZero"; // PART 3

        public static bool IsGameplay(string sceneName) =>
            sceneName == Istanbul || sceneName == Metro || sceneName == DistrictZero;
    }
}
