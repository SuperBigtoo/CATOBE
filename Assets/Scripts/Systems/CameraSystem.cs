using Assets.Scripts.ComponentDatas;
using Assets.Scripts.Singletons;
using Unity.Burst;
using Unity.Collections;
using Unity.Entities;
using Unity.Transforms;

//namespace Assets.Scripts.Systems
//{
//    [BurstCompile]
//    [UpdateInGroup(typeof(InitializationSystemGroup))]
//    public partial struct CameraInitializationSystem : ISystem
//    {
//        public void OnCreate(ref SystemState state)
//        {
//            state.RequireForUpdate<InitializeCameraTargetTag>();
//        }

//        public void OnUpdate(ref SystemState state)
//        {
//            if (CameraTargetSingleton.Instance == null) return;
//            var cameraTargetTransform = CameraTargetSingleton.Instance.transform;

//            // Ensure the camera target is initialized only once
//            var ecb = new EntityCommandBuffer(Allocator.Temp);

//            foreach (var (
//                cameraTarget,
//                entity)
//                in SystemAPI.Query<
//                    RefRW<CameraTarget>>().WithEntityAccess().WithAll<InitializeCameraTargetTag, PlayerUnitTag>())
//            {
//                cameraTarget.ValueRW.CameraTransform = cameraTargetTransform;
//                // add remove command to the command buffer
//                ecb.RemoveComponent<InitializeCameraTargetTag>(entity);
//            }

//            // remove the InitializeCameraTargetTag from the player
//            ecb.Playback(state.EntityManager);
//            ecb.Dispose();
//        }
//    }

//    [BurstCompile]
//    [UpdateAfter(typeof(TransformSystemGroup))]
//    public partial struct MoveCameraSystem : ISystem
//    {
//        public void OnCreate(ref SystemState state)
//        {
//            state.RequireForUpdate<CameraTarget>();
//        }

//        public void OnUpdate(ref SystemState state)
//        {
//            foreach (var (
//                localToWorld,
//                cameraTarget)
//                in SystemAPI.Query<
//                    RefRO<LocalToWorld>,
//                    RefRW<CameraTarget>>().WithAll<PlayerUnitTag>().WithNone<InitializeCameraTargetTag>())
//            {
//                cameraTarget.ValueRW.CameraTransform.Value.position = localToWorld.ValueRO.Position;
//            }
//        }
//    }
//}
