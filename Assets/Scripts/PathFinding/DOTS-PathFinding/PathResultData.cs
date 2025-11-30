using Unity.Collections;
using Unity.Mathematics;
using UnityEngine;

namespace Assets.Scripts.PathFinding.DOTS_PathFinding
{
    public struct PathResultData
    {
        public NativeArray<float2> PathPositions;
        public int PathIndex;
        public bool IsPathReady;
    }
}
