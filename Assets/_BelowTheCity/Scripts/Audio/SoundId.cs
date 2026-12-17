namespace BelowTheCity.Audio
{
    /// <summary>Every sound effect the game asks for by name. Clips live in the AudioLibrary asset.</summary>
    public enum SoundId
    {
        None,
        Footstep, Land, Jump,
        UIClick, UIHover, Notify, PhoneMessage,
        Pickup, Throw, Impact,
        DoorSlide, Lever, ScanPulse,
        SentinelSuspicious, SentinelAlert, Capture,
        MenderBeep, NodeRepaired, CellInsert, BarrierDown, CoreAwake,
        Firework, Checkpoint, MissionComplete, GameOver, Victory,
        Horn, Damage,
        CarCrash, CarBump, GlassBreak, CarScrape,  // PART 6 (appended: serialized as ints)
        Gunshot, GunshotEnemy, Reload, EmptyClick, BulletImpact, HitMarker, JobStart, JobComplete, JobFail, BulletWhiz,   // PART 8
        Explosion, SlowMoWhoosh,   // PART 9
        CrateOpen, ReelTick   // PART 10
    }

    public enum MusicId { None, Istanbul, Metro, DistrictZero, Finale }

    public enum AmbienceId { None, City, Sea, Metro, DistrictZero }
}
