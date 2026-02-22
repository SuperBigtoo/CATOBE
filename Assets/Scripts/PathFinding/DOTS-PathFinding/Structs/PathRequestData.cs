using System;
using System.Collections.Generic;
using System.Text;
using Unity.Mathematics;

namespace Assets.Scripts.PathFinding.DOTS_PathFinding
{
    /// <summary>
    /// Holds a pending pathfinding request written by MonoBehaviour code
    /// and consumed by <see cref="PathRequestSystem"/> on the ECS side.
    /// </summary>
    public struct PathRequestData
    {
        public float2 StartPosition;
        public float2 EndPosition;
        public bool HasPendingRequest;
    }
}