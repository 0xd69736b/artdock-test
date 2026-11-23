using System;
using UnityEngine;
using UnityEngine.InputSystem;
using Zenject;

namespace Core.Player.Input
{
    public class PlayerInputSystem : IPlayerInput, IInitializable, IDisposable
    {
        private readonly InputActionAsset asset;
        private InputAction move, look, jump, sprint, pause, spawnItem, interact, throwInput, delete, changeColor;
        private bool gameplayEnabled;

        public Vector2 Move => gameplayEnabled ? move.ReadValue<Vector2>() : Vector2.zero;
        public Vector2 LookDelta => gameplayEnabled ? look.ReadValue<Vector2>() : Vector2.zero;
        public bool JumpPressed => gameplayEnabled && jump.WasPressedThisFrame();
        public bool SprintHeld => gameplayEnabled && sprint.IsPressed();
        public bool PausePressed => pause.WasPressedThisFrame();
        public bool SpawnItemPressed => gameplayEnabled && spawnItem.WasPressedThisFrame();
        public bool InteractPressed => gameplayEnabled && interact.WasPressedThisFrame();
        public bool ThrowPressed => gameplayEnabled && throwInput.WasPressedThisFrame();
        public bool DeletePressed => gameplayEnabled && delete.WasPressedThisFrame();
        public bool ChangeColorPressed => gameplayEnabled && changeColor.WasPressedThisFrame();

        // Own copy of asset, enable/disable wouldn't affect on it
        public PlayerInputSystem(InputActionAsset asset)
        {
            this.asset = GameObject.Instantiate(asset);
        }

        public void Initialize()
        {
            InputActionMap map = asset.FindActionMap("Player", throwIfNotFound: true);
            move = map.FindAction("Move", true);
            look = map.FindAction("Look", true);
            jump = map.FindAction("Jump", true);
            sprint = map.FindAction("Sprint", true);
            pause = map.FindAction("Pause", true);
            spawnItem = map.FindAction("SpawnItem", true);
            interact = map.FindAction("Interact", true);
            throwInput = map.FindAction("Throw", true);
            delete = map.FindAction("Delete", true);
            changeColor = map.FindAction("ChangeColor", true);
            map.Enable();
        }

        public void Dispose()
        {
            if (asset == null) 
                return;
            asset.Disable();
            GameObject.Destroy(asset);
        }

        public bool GameplayEnabled
        {
            get => gameplayEnabled;
            set
            {
                gameplayEnabled = value;
                Cursor.lockState = value ? CursorLockMode.Locked : CursorLockMode.None;
                Cursor.visible = !value;
            }
        }

        
    }
}
