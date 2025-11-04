using Assets.Scripts.ComponentDatas;
using Unity.Burst;
using Unity.Entities;
using Unity.Mathematics;
using Unity.Physics;
using UnityEngine;

namespace Assets.Scripts.Entities.Player
{
    public class PlayerAuthoring : MonoBehaviour
    {
        private class Baker : Baker<PlayerAuthoring>
        {
            public override void Bake(PlayerAuthoring authoring)
            {
                Entity entity = GetEntity(TransformUsageFlags.Dynamic);

                AddComponent<PlayerUnitTag>(entity);
                AddComponent<InitializeCameraTargetTag>(entity);
                AddComponent<CameraTarget>(entity);
            }
        }
    }

    //public partial class PlayerInputSystem : SystemBase
    //{
    //    private GameInput _gameInput;

    //    protected override void OnCreate()
    //    {
    //        _gameInput = new GameInput();
    //        _gameInput.Enable();
    //    }

    //    protected override void OnUpdate()
    //    {
    //        var curInput = _gameInput.Player;

    //        foreach (var direction in SystemAPI.Query<RefRW<MoveDirection>>().WithAll<PlayerUnitTag>())
    //        {
    //            var curMoveDir = (float2)curInput.Move.ReadValue<Vector2>();
    //            direction.ValueRW.Value = new float3(curMoveDir, 0);
    //        }
    //    }

    //    protected override void OnDestroy()
    //    {
    //        _gameInput.Disable();
    //    }
    //}

    //[BurstCompile]
    //[UpdateInGroup(typeof(LateSimulationSystemGroup))]
    //public partial struct PlayerMoveSystem : ISystem
    //{
    //    [BurstCompile]
    //    public readonly void OnUpdate(ref SystemState state)
    //    {
    //        foreach (var (
    //            moveDir,
    //            moveSpeed,
    //            velocity)
    //            in SystemAPI.Query<
    //                RefRO<MoveDirection>,
    //                RefRO<MoveSpeed>,
    //                RefRW<PhysicsVelocity>>().WithAll<PlayerUnitTag>())
    //        {
    //            velocity.ValueRW.Linear = moveDir.ValueRO.Value * moveSpeed.ValueRO.Value;
    //        }
    //    }
    //}
}
