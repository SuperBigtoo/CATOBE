using UnityEngine;

namespace Assets.Scripts.Systems.Input
{
    [CreateAssetMenu(fileName = "InputReaderSO", menuName = "Scriptable Objects/Input Reader")]
    public class GameInputReaderSO : ScriptableObject
    {
        private GameInputSystem _gameInput;

        // Expose the handlers so other scripts can subscribe to their events
        public PlayerInputHandler PlayerInput { get; private set; }
        public DebugInputHandler DebugInput { get; private set; }

        void OnEnable() { Initialize(); }

        void OnDisable() { DisableAllInput(); }

        private void Initialize()
        {
            if (_gameInput == null)
            {
                _gameInput = new GameInputSystem();

                // Initialize the sub-modules
                PlayerInput = new PlayerInputHandler();
                DebugInput = new DebugInputHandler();

                // Bind the maps to their respective handlers
                _gameInput.PlayerController.SetCallbacks(PlayerInput);
                _gameInput.DebugController.SetCallbacks(DebugInput);
            }
        }

        // --- Manager Functions to toggle states --- call this when a new scene loads to ensure input is re-enabled or disable.

        public void EnablePlayerInput()
        {
            _gameInput.PlayerController.Enable();
        }

        public void DisablePlayerInput()
        {
            _gameInput.PlayerController.Disable();
        }

        public void EnableDebugInput()
        {
            _gameInput.DebugController.Enable();
        }

        public void DisableDebugInput()
        {
            _gameInput.DebugController.Disable();
        }

        public void DisableAllInput()
        {
            _gameInput?.Disable();
        }
    }
}