using System;
using BelowTheCity.AI;
using BelowTheCity.Audio;
using BelowTheCity.Core;
using BelowTheCity.Input;
using BelowTheCity.Interaction;
using BelowTheCity.Interfaces;
using BelowTheCity.Player;
using UnityEngine;

namespace BelowTheCity.Combat
{
    /// <summary>
    /// PART 8: the courier's pistol. Right mouse / LT = aim over the shoulder (body turns with the camera),
    /// left mouse / RT = fire (also from the hip), R / B = reload.
    /// Shots go where the crosshair points: a camera ray finds the target point, then a ray from the muzzle
    /// checks what is really hit (no shooting through the corner you hide behind).
    /// </summary>
    public sealed class PlayerWeapon : MonoBehaviour
    {
        [SerializeField] private WeaponDefinition weapon;
        [SerializeField] private PlayerInputReader input;
        [SerializeField] private PlayerController controller;
        [SerializeField] private PlayerInteractor interactor;
        [SerializeField] private ArmAim arms;
        [SerializeField] private Transform muzzle;
        [SerializeField] private BelowTheCity.CameraSystem.CameraZoom cameraZoom;
        [SerializeField] private LayerMask hitMask = ~0;
        [Tooltip("Seconds the gun stays raised after a hip shot.")]
        [SerializeField, Min(0f)] private float raisedAfterShot = 1.2f;

        [Header("PART 10: second weapon (rifle from supply crates)")]
        [SerializeField] private WeaponDefinition secondary;
        [SerializeField] private Transform primaryGun;
        [SerializeField] private Transform secondaryGun;
        [SerializeField] private Transform secondaryMuzzle;
        [SerializeField] private bool secondaryUnlocked;

        [Header("Third weapon: sniper rifle (key 3), owned from the start")]
        [Tooltip("One-shot weapon: damage above every enemy's health. Slow to fire, few rounds.")]
        [SerializeField] private WeaponDefinition tertiary;
        [SerializeField] private Transform tertiaryGun;
        [SerializeField] private Transform tertiaryMuzzle;

        [Header("Keys 4-5: shotgun and SMG, owned from the start")]
        [SerializeField] private WeaponDefinition[] extraWeapons;
        [SerializeField] private Transform[] extraGuns;
        [SerializeField] private Transform[] extraMuzzles;

        private WeaponDefinition primary;
        private Transform primaryMuzzle;
        private int slot;
        public const int MaxSlots = 5;
        private const int SlotCount = MaxSlots;
        private readonly int[] slotMag = new int[SlotCount], slotReserve = new int[SlotCount];

        /// <summary>Permanent damage bonus from legendary crates ("altın mermi").</summary>
        public float DamageBonus { get; private set; } = 1f;
        public bool HasSecondary => secondary != null && secondaryUnlocked;
        public bool HasTertiary => tertiary != null;
        /// <summary>Slot 0 pistol, 1 rifle, 2 sniper, 3 shotgun, 4 SMG.</summary>
        public bool Owns(int s) => s == 0 || (s == 1 && HasSecondary) || (s == 2 && HasTertiary) || (s >= 3 && DefOf(s) != null);
        public WeaponDefinition DefOf(int s) => s == 0 ? (primary != null ? primary : weapon) : s == 1 ? secondary : s == 2 ? tertiary : Extra(extraWeapons, s);
        private Transform GunOf(int s) => s == 0 ? primaryGun : s == 1 ? secondaryGun : s == 2 ? tertiaryGun : Extra(extraGuns, s);
        private Transform MuzzleOf(int s) => s == 0 ? primaryMuzzle : s == 1 ? secondaryMuzzle : s == 2 ? tertiaryMuzzle : Extra(extraMuzzles, s);
        private static T Extra<T>(T[] list, int s) where T : class => list != null && s - 3 >= 0 && s - 3 < list.Length ? list[s - 3] : null;
        public int Slot => slot;
        public event Action WeaponChanged;

        private Camera cam;
        private float nextShot, reloadEnd = -1f, lastShot = -10f;
        private bool heldLastFrame;   // the click that throws a held can must not also fire

        public int Magazine { get; private set; }
        public int Reserve { get; private set; }
        public bool IsReloading => reloadEnd > 0f;
        public bool IsAiming { get; private set; }
        public WeaponDefinition Weapon => weapon;

