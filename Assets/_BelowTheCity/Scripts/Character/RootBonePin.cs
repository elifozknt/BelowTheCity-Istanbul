using UnityEngine;

namespace BelowTheCity.Character
{
    /// <summary>
    /// Keeps the skeleton's root bone (Rocketbox "Bip01") horizontally in place after the Animator runs.
    /// The Rocketbox locomotion clips carry forward travel in the root bone; movement in this game comes from
    /// the CharacterController, so any travel left in the pose would make the body drift away from the collider.
    /// Height (bobbing, sitting) is kept.
    /// </summary>
    [DefaultExecutionOrder(900)]
    public sealed class RootBonePin : MonoBehaviour
    {
        [SerializeField] private Transform rootBone;
        [Tooltip("Space the pin is measured in (the model root).")]
        [SerializeField] private Transform space;

        private Vector3 rest;
        private bool ready;

        private void Start()
        {
            if (rootBone == null || space == null) return;
            rest = space.InverseTransformPoint(rootBone.position);
            ready = true;
        }

        private void LateUpdate()
        {
            if (!ready) return;
            var p = Pin(space.InverseTransformPoint(rootBone.position), rest);
            rootBone.position = space.TransformPoint(p);
        }

        /// <summary>Pure helper (unit-tested): keep height, restore the horizontal rest position.</summary>
        public static Vector3 Pin(Vector3 current, Vector3 restPosition) => new Vector3(restPosition.x, current.y, restPosition.z);
    }
}
