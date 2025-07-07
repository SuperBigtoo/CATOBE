using Unity.Entities;
using Unity.Mathematics;

namespace Assets.Scripts.PathFinding.DOTS_PathFinding
{
    // Component data for character movement
    public struct CharacterMoveDirection : IComponentData
    {
        public float3 Value; // Direction of movement in 2D space
    }

    public struct CharacterMoveSpeed : IComponentData
    {
        public float Value; // Speed of the character
    }
}