        /// <summary>Current cone in degrees (aim/hip, x1.5 while running) - also drives the crosshair gap.</summary>
        public float CurrentSpread
        {
            get
            {
                if (weapon == null) return 0f;
                float s = input != null && input.AimHeld ? weapon.aimSpread : weapon.hipSpread;
                if (controller != null && controller.PlanarSpeed > 3f) s *= 1.5f;
                return s;
            }
        }

        public event Action<int, int> AmmoChanged;
        /// <summary>(killed, headshot)</summary>
        public event Action<bool, bool> HitConfirmed;
        public event Action Fired;

        private void Awake()
        {
            primary = weapon;
            primaryMuzzle = muzzle;
            if (weapon != null) { Magazine = weapon.magazine; Reserve = weapon.startReserve; }
            if (secondary != null) { slotMag[1] = secondary.magazine; slotReserve[1] = secondary.startReserve; }
            if (tertiary != null) { slotMag[2] = tertiary.magazine; slotReserve[2] = tertiary.startReserve; }
            for (int s = 3; s < SlotCount; s++)
            {
                var def = DefOf(s);
                if (def != null) { slotMag[s] = def.magazine; slotReserve[s] = def.startReserve; }
                var g = GunOf(s);
                if (g != null) g.gameObject.SetActive(false);
            }
            if (secondaryGun != null) secondaryGun.gameObject.SetActive(false);
            if (tertiaryGun != null) tertiaryGun.gameObject.SetActive(false);
        }

        public void UnlockSecondary()
        {
            if (secondary == null) return;
            bool first = !secondaryUnlocked;
            secondaryUnlocked = true;
            if (!first) { AddAmmoTo(1, secondary.magazine * 2); return; }
            SelectSlot(1);
        }

        public void AddDamageBonus(float k) => DamageBonus = Mathf.Min(2f, DamageBonus + k);

        public void SelectSlot(int s)
        {
            if (s == slot || s < 0 || s >= SlotCount || !Owns(s)) return;
            slotMag[slot] = Magazine; slotReserve[slot] = Reserve;
            slot = s;
            weapon = DefOf(s);
            muzzle = MuzzleOf(s);
            Magazine = slotMag[s]; Reserve = slotReserve[s];
            reloadEnd = -1f;
            var show = GunOf(s);
            for (int i = 0; i < SlotCount; i++)
            {
                var hide = GunOf(i);
                if (i != s && hide != null) hide.gameObject.SetActive(false);
            }
            if (arms != null && show != null) arms.SetGun(show);
            Sfx.Play2D(SoundId.Reload, 0.5f);
            AmmoChanged?.Invoke(Magazine, Reserve);
            WeaponChanged?.Invoke();
        }

        private void AddAmmoTo(int s, int amount)
        {
            if (s == slot) { AddAmmo(amount); return; }
            var def = DefOf(s);
            if (def == null) return;
            slotReserve[s] = Mathf.Clamp(slotReserve[s] + amount, 0, def.maxReserve);
        }

        /// <summary>Crates: ammo for every owned weapon.</summary>
        public void AddAmmoAll(int amount)
        {
            AddAmmo(amount);
            for (int s = 0; s < SlotCount; s++)
                if (s != slot && Owns(s)) AddAmmoTo(s, s == 2 ? Mathf.Max(1, amount / 6) : s == 3 ? Mathf.Max(2, amount / 4) : amount);   // sniper/shotgun: fewer shells
        }

        private void OnEnable()
        {
            if (input == null) return;
            input.FirePressed += OnFirePressed;
            input.ReloadPressed += StartReload;
            input.DriveFirePressed += OnDriveFirePressed;
            input.Weapon1Pressed += SelectPrimary;
            input.Weapon2Pressed += SelectSecondary;
            input.Weapon3Pressed += SelectTertiary;
            input.Weapon4Pressed += SelectFourth;
            input.Weapon5Pressed += SelectFifth;
            input.NextWeaponPressed += NextWeapon;
        }

