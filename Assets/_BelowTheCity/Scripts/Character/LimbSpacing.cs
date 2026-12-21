using BelowTheCity.Core;
using UnityEngine;

namespace BelowTheCity.Character
{
    /// <summary>
    /// Opens the arms and legs a few degrees away from the body after the Animator has posed them.
    /// Mixamo's walk was made for a slim mannequin: on the teacher's wider body the arms rubbed the sides
    /// and the feet came too close. Runs after the Animator, before SeatedPose (940) and ArmAim (950).
    /// Not while driving (SeatedPose owns the body then).
    /// </summary>
    [DefaultExecutionOrder(930)]
    public sealed class LimbSpacing : MonoBehaviour
    {
        [SerializeField] private Animator animator;
        [Tooltip("Degrees the upper arms are opened away from the body.")]
        [SerializeField, Range(0f, 25f)] private float armOutDegrees = 9f;
        [Tooltip("Degrees the upper legs are opened (keeps the feet from crossing).")]
        [SerializeField, Range(0f, 10f)] private float legOutDegrees = 2f;

        private Transform hips, leftArm, rightArm, leftForeArm, rightForeArm, leftLeg, rightLeg, leftKnee, rightKnee;

        private void Awake()
        {
            if (animator == null) animator = GetComponent<Animator>();
            if (animator == null || !animator.isHuman) { enabled = false; return; }
            hips = animator.GetBoneTransform(HumanBodyBones.Hips);
            leftArm = animator.GetBoneTransform(HumanBodyBones.LeftUpperArm);
            rightArm = animator.GetBoneTransform(HumanBodyBones.RightUpperArm);
            leftForeArm = animator.GetBoneTransform(HumanBodyBones.LeftLowerArm);
            rightForeArm = animator.GetBoneTransform(HumanBodyBones.RightLowerArm);
            leftLeg = animator.GetBoneTransform(HumanBodyBones.LeftUpperLeg);
            rightLeg = animator.GetBoneTransform(HumanBodyBones.RightUpperLeg);
            leftKnee = animator.GetBoneTransform(HumanBodyBones.LeftLowerLeg);
            rightKnee = animator.GetBoneTransform(HumanBodyBones.RightLowerLeg);
        }

        private void LateUpdate()
        {
            if (hips == null || PlayerLocator.IsDriving) return;
            Vector3 right = animator.transform.right;
            Open(leftArm, leftForeArm, -right, armOutDegrees);
            Open(rightArm, rightForeArm, right, armOutDegrees);
            Open(leftLeg, leftKnee, -right, legOutDegrees);
            Open(rightLeg, rightKnee, right, legOutDegrees);
        }

        /// <summary>Turns the bone so its child moves <paramref name="degrees"/> towards <paramref name="outward"/>.</summary>
        private static void Open(Transform bone, Transform child, Vector3 outward, float degrees)
        {
            if (bone == null || child == null || degrees <= 0f) return;
            Vector3 dir = child.position - bone.position;
            if (dir.sqrMagnitude < 1e-6f) return;
            Vector3 target = Vector3.RotateTowards(dir, outward, degrees * Mathf.Deg2Rad, 0f);
            bone.rotation = Quaternion.FromToRotation(dir, target) * bone.rotation;
        }
    }
}
