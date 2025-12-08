using Assets.Scripts.ComponentDatas;
using Unity.Entities;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Assets.Scripts.Systems
{
    public partial class GameInputSystem : SystemBase
    {
        private GameInput _gameInput;
        private GameInput.PlaySceneActions _playSceneInput;

        protected override void OnCreate()
        {
            _gameInput = new GameInput();
            _playSceneInput = _gameInput.PlayScene;
        }

        protected override void OnStartRunning()
        {
            _playSceneInput.Enable();
        }

        protected override void OnUpdate()
        {
            UpdatePlaySceneInput();
        }

        protected override void OnStopRunning()
        {
            _playSceneInput.Disable();
        }

        protected override void OnDestroy()
        {
            _gameInput.Dispose();
        }

        private void UpdatePlaySceneInput()
        {
            UpdatePlayerMoveDirection();
        }

        private void UpdatePlayerMoveDirection()
        {
            var curMoveDir = (float2)_playSceneInput.Move.ReadValue<Vector2>();
            foreach (var direction in SystemAPI.Query<RefRW<PlayerMoveDirection>>())
            {
                direction.ValueRW.Value = curMoveDir;
            }
        }
    }
}