        private void SelectPrimary() => SelectSlot(0);
        private void SelectSecondary()
        {
            if (!HasSecondary) { GameNotifications.Toast("Tüfek yok — erzak sandığından çıkar ya da K ile dükkândan al."); return; }
            SelectSlot(1);
        }
        private void SelectTertiary() => SelectSlot(2);
        private void SelectFourth() => SelectSlot(3);
        private void SelectFifth() => SelectSlot(4);
        /// <summary>D-pad right: the next weapon you own (pistol -> rifle -> sniper -> shotgun -> SMG -> pistol).</summary>
        private void NextWeapon()
        {
            for (int i = 1; i <= SlotCount; i++)
            {
                int s = (slot + i) % SlotCount;
                if (Owns(s)) { SelectSlot(s); return; }
            }
        }

        private void OnDisable()
        {
            if (input != null)
            {
                input.FirePressed -= OnFirePressed;
                input.ReloadPressed -= StartReload;
                input.DriveFirePressed -= OnDriveFirePressed;
                input.Weapon1Pressed -= SelectPrimary;
                input.Weapon2Pressed -= SelectSecondary;
                input.Weapon3Pressed -= SelectTertiary;
                input.Weapon4Pressed -= SelectFourth;
                input.Weapon5Pressed -= SelectFifth;
                input.NextWeaponPressed -= NextWeapon;
            }
            SetAim(false);
        }

        private void Start()
        {
            if (cameraZoom == null) cameraZoom = FindFirstObjectByType<BelowTheCity.CameraSystem.CameraZoom>();   // lives in the scene's camera rig
            AmmoChanged?.Invoke(Magazine, Reserve);
        }

        private static bool Playing => GameManager.Instance == null || GameManager.Instance.State == GameState.Playing;

        private bool CanUse =>
            weapon != null && !PlayerLocator.IsDriving && (interactor == null || interactor.Held == null) &&
            Playing && (controller == null || controller.enabled);

        /// <summary>PART 9: shooting out of the car window (left click / RB while driving).</summary>
        private bool CanUseDriving => weapon != null && PlayerLocator.IsDriving && Playing;

        public bool DriveByReady => CanUseDriving;

        private static readonly RaycastHit[] RayBuffer = new RaycastHit[16];

        private void Update()
        {
            if (cam == null) cam = Camera.main;
            bool holding = interactor != null && interactor.Held != null;
            bool justThrew = heldLastFrame && !holding;
            heldLastFrame = holding;
            if (justThrew) nextShot = Mathf.Max(nextShot, Time.time + 0.25f);
            if (CanUseDriving)
            {
                UpdateDriveAim();
                FinishReload();
                SpareAmmo();
                if (weapon.automatic && input != null && input.DriveFireHeld) TryFire();
                return;
            }
            if (arms != null) arms.SeatHand = null;
            if (!CanUse) { SetAim(false); return; }

            bool aimHeld = input != null && input.AimHeld;
            SetAim(aimHeld || Time.time - lastShot < raisedAfterShot);

            if (IsAiming && cam != null)
            {
                Vector3 point = CrosshairPoint(out _);
                if (arms != null) arms.AimPoint = point;
                if (controller != null) controller.AimYaw = cam.transform.eulerAngles.y;
            }

            FinishReload();
            SpareAmmo();

            if (weapon.automatic && input != null && input.FireHeld) TryFire();
        }

        // PART 10.4: never stuck at 0/0 - an empty rifle switches to the pistol, an empty pistol slowly finds spare rounds
        private float nextSpare;
        private void SpareAmmo()
        {
            if (weapon == null || Magazine > 0 || Reserve > 0 || IsReloading) return;
            if (slot != 0) { SelectSlot(0); GameNotifications.Toast(weapon.displayName + " boş — tabancaya geçildi."); return; }
            if (Time.time < nextSpare) return;
            nextSpare = Time.time + 4f;
            Reserve = Mathf.Min(weapon.magazine, weapon.maxReserve);
            AmmoChanged?.Invoke(Magazine, Reserve);
            GameNotifications.Toast("Yedek şarjör bulundu (+12)");
        }

        private void FinishReload()
        {
            if (!IsReloading || Time.time < reloadEnd) return;
            (int m, int r) = CombatMath.Reload(Magazine, Reserve, weapon.magazine);
            Magazine = m; Reserve = r;
            reloadEnd = -1f;
            AmmoChanged?.Invoke(Magazine, Reserve);
        }

