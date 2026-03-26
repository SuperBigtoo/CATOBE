using Unity.Entities;
using Unity.Mathematics;
using UnityEngine;

namespace Assets.Scripts.Systems.PathFinding.DOTS_PathFinding
{
    // Path finding components

    /// <summary>
    /// This tag is used to identify entities that are involved in pathfinding.
    /// </summary>
    public struct PathfindingRequestTag : IComponentData, IEnableableComponent { }

    /// <summary>
    /// This component holds the parameters for a pathfinding request.
    /// </summary>
    public struct PathfindingParams : IComponentData
    {
        /// <summary>
        /// The starting position for the pathfinding request.
        /// </summary>
        public float2 startPosition;
        /// <summary>
        /// The ending position for the pathfinding request.
        /// </summary>
        public float2 endPosition;
        /// <summary>
        /// A boolean value indicating whether the path is ready.
        /// </summary>
        public bool isPathReady;
    }

    /// <summary>
    /// This component stores the index of the current position in the pathfinding process.
    /// </summary>
    public struct PathPositionIndex : IComponentData
    {
        /// <summary>
        /// The index of the current position in the path.
        /// </summary>
        public int Value;
    }

    /// <summary>
    /// This buffer element stores a sequence of positions (float2) that represent the path found by the pathfinding algorithm.
    /// </summary>
    [InternalBufferCapacity(20)]
    public struct PathPositionBuffer : IBufferElementData
    {
        /// <summary>
        /// A position in the path.
        /// </summary>
        public float2 Value;
    }

    /// <summary>
    /// This tag is used to mark entities that need their pathfinding results synchronized back to managed code.
    /// </summary>
    public struct PathSyncRequestTag : IComponentData, IEnableableComponent { }

    /// <summary>
    /// This component stores the index of the path data for an entity.
    /// </summary>
    public struct PathSyncDataId : IComponentData
    {
        /// <summary>
        /// The index of the path data.
        /// </summary>
        public int Value;
    }

    /// <summary>
    /// This component holds a reference to a GameObject prefab.
    /// </summary>
    public class GameObjectPrefab : IComponentData
    {
        /// <summary>
        /// The GameObject prefab.
        /// </summary>
        public GameObject Value;
    }
}
