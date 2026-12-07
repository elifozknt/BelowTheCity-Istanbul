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
        private InputAction move, look, sprint, jump, interact, enterVehicle;
        private InputAction throttle, steer, handbrake, exitVehicle, vehicleLook;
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

        /// <summary>-1 (S / LT) .. +1 (W / RT)</summary>
        public float Throttle => mode == ControlMode.Driving ? throttle.ReadValue<float>() : 0f;
        /// <summary>-1 (left) .. +1 (right)</summary>
        public float Steer => mode == ControlMode.Driving ? steer.ReadValue<float>() : 0f;
        public bool HandbrakeHeld => mode == ControlMode.Driving && handbrake.IsPressed();

        public event Action JumpPressed;
        public event Action InteractPressed;
        public event Action EnterVehiclePressed;
        public event Action ExitVehiclePressed;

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

            throttle = vehicleMap.FindAction("Throttle", true);
            steer = vehicleMap.FindAction("Steer", true);
            handbrake = vehicleMap.FindAction("Handbrake", true);
            exitVehicle = vehicleMap.FindAction("ExitVehicle", true);
            vehicleLook = vehicleMap.FindAction("Look", true);
        }

        private void OnEnable()
        {
            jump.performed += OnJump;
            interact.performed += OnInteract;
            enterVehicle.performed += OnEnterVehicle;
            exitVehicle.performed += OnExitVehicle;
            if (GameManager.Instance != null) GameManager.Instance.StateChanged += OnGameStateChanged;
            ApplyMaps();
        }

        private void OnDisable()
        {
            jump.performed -= OnJump;
            interact.performed -= OnInteract;
            enterVehicle.performed -= OnEnterVehicle;
            exitVehicle.performed -= OnExitVehicle;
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
    }
}
