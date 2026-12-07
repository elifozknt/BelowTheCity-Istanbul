using BelowTheCity.AI;
using BelowTheCity.CameraSystem;
using BelowTheCity.Core;
using BelowTheCity.Missions;
using UnityEngine;

namespace BelowTheCity.Audio
{
    /// <summary>
    /// Turns game events into sound (and a little camera shake) without the gameplay code knowing about audio:
    /// player noise -> footsteps / landing / impacts / scanner, phone + toasts, objective and mission chimes,
    /// energy line repairs, the core awakening, game over and victory stings.
    /// Lives on the Bootstrap prefab next to the services it listens to.
    /// </summary>
    public sealed class GameAudioDirector : MonoBehaviour
    {
        [SerializeField, Min(0f)] private float footstepVolume = 0.55f;
        [SerializeField, Min(0f)] private float sprintFootstepVolume = 0.85f;

        private int lastRepaired = -1;
        private bool subscribedServices;

        private void OnEnable()
        {
            NoiseSystem.NoiseEmitted += OnNoise;
            GameNotifications.Posted += OnMessage;
        }

        private void Start() => SubscribeServices(true);

        private void OnDisable()
        {
            NoiseSystem.NoiseEmitted -= OnNoise;
            GameNotifications.Posted -= OnMessage;
            SubscribeServices(false);
        }

        private void SubscribeServices(bool on)
        {
            if (on == subscribedServices) return;
            subscribedServices = on;
            var gm = GameManager.Instance;
            var missions = MissionManager.Instance;
            var world = WorldStateManager.Instance;
            if (on)
            {
                if (gm != null) gm.StateChanged += OnGameState;
                if (missions != null) { missions.ObjectiveChanged += OnObjective; missions.MissionCompleted += OnMissionDone; }
                if (world != null) { world.EnergyChanged += OnEnergy; world.FlagChanged += OnFlag; world.Restored += OnRestored; lastRepaired = world.EnergyNodesRepaired; }
            }
            else
            {
                if (gm != null) gm.StateChanged -= OnGameState;
                if (missions != null) { missions.ObjectiveChanged -= OnObjective; missions.MissionCompleted -= OnMissionDone; }
                if (world != null) { world.EnergyChanged -= OnEnergy; world.FlagChanged -= OnFlag; world.Restored -= OnRestored; }
            }
        }

        // ---------------------------------------------------------------- noise -> sound

        private void OnNoise(NoiseEvent e)
        {
            switch (e.Type)
            {
                case NoiseType.Footstep:
                    bool player = e.Source != null && PlayerLocator.Player != null && e.Source.transform == PlayerLocator.Player;
                    if (player) Sfx.Play(SoundId.Footstep, e.Position, e.Radius > 5f ? sprintFootstepVolume : footstepVolume);
                    break;
                case NoiseType.Landing:
                    Sfx.Play(SoundId.Land, e.Position);
                    break;
                case NoiseType.Distraction:
                    Sfx.Play(SoundId.Impact, e.Position, Mathf.Clamp01(0.4f + e.Radius / 20f));
                    break;
                case NoiseType.Scanner:
                    Sfx.Play(SoundId.ScanPulse, e.Position);
                    break;
            }
        }

        private void OnMessage(GameMessage m) => Sfx.Play2D(m.IsPhoneMessage ? SoundId.PhoneMessage : SoundId.Notify, m.IsPhoneMessage ? 1f : 0.6f);

        // ---------------------------------------------------------------- game flow

        private void OnObjective(MissionDefinition mission, ObjectiveDefinition objective, int index)
        {
            if (index > 0) Sfx.Play2D(SoundId.Checkpoint, 0.8f);
        }

        private void OnMissionDone(MissionDefinition mission) => Sfx.Play2D(SoundId.MissionComplete);

        private void OnGameState(GameState previous, GameState next)
        {
            var audio = AudioManager.Instance;
            if (next == GameState.GameOver)
            {
                Sfx.Play2D(SoundId.GameOver);
                if (audio != null) audio.StopMusic();
            }
            else if (next == GameState.Victory)
            {
                Sfx.Play2D(SoundId.Victory);
                var lib = AudioLibrary.Instance;
                if (audio != null && lib != null) audio.PlayMusic(lib.Music(MusicId.Finale));
            }
        }

        // ---------------------------------------------------------------- Dual World

        private void OnEnergy(int repaired, int required)
        {
            if (lastRepaired >= 0 && repaired > lastRepaired)
            {
                Sfx.Play2D(SoundId.NodeRepaired);
                CameraShake.Shake(PlayerLocator.Position, 0.25f);
                if (repaired >= required) Sfx.Play2D(SoundId.BarrierDown);
            }
            lastRepaired = repaired;
        }

        private void OnFlag(string id, bool value)
        {
            if (!value) return;
            if (id == WorldFlags.CoreActivated)
            {
                Sfx.Play2D(SoundId.CoreAwake);
                CameraShake.Shake(PlayerLocator.Position, 1.2f);
            }
            else if (id == WorldFlags.MenderAwake)
            {
                Sfx.Play2D(SoundId.MenderBeep);
            }
        }

        private void OnRestored()
        {
            var world = WorldStateManager.Instance;
            lastRepaired = world != null ? world.EnergyNodesRepaired : -1;
        }
    }
}