        private void OnDriveFirePressed()
        {
            if (CanUseDriving) TryFire();
        }

        // ---------------------------------------------------------------- shooting from the driver's seat
        private bool seatRight;

        private void UpdateDriveAim()
        {
            if (controller != null) controller.AimYaw = null;
            if (cameraZoom != null) cameraZoom.Aiming = false;
            IsAiming = cam != null && ((input != null && input.DriveFireHeld) || Time.time - lastShot < 1.6f);
            if (arms == null) return;
            arms.Aiming = IsAiming;
            if (IsAiming) PointFromSeat(CrosshairPoint(out _));
        }

        /// <summary>Picks the window and points the arm at the target. The player root sits on the seat point.</summary>
        private void PointFromSeat(Vector3 target)
        {
            seatRight = DriveBy.UseRightSide(seatRight, transform.InverseTransformPoint(target));
            if (arms == null) return;
            arms.Aiming = true;
            arms.SeatRight = seatRight;
            arms.SeatHand = transform.TransformPoint(seatRight ? DriveBy.RightHand : DriveBy.LeftHand);
            arms.AimPoint = target;
        }

        /// <summary>Where a shot from the car starts: the gun in the driver's window, or the passenger window.</summary>
        private Vector3 SeatMuzzle()
        {
            if (seatRight) return transform.TransformPoint(DriveBy.RightWindow);
            return muzzle != null && arms != null && arms.Weight > 0.9f ? muzzle.position : transform.TransformPoint(DriveBy.LeftHand);
        }

        private void SetAim(bool on)
        {
            IsAiming = on;
            if (arms != null) arms.Aiming = on;
            if (cameraZoom != null) cameraZoom.Aiming = on && input != null && input.AimHeld;
            if (!on && controller != null) controller.AimYaw = null;
        }

        private void OnFirePressed()
        {
            if (!CanUse || heldLastFrame) return;
            TryFire();
        }

        private void TryFire()
        {
            if (Time.time < nextShot || IsReloading) return;
            if (Magazine <= 0)
            {
                nextShot = Time.time + 0.3f;
                Sfx.Play(SoundId.EmptyClick, transform.position, 0.7f);
                StartReload();
                return;
            }
            if (cam == null) return;

            nextShot = Time.time + weapon.fireInterval;
            lastShot = Time.time;
            Magazine--;
            AmmoChanged?.Invoke(Magazine, Reserve);
            bool driving = PlayerLocator.IsDriving;
            if (!driving) SetAim(true);

            Vector3 target = CrosshairPoint(out _);
            if (driving) PointFromSeat(target);
            Vector3 origin = driving ? SeatMuzzle()
                : muzzle != null && arms != null && arms.Weight > 0.5f ? muzzle.position : cam.transform.position;
            Vector3 aimDir = (target - origin).normalized;
            float spread = CurrentSpread;
            if (CrosshairOnEnemy() && weapon.pellets <= 1) spread *= 0.35f;   // PART 10.1: aim assist - the crosshair is on a gunman
            int pellets = Mathf.Max(1, weapon.pellets);
            for (int p = 0; p < pellets; p++)   // shotgun: every pellet is its own ray
            {
                Vector3 dir = CombatMath.Spread(aimDir, spread, UnityEngine.Random.value, UnityEngine.Random.value);
                Vector3 end = origin + dir * weapon.range;
                bool hitSomething = RaycastIgnoringPlayer(origin, dir, weapon.range, out RaycastHit hit);
                if (hitSomething)
                {
                    end = hit.point;
                    ApplyHit(hit, origin);
                }
                if (p < 4)   // a few tracers are enough
                    ShotEffects.Instance.Shot(!driving && muzzle != null ? muzzle.position : origin, end, hitSomething, hitSomething ? hit.normal : Vector3.up, new Color(1f, 0.85f, 0.5f));
            }
            Sfx.Play(SoundId.Gunshot, origin, 1f);
            NoiseSystem.Emit(transform.position, weapon.noiseRadius, NoiseType.Gunshot, gameObject);
            CameraShakeKick();
            Fired?.Invoke();
        }

