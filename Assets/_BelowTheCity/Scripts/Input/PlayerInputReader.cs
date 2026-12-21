using System;
using BelowTheCity.Core;
using UnityEngine;
using UnityEngine.InputSystem;

namespace BelowTheCity.Input
{
    public enum ControlMode { None, OnFoot, Driving }

    /// <summary>
    /// The only class that talks to the Input System for gameplay. Exposes polled values
    /// and button events; switches action maps between on-foot and driving; disables
    /// gameplay input whenever the game is not in the Playing state.
    /// Actions are looked up ONCE (no per-frame Find calls).
    /// </summary>
    [DefaultExecutionOrder(-50)]
    public sealed class PlayerInputReader : MonoBehaviour
    {
        [SerializeField] private InputActionAsset actions;

        private InputActionMap playerMap, vehicleMap;
        private InputAction move, look, lookKeys, zoom, sprint, jump, interact, enterVehicle, scan, map, phone, throwAction, fire, aim, reload, driveFire;
        private InputAction throttle, steer, handbrake, exitVehicle, vehicleLook, horn, vehicleMapToggle, resetVehicle;
        private ControlMode mode = ControlMode.OnFoot;

        public ControlMode Mode => mode;

        public Vector2 Move => mode == ControlMode.OnFoot ? move.ReadValue<Vector2>() : Vector2.zero;
        public bool SprintHeld => mode == ControlMode.OnFoot && sprint.IsPressed();

        public Vector2 Look
        {
            get
            {
                if (mode == ControlMode.OnFoot) return look.ReadValue<Vector2>();
                if (mode == ControlMode.Driving) return vehicleLook.ReadValue<Vector2>();
                return Vector2.zero;
            }
        }

        /// <summary>True when the current look input comes from a mouse (delta) rather than a stick (rate).</summary>
        public bool LookIsMouse
        {
            get
            {
                var action = mode == ControlMode.Driving ? vehicleLook : look;
                return action != null && action.activeControl != null && action.activeControl.device is Mouse;
            }
        }

        /// <summary>Arrow keys: camera rotation rate (-1..1). Useful with a laptop touchpad.</summary>
        public Vector2 LookKeys => mode == ControlMode.OnFoot ? lookKeys.ReadValue<Vector2>() : Vector2.zero;

        /// <summary>Mouse wheel / two-finger touchpad scroll (raw value).</summary>
        public float Zoom => mode == ControlMode.OnFoot ? zoom.ReadValue<float>() : 0f;

        /// <summary>-1 (S / LT) .. +1 (W / RT)</summary>
        public float Throttle => mode == ControlMode.Driving ? throttle.ReadValue<float>() : 0f;
        /// <summary>-1 (left) .. +1 (right)</summary>
        public float Steer => mode == ControlMode.Driving ? steer.ReadValue<float>() : 0f;
        public bool HandbrakeHeld => mode == ControlMode.Driving && handbrake.IsPressed();

        public event Action JumpPressed;
        public event Action InteractPressed;
        public event Action EnterVehiclePressed;
        public event Action ExitVehiclePressed;
        public event Action ScanPressed;
        public event Action MapPressed;
        public event Action PhonePressed;
        public event Action ThrowPressed;
        /// <summary>PART 8: gunplay.</summary>
        public event Action FirePressed, ReloadPressed;
        public bool FireHeld => fire != null && fire.IsPressed();
        /// <summary>PART 9: shooting out of the car window (Vehicle map).</summary>
        public event Action DriveFirePressed;
        public bool DriveFireHeld => driveFire != null && driveFire.IsPressed();
        public bool AimHeld => aim != null && aim.IsPressed();
        // PART 10: character abilities + weapon slots (optional actions: older assets lack them)
        public event Action DodgePressed, FocusPressed, GrenadePressed, Weapon1Pressed, Weapon2Pressed, Weapon3Pressed, Weapon4Pressed, Weapon5Pressed, WeaponMenuPressed, NextWeaponPressed, CrouchPressed, PunchPressed, CycleLookPressed, ShopPressed;
        private readonly System.Collections.Generic.List<(InputAction action, Action<InputAction.CallbackContext> handler)> extra =
            new System.Collections.Generic.List<(InputAction, Action<InputAction.CallbackContext>)>();

        private void BindExtra(string name, Action raise)
        {
            var a = playerMap.FindAction(name, false);
            if (a != null) extra.Add((a, _ => raise()));
        }

        public event Action HornPressed;
        public event Action ResetVehiclePressed;   // PART 6: R / D-pad down puts a flipped car back on its wheels

