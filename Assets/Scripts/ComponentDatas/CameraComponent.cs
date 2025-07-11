using Unity.Entities;
using UnityEngine;

namespace Assets.Scripts.ComponentDatas
{
    public struct InitializeCameraTargetTag : IComponentData {  }

    // UnityObjectRef is used to reference UnityEngine objects in ECS, acting as a bridge between Unity's GameObject/MonoBehaviour system and the ECS world.
    public struct CameraTarget : IComponentData
    {
        public UnityObjectRef<Transform> CameraTransform;
    }
}
