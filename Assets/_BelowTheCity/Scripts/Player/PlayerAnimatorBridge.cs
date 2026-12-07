using UnityEngine;

namespace BelowTheCity.Player
{
    /// <summary>
    /// Drives the Animator from PlayerController state (velocity-synchronised animation).
    /// Parameters created by the setup tool: Speed (float, m/s), Grounded (bool), Jump (trigger).
    /// Safe with a placeholder capsule (no Animator / no controller).
    /// </summary>
    public sealed class PlayerAnimatorBridge : MonoBehaviour
    {
        private static readonly int SpeedHash = Animator.StringToHash("Speed");
        private static readonly int GroundedHash = Animator.StringToHash("Grounded");
        private static readonly int JumpHash = Animator.StringToHash("Jump");
        private static readonly int DrivingHash = Animator.StringToHash("Driving");

        [SerializeField] private PlayerController player;
        [SerializeField] private Animator animator;
        [Tooltip("Damping for the Speed parameter so the blend tree does not pop.")]
        [SerializeField, Range(0f, 0.5f)] private float speedDampTime = 0.1f;

        private bool HasAnimator => animator != null && animator.runtimeAnimatorController != null;

        private void OnEnable()
        {
            if (player != null) player.Jumped += OnJumped;
        }

        private void OnDisable()
        {
            if (player != null) player.Jumped -= OnJumped;
        }

        private void Update()
        {
            if (player == null || !HasAnimator) return;
            animator.SetFloat(SpeedHash, player.PlanarSpeed, speedDampTime, Time.deltaTime);
            animator.SetBool(GroundedHash, player.IsGrounded);
        }

        private void OnJumped()
        {
            if (HasAnimator) animator.SetTrigger(JumpHash);
        }

        public void SetAnimator(Animator newAnimator) => animator = newAnimator;

        /// <summary>Seated driving pose (the courier stays visible behind the wheel).</summary>
        public void SetDriving(bool driving)
        {
            if (!HasAnimator) return;
            animator.SetBool(DrivingHash, driving);
            if (driving) animator.SetFloat(SpeedHash, 0f);
        }
    }
}
