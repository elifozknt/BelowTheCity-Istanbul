using BelowTheCity.Combat;
using BelowTheCity.Core;
using UnityEngine;

namespace BelowTheCity.Character
{
    /// <summary>
    /// Sits a Humanoid character behind the wheel without a driving clip: pelvis on the seat, back leaning,
    /// knees bent, hands on the wheel. Everything is measured from the seat point, so the head stays under the roof.
    /// </summary>
    [DefaultExecutionOrder(940)]   // after the Animator, before ArmAim (950)
    public sealed class SeatedPose : MonoBehaviour
    {
        [SerializeField] private Animator animator;
        [Tooltip("The player root. While driving it sits exactly on the car's seat point.")]
        [SerializeField] private Transform seat;
        [SerializeField] private ArmAim arms;
        [SerializeField] private Vector3 pelvis = new Vector3(0f, 0.08f, 0.04f);
        [SerializeField, Range(0f, 40f)] private float recline = 22f;
        [SerializeField] private Vector3 foot = new Vector3(0.1f, 0.05f, 0.68f);
        [SerializeField] private Vector3 rideFoot = new Vector3(0.72f, -0.42f, 0.15f);
        [SerializeField] private Vector3 rideHand = new Vector3(0.2f, 0.27f, 0.54f);
        [SerializeField] private Vector3 hand = new Vector3(0.15f, 0.46f, 0.29f);

        private static readonly HumanBodyBones[] Posed =
        {
            HumanBodyBones.Spine, HumanBodyBones.Chest, HumanBodyBones.UpperChest, HumanBodyBones.Neck,
            HumanBodyBones.LeftShoulder, HumanBodyBones.LeftUpperArm, HumanBodyBones.LeftLowerArm, HumanBodyBones.LeftHand,
            HumanBodyBones.RightShoulder, HumanBodyBones.RightUpperArm, HumanBodyBones.RightLowerArm, HumanBodyBones.RightHand,
            HumanBodyBones.LeftUpperLeg, HumanBodyBones.LeftLowerLeg, HumanBodyBones.LeftFoot,
            HumanBodyBones.RightUpperLeg, HumanBodyBones.RightLowerLeg, HumanBodyBones.RightFoot
        };

        private readonly Transform[] bones = new Transform[Posed.Length];
        private readonly Quaternion[] rest = new Quaternion[Posed.Length];
        private Transform hips, head;
        private Quaternion hipsRest, headRest;
        private bool ready;
        private float lookYaw;

        private void Awake()
        {
            if (animator == null || seat == null || !animator.isHuman) return;
            // The Animator has not run yet: the skeleton is still in the model's own standing pose.
            for (int i = 0; i < Posed.Length; i++)
            {
                bones[i] = animator.GetBoneTransform(Posed[i]);
                if (bones[i] != null) rest[i] = bones[i].localRotation;
            }
            hips = animator.GetBoneTransform(HumanBodyBones.Hips);
            head = animator.GetBoneTransform(HumanBodyBones.Head);
            if (hips == null || head == null) return;
            var back = Quaternion.Inverse(seat.rotation);
            hipsRest = back * hips.rotation;
            headRest = back * head.rotation;
            ready = true;
        }

        private void LateUpdate()
        {
            if (!ready || !PlayerLocator.IsDriving) return;

            for (int i = 0; i < bones.Length; i++) if (bones[i] != null) bones[i].localRotation = rest[i];
            // PART 16: on the dragon the legs hang down on both sides and the body leans forward to the handles
            bool riding = PlayerLocator.Vehicle is BelowTheCity.Story.DragonMount;
            Vector3 footAt = riding ? rideFoot : foot, handAt = riding ? rideHand : hand;
            hips.SetPositionAndRotation(seat.TransformPoint(pelvis), seat.rotation * Quaternion.Euler(riding ? 14f : -recline, 0f, 0f) * hipsRest);

            for (int side = -1; side <= 1; side += 2)
            {
                bool left = side < 0;
                Limb(left ? HumanBodyBones.LeftUpperLeg : HumanBodyBones.RightUpperLeg, left ? HumanBodyBones.LeftLowerLeg : HumanBodyBones.RightLowerLeg,
                    left ? HumanBodyBones.LeftFoot : HumanBodyBones.RightFoot, Mirror(footAt, side), seat.up);
                Limb(left ? HumanBodyBones.LeftUpperArm : HumanBodyBones.RightUpperArm, left ? HumanBodyBones.LeftLowerArm : HumanBodyBones.RightLowerArm,
                    left ? HumanBodyBones.LeftHand : HumanBodyBones.RightHand, Mirror(handAt, side), -seat.up + seat.right * (side * 0.5f));
            }

            // look at the road, or at the target while shooting
            float want = 0f;
            if (arms != null && arms.Aiming)
            {
                Vector3 to = seat.InverseTransformPoint(arms.AimPoint);
                want = Mathf.Clamp(Mathf.Atan2(to.x, to.z) * Mathf.Rad2Deg, -70f, 70f);
            }
            lookYaw = Mathf.MoveTowards(lookYaw, want, 360f * Time.deltaTime);
            head.rotation = seat.rotation * Quaternion.Euler(0f, lookYaw, 0f) * headRest;
        }

        private static Vector3 Mirror(Vector3 v, int side) => new Vector3(v.x * side, v.y, v.z);

        private void Limb(HumanBodyBones upper, HumanBodyBones lower, HumanBodyBones end, Vector3 seatPoint, Vector3 hint)
        {
            var u = animator.GetBoneTransform(upper);
            var l = animator.GetBoneTransform(lower);
            var e = animator.GetBoneTransform(end);
            if (u != null && l != null && e != null) ArmAim.SolveLimb(u, l, e, seat.TransformPoint(seatPoint), hint, 1f);
        }
    }
}
