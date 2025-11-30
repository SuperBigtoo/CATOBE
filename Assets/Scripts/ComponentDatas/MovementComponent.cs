using System;
using Unity.Entities;
using Unity.Mathematics;

namespace Assets.Scripts.ComponentDatas
{
    // Component data for character movement
    public struct MoveDirection : IComponentData
    {
        public float3 Value; // Direction of movement in 2D space
    }

    public struct MoveSpeed : IComponentData
    {
        public float Value; // Speed of the character
    }

    public struct PlayerMoveDirection : ICleanupComponentData, IDisposable
    {
        public float2 Value;

        public readonly void Dispose() { }
    }
}
