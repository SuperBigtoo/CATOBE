using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;

namespace Assets.Scripts.Systems
{
    [CreateAssetMenu(fileName = "GameInputSystemSO", menuName = "Scriptable Objects/GameInputSystemSO")]
    public class GameInputSystemSO : ScriptableObject, GameInput.IPlaySceneActions
    {
        public event UnityAction<Vector2> OnMoveEvent;
        public event UnityAction OnAttackEvent;

        private GameInput _gameInput;

        private void OnEnable()
        {     
            if (_gameInput == null)
            {
                _gameInput = new GameInput();
                _gameInput.PlayScene.SetCallbacks(this);
            }

            _gameInput.Enable();
        }

        private void OnDisable()
        {
            _gameInput.Disable();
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

        #endregion
    }
}