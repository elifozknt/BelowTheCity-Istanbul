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
        private static readonly int CrouchHash = Animator.StringToHash("Crouch");
        private static readonly int RollHash = Animator.StringToHash("Roll");
        private static readonly int PunchHash = Animator.StringToHash("Punch");
        private bool hasCrouch, hasRoll, hasPunch, checkedParams;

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
            CheckParams();
            if (hasCrouch) animator.SetBool(CrouchHash, player.IsCrouching);
        }

        private void CheckParams()
        {
            if (checkedParams) return;
            checkedParams = true;
            foreach (var p in animator.parameters)
            {
                if (p.nameHash == CrouchHash) hasCrouch = true;
                if (p.nameHash == RollHash) hasRoll = true;
                if (p.nameHash == PunchHash) hasPunch = true;
            }
        }

        /// <summary>Plays the Mixamo roll if the controller has one. False: the dodge leans the body by code instead.</summary>
        public bool PlayRoll()
        {
            if (!HasAnimator) return false;
            CheckParams();
            if (!hasRoll) return false;
            foreach (var c in animator.runtimeAnimatorController.animationClips)
                if (c != null && c.name == "Teacher_roll") { animator.SetTrigger(RollHash); return true; }
            return false;
        }

        /// <summary>Plays the Mixamo punch if the controller has one. False: the punch leans the body by code instead.</summary>
        public bool PlayPunch()
        {
            if (!HasAnimator) return false;
            CheckParams();
            if (!hasPunch) return false;
            foreach (var c in animator.runtimeAnimatorController.animationClips)
                if (c != null && c.name == "Teacher_punch") { animator.SetTrigger(PunchHash); return true; }
            return false;
        }

        private void OnJumped()
        {
            if (HasAnimator) animator.SetTrigger(JumpHash);
        }

        public void SetAnimator(Animator newAnimator) { animator = newAnimator; checkedParams = false; hasCrouch = hasRoll = hasPunch = false; }

        /// <summary>Seated driving pose (the courier stays visible behind the wheel).</summary>
        public void SetDriving(bool driving)
        {
            if (!HasAnimator) return;
            animator.SetBool(DrivingHash, driving);
            if (driving) animator.SetFloat(SpeedHash, 0f);
        }
    }
}
