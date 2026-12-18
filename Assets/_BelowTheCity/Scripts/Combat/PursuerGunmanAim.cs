using BelowTheCity.Core;
using UnityEngine;

namespace BelowTheCity.Combat
{
    /// <summary>PART 9: keeps the sunroof gunman's rifle on the courier; he drops into the car when it is wrecked.</summary>
    [RequireComponent(typeof(PursuerCar))]
    public sealed class PursuerGunmanAim : MonoBehaviour
    {
        [SerializeField] private ArmAim arms;
        private PursuerCar car;

        public void Configure(ArmAim a) => arms = a;

        private void Awake() => car = GetComponent<PursuerCar>();

        private void LateUpdate()
        {
            if (arms == null) return;
            bool wrecked = car != null && car.IsWrecked;
            if (arms.gameObject.activeSelf == wrecked) arms.gameObject.SetActive(!wrecked);
            if (wrecked || !PlayerLocator.Exists || !car.Engaged) { arms.Aiming = false; return; }
            arms.Aiming = true;
            arms.AimPoint = (PlayerLocator.IsDriving ? PlayerLocator.VehicleTransform.position + Vector3.up * 0.9f
                                                     : PlayerLocator.Position + Vector3.up * 1.2f);
        }
    }
}
