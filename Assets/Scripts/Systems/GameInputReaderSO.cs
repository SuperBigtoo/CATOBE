using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;

namespace Assets.Scripts.Systems
{
    [CreateAssetMenu(fileName = "InputReaderSO", menuName = "Scriptable Objects/Input Reader")]
    public class GameInputReaderSO : ScriptableObject, GameInputSystem.IPlaySceneActions
    {
        public event UnityAction<Vector2> OnMoveEvent;
        public event UnityAction OnAttackEvent;
        public event UnityAction OntargetSelectEvent;

        private GameInputSystem _gameInput;

        void OnEnable()
        {
            Initialize();
        }

        void OnDisable()
        {
            DisableInput();
        }

        /// <summary>
        /// Call this method when a new scene loads to ensure input is re-enabled.
        /// </summary>
        public void EnableInput()
        {
            Initialize();
        }

        public void DisableInput()
        {
            _gameInput?.Disable();
        }

        private void Initialize()
        {
            if (_gameInput == null)
            {
                _gameInput = new GameInputSystem();
                _gameInput.PlayScene.SetCallbacks(this);
            }

            _gameInput.Enable();
        }

        #region PlayScene Input Action Callbacks
        public void OnMove(InputAction.CallbackContext context)
        {
            OnMoveEvent?.Invoke(context.ReadValue<Vector2>());
        }

        public void OnAttack(InputAction.CallbackContext context)
        {
            if (context.started)
            {
                OnAttackEvent?.Invoke();
            }
        }

        public void OnTargetSelect(InputAction.CallbackContext context)
        {
            if (context.started)
            {
                OntargetSelectEvent?.Invoke();
            }
        }
        #endregion
    }
}