using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;

namespace Assets.Scripts.Systems.Input
{
    public class PlayerInputHandler : GameInputSystem.IPlayerControllerActions
    {
        public event UnityAction<Vector2> OnMoveEvent;
        public event UnityAction OnAttackEvent;
        public event UnityAction OnTargetSelectEvent;

        public void OnMove(InputAction.CallbackContext context)
        {
            OnMoveEvent?.Invoke(context.ReadValue<Vector2>());
        }

        public void OnAttack(InputAction.CallbackContext context)
        {
            if (context.started) OnAttackEvent?.Invoke();
        }

        public void OnTargetSelect(InputAction.CallbackContext context)
        {
            if (context.started) OnTargetSelectEvent?.Invoke();
        }
    }

    public class DebugInputHandler : GameInputSystem.IDebugControllerActions
    {
        public event UnityAction OnTestMobSpawnEvent;
        public event UnityAction OnTestItemSpawnEvent;

        public void OnTest_MobSpawn(InputAction.CallbackContext context)
        {
            if (context.started) OnTestMobSpawnEvent?.Invoke();
        }

        public void OnTest_ItemSpawn(InputAction.CallbackContext context)
        {
            if (context.started) OnTestItemSpawnEvent?.Invoke();
        }
    }
}