        private void ApplyHit(RaycastHit hit, Vector3 origin)
        {
            var zone = hit.collider.GetComponent<DamageZone>();
            float mult = zone != null ? zone.Multiplier : 1f;
            float dmg = CombatMath.Falloff(weapon.damage, hit.distance, weapon.range) * mult * DamageBonus;
            var target = hit.collider.GetComponentInParent<IDamageable>();
            if (target != null && !(target is PlayerHealth))
            {
                bool wasAlive = target.IsAlive;
                target.TakeDamage(dmg, hit.point, gameObject);
                HitConfirmed?.Invoke(wasAlive && !target.IsAlive, zone != null && zone.IsHead);
                Sfx.Play2D(SoundId.HitMarker, 0.5f);
            }
            else Sfx.Play(SoundId.BulletImpact, hit.point, 0.6f);
            if (hit.rigidbody != null && !hit.rigidbody.isKinematic)
                hit.rigidbody.AddForceAtPosition((hit.point - origin).normalized * weapon.impactForce, hit.point, ForceMode.Impulse);
            var dmgCar = hit.collider.GetComponentInParent<BelowTheCity.Vehicles.VehicleDamage>();
            if (dmgCar != null) dmgCar.ApplyHit(hit.point, 0.08f);
        }

        /// <summary>World point under the crosshair (screen centre), ignoring the player.</summary>
        public Vector3 CrosshairPoint(out bool hitSomething)
        {
            var ray = cam.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));
            // start the ray at the player's (or the car's) depth so objects between the camera and the courier are ignored
            Vector3 anchor = PlayerLocator.IsDriving ? PlayerLocator.VehicleTransform.position : transform.position;
            float skip = Vector3.Dot(anchor - ray.origin, ray.direction);
            ray.origin += ray.direction * Mathf.Max(0f, skip - 0.3f);
            hitSomething = RaycastIgnoringPlayer(ray.origin, ray.direction, weapon.range, out RaycastHit hit);
            return hitSomething ? hit.point : ray.origin + ray.direction * weapon.range;
        }

        private bool CrosshairOnEnemy()
        {
            if (cam == null) return false;
            var ray = cam.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));
            Vector3 anchor = PlayerLocator.IsDriving ? PlayerLocator.VehicleTransform.position : transform.position;
            ray.origin += ray.direction * Mathf.Max(0f, Vector3.Dot(anchor - ray.origin, ray.direction) - 0.3f);
            if (!RaycastIgnoringPlayer(ray.origin, ray.direction, weapon.range, out var h)) return false;
            var d = h.collider.GetComponentInParent<IDamageable>();
            return d != null && d.IsAlive && !(d is PlayerHealth);
        }

        /// <summary>Raycast that skips the courier and the car they are driving.</summary>
        private bool RaycastIgnoringPlayer(Vector3 origin, Vector3 dir, float range, out RaycastHit best)
        {
            best = default;
            int n = Physics.RaycastNonAlloc(origin, dir, RayBuffer, range, hitMask, QueryTriggerInteraction.Ignore);
            float d = float.MaxValue;
            bool found = false;
            for (int i = 0; i < n; i++)
            {
                if (RayBuffer[i].distance >= d || PlayerLocator.IsPlayerCollider(RayBuffer[i].collider, out _)) continue;
                d = RayBuffer[i].distance;
                best = RayBuffer[i];
                found = true;
            }
            return found;
        }

        private void StartReload()
        {
            if (weapon == null || IsReloading || Magazine >= weapon.magazine || Reserve <= 0) return;
            reloadEnd = Time.time + weapon.reloadTime;
            Sfx.Play(SoundId.Reload, transform.position, 0.8f);
        }

        private void CameraShakeKick() => BelowTheCity.CameraSystem.CameraShake.Shake(transform.position, 0.12f, 5f);

        /// <summary>Ammo pickup. Returns how much was taken.</summary>
        public int AddAmmo(int amount)
        {
            if (weapon == null) return 0;
            int take = Mathf.Clamp(weapon.maxReserve - Reserve, 0, amount);
            Reserve += take;
            AmmoChanged?.Invoke(Magazine, Reserve);
            return take;
        }

        public void Refill()
        {
            if (weapon == null) return;
            Magazine = weapon.magazine;
            Reserve = Mathf.Max(Reserve, weapon.startReserve);
            AmmoChanged?.Invoke(Magazine, Reserve);
        }
    }
}