        private void Awake()
        {
            if (actions == null)
            {
                Debug.LogError("[BTC] PlayerInputReader has no InputActionAsset.", this);
                enabled = false;
                return;
            }

            playerMap = actions.FindActionMap("Player", true);
            vehicleMap = actions.FindActionMap("Vehicle", true);

            move = playerMap.FindAction("Move", true);
            look = playerMap.FindAction("Look", true);
            sprint = playerMap.FindAction("Sprint", true);
            jump = playerMap.FindAction("Jump", true);
            interact = playerMap.FindAction("Interact", true);
            enterVehicle = playerMap.FindAction("EnterVehicle", true);
            lookKeys = playerMap.FindAction("LookKeys", true);
            zoom = playerMap.FindAction("Zoom", true);
            scan = playerMap.FindAction("Scan", true);
            map = playerMap.FindAction("Map", true);
            phone = playerMap.FindAction("Phone", true);
            throwAction = playerMap.FindAction("Throw", true);
            fire = playerMap.FindAction("Fire", false);
            aim = playerMap.FindAction("Aim", false);
            reload = playerMap.FindAction("Reload", false);

            throttle = vehicleMap.FindAction("Throttle", true);
            steer = vehicleMap.FindAction("Steer", true);
            handbrake = vehicleMap.FindAction("Handbrake", true);
            exitVehicle = vehicleMap.FindAction("ExitVehicle", true);
            vehicleLook = vehicleMap.FindAction("Look", true);
            horn = vehicleMap.FindAction("Horn", true);
            vehicleMapToggle = vehicleMap.FindAction("Map", true);
            resetVehicle = vehicleMap.FindAction("ResetVehicle", false);
            driveFire = vehicleMap.FindAction("Shoot", false);   // PART 9   // optional: older action assets lack it
            BindExtra("Dodge", () => DodgePressed?.Invoke());
            BindExtra("Focus", () => FocusPressed?.Invoke());
            BindExtra("Grenade", () => GrenadePressed?.Invoke());
            BindExtra("Weapon1", () => Weapon1Pressed?.Invoke());
            BindExtra("Weapon2", () => Weapon2Pressed?.Invoke());
            BindExtra("Weapon3", () => Weapon3Pressed?.Invoke());
            BindExtra("Weapon4", () => Weapon4Pressed?.Invoke());
            BindExtra("Weapon5", () => Weapon5Pressed?.Invoke());
            BindExtra("WeaponMenu", () => WeaponMenuPressed?.Invoke());
            BindExtra("Crouch", () => CrouchPressed?.Invoke());
            BindExtra("Punch", () => PunchPressed?.Invoke());
            BindExtra("CycleLook", () => CycleLookPressed?.Invoke());
            BindExtra("Shop", () => ShopPressed?.Invoke());
            BindExtra("NextWeapon", () => NextWeaponPressed?.Invoke());
        }

        private void OnEnable()
        {
            jump.performed += OnJump;
            interact.performed += OnInteract;
            enterVehicle.performed += OnEnterVehicle;
            exitVehicle.performed += OnExitVehicle;
            scan.performed += OnScan;
            map.performed += OnMap;
            vehicleMapToggle.performed += OnMap;
            phone.performed += OnPhone;
            throwAction.performed += OnThrow;
            if (fire != null) fire.performed += OnFire;
            if (driveFire != null) driveFire.performed += OnDriveFire;
            if (reload != null) reload.performed += OnReload;
            horn.performed += OnHorn;
            if (resetVehicle != null) resetVehicle.performed += OnResetVehicle;
            foreach (var (action, handler) in extra) action.performed += handler;
            if (GameManager.Instance != null) GameManager.Instance.StateChanged += OnGameStateChanged;
            ApplyMaps();
        }

        private void OnDisable()
        {
            jump.performed -= OnJump;
            interact.performed -= OnInteract;
            enterVehicle.performed -= OnEnterVehicle;
            exitVehicle.performed -= OnExitVehicle;
            scan.performed -= OnScan;
            map.performed -= OnMap;
            vehicleMapToggle.performed -= OnMap;
            phone.performed -= OnPhone;
            throwAction.performed -= OnThrow;
            if (fire != null) fire.performed -= OnFire;
            if (driveFire != null) driveFire.performed -= OnDriveFire;
            if (reload != null) reload.performed -= OnReload;
            horn.performed -= OnHorn;
            if (resetVehicle != null) resetVehicle.performed -= OnResetVehicle;
            foreach (var (action, handler) in extra) action.performed -= handler;
            if (GameManager.Instance != null) GameManager.Instance.StateChanged -= OnGameStateChanged;
            playerMap.Disable();
            vehicleMap.Disable();
        }

        public void SetMode(ControlMode newMode)
        {
            mode = newMode;
            ApplyMaps();
        }

        private void OnGameStateChanged(GameState previous, GameState next) => ApplyMaps();

        private void ApplyMaps()
        {
            bool playing = GameManager.Instance == null || GameManager.Instance.State == GameState.Playing;

            if (playing && mode == ControlMode.OnFoot) playerMap.Enable(); else playerMap.Disable();
            if (playing && mode == ControlMode.Driving) vehicleMap.Enable(); else vehicleMap.Disable();
        }

        private void OnJump(InputAction.CallbackContext _) => JumpPressed?.Invoke();
        private void OnInteract(InputAction.CallbackContext _) => InteractPressed?.Invoke();
        private void OnEnterVehicle(InputAction.CallbackContext _) => EnterVehiclePressed?.Invoke();
        private void OnExitVehicle(InputAction.CallbackContext _) => ExitVehiclePressed?.Invoke();
        private void OnScan(InputAction.CallbackContext _) => ScanPressed?.Invoke();
        private void OnMap(InputAction.CallbackContext _) => MapPressed?.Invoke();
        private void OnPhone(InputAction.CallbackContext _) => PhonePressed?.Invoke();
        private void OnThrow(InputAction.CallbackContext _) => ThrowPressed?.Invoke();
        private void OnFire(InputAction.CallbackContext _) => FirePressed?.Invoke();
        private void OnDriveFire(InputAction.CallbackContext _) => DriveFirePressed?.Invoke();
        private void OnReload(InputAction.CallbackContext _) => ReloadPressed?.Invoke();
        private void OnHorn(InputAction.CallbackContext _) => HornPressed?.Invoke();
        private void OnResetVehicle(InputAction.CallbackContext _) => ResetVehiclePressed?.Invoke();
    }
}
