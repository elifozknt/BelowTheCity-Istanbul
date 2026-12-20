using UnityEngine;

namespace BelowTheCity.Combat
{
    /// <summary>
    /// PART 8: procedural two-handed pistol aim on top of any animation (Rocketbox Generic rig or a Humanoid):
    /// bends the spine towards the target pitch, puts the right hand on the aim line with two-bone IK,
    /// brings the left hand to the grip, and keeps the gun pointing at the target.
    /// Weight 0 = the animation alone (gun holstered).
    /// </summary>
    [DefaultExecutionOrder(950)]   // after RootBonePin (900) so the pinned skeleton is final
    public sealed class ArmAim : MonoBehaviour
    {
        [SerializeField] private Transform spine;
        [SerializeField] private Transform rightUpper, rightLower, rightHand;
        [SerializeField] private Transform leftUpper, leftLower, leftHand;
        [SerializeField] private Transform gun;
        [Tooltip("Gun position relative to the right hand (in the gun's own aim space).")]
        [SerializeField] private Vector3 gripOffset = new Vector3(0f, 0.03f, 0.06f);
        [SerializeField, Range(0f, 1f)] private float reach = 0.92f;
        [SerializeField, Min(0.1f)] private float blendSpeed = 9f;
        [SerializeField] private Transform holster;

        private float weight;
        public Vector3 AimPoint { get; set; }
        public bool Aiming { get; set; }
        /// <summary>One-handed aim from a car seat: where the gun hand goes (world). Null = normal two-handed aim.</summary>
        public Vector3? SeatHand { get; set; }
        public bool SeatRight { get; set; }
        public Transform Gun => gun;

        /// <summary>PART 10: weapon switch - the previous gun is hidden, the new one follows the hand.</summary>
        public void SetGun(Transform g)
        {
            if (gun == g) return;
            if (gun != null) gun.gameObject.SetActive(false);
            gun = g;
        }
        public float Weight => weight;

        public void Configure(Transform spineBone, Transform ru, Transform rl, Transform rh, Transform lu, Transform ll, Transform lh, Transform gunTransform)
        {
            spine = spineBone; rightUpper = ru; rightLower = rl; rightHand = rh; leftUpper = lu; leftLower = ll; leftHand = lh; gun = gunTransform;
        }

        private void LateUpdate()
        {
            weight = Mathf.MoveTowards(weight, Aiming ? 1f : 0f, blendSpeed * Time.deltaTime);
            if (rightUpper == null || rightLower == null || rightHand == null) return;

            if (weight <= 0.001f)
            {
                if (gun != null)
                {
                    if (holster != null) gun.SetPositionAndRotation(holster.position, holster.rotation);
                    else gun.gameObject.SetActive(false);
                }
                return;
            }
            if (gun != null && !gun.gameObject.activeSelf) gun.gameObject.SetActive(true);

            if (SeatHand.HasValue) { AimFromSeat(SeatHand.Value); return; }

            Vector3 shoulder = rightUpper.position;
            Vector3 dir = AimPoint - shoulder;
            if (dir.sqrMagnitude < 0.04f) dir = transform.forward;
            dir.Normalize();

            // 1) spine pitch towards the target (half of it)
            if (spine != null)
            {
                Vector3 flat = Vector3.ProjectOnPlane(dir, Vector3.up);
                float pitch = flat.sqrMagnitude > 1e-4f ? Vector3.SignedAngle(flat.normalized, dir, Vector3.Cross(Vector3.up, flat).normalized) : 0f;
                var right = Vector3.Cross(Vector3.up, flat.sqrMagnitude > 1e-4f ? flat.normalized : transform.forward);
                spine.rotation = Quaternion.Slerp(spine.rotation, Quaternion.AngleAxis(pitch * 0.5f, right) * spine.rotation, weight);
                shoulder = rightUpper.position;
            }

            // 2) right arm: hand on the aim line
            float a = Vector3.Distance(rightUpper.position, rightLower.position);
            float b = Vector3.Distance(rightLower.position, rightHand.position);
            Vector3 target = shoulder + dir * ((a + b) * reach);
            SolveArm(rightUpper, rightLower, rightHand, target, Vector3.down + transform.right * 0.4f - transform.forward * 0.2f);

            // 3) gun follows the hand and looks at the target
            Quaternion gunRot = Quaternion.LookRotation(dir, Vector3.up);
            Vector3 gunPos = rightHand.position + gunRot * gripOffset;
            if (gun != null) gun.SetPositionAndRotation(gunPos, gunRot);

            // 4) left hand supports the grip
            if (leftUpper != null && leftLower != null && leftHand != null)
            {
                Vector3 support = gunPos + gunRot * new Vector3(-0.035f, -0.03f, -0.02f);
                SolveArm(leftUpper, leftLower, leftHand, support, Vector3.down - transform.right * 0.4f - transform.forward * 0.2f);
            }
        }

        private void AimFromSeat(Vector3 handPoint)
        {
            bool right = SeatRight || leftUpper == null || leftLower == null || leftHand == null;
            var hand = right ? rightHand : leftHand;
            SolveArm(right ? rightUpper : leftUpper, right ? rightLower : leftLower, hand, handPoint, Vector3.down);
            Vector3 dir = AimPoint - hand.position;
            if (gun == null || dir.sqrMagnitude < 0.04f) return;
            var rot = Quaternion.LookRotation(dir, Vector3.up);
            gun.SetPositionAndRotation(hand.position + rot * gripOffset, rot);
        }

        private void SolveArm(Transform upper, Transform lower, Transform hand, Vector3 target, Vector3 hint) =>
            SolveLimb(upper, lower, hand, target, hint, weight);

        /// <summary>Two-bone IK for an arm or a leg.</summary>
        public static void SolveLimb(Transform upper, Transform lower, Transform hand, Vector3 target, Vector3 hint, float weight)
        {
            Vector3 s = upper.position;
            float a = Vector3.Distance(s, lower.position), b = Vector3.Distance(lower.position, hand.position);
            Vector3 elbow = CombatMath.Elbow(s, target, a, b, hint);

            var upperGoal = Quaternion.FromToRotation(lower.position - s, elbow - s) * upper.rotation;
            upper.rotation = Quaternion.Slerp(upper.rotation, upperGoal, weight);
            var lowerGoal = Quaternion.FromToRotation(hand.position - lower.position, target - lower.position) * lower.rotation;
            lower.rotation = Quaternion.Slerp(lower.rotation, lowerGoal, weight);
        }
    }
}
