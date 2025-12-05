using Unity.Collections;
using UnityEngine;

namespace Assets.Scripts.PathFinding.DOTS_PathFinding
{
    public class PathSyncDataBridge
    {
        private static PathSyncDataBridge _instance;

        private int _entityCount = 0;

        /// <summary>
        /// Singleton Entity Count for PathSyncData, increments on each access
        /// </summary>
        public int EntityCount { get => _entityCount++; private set => _entityCount = value;}

        private NativeArray<PathSyncData> _pathSyncDataList;

        /// <summary>
        /// Singleton NativeArray of PathSyncData to sync pathfinding results from DOTS to managed code
        /// </summary>
        public NativeArray<PathSyncData> PathSyncDataList { get => _pathSyncDataList; private set => _pathSyncDataList = value; }

        public static PathSyncDataBridge Instance
        {
            get
            {
                _instance ??= new PathSyncDataBridge();
                return _instance;
            }
        }


        /// <summary>
        /// Initializes the PathSyncDataBridge with the current entity count
        /// </summary>
        public void Initialze()
        {
            _pathSyncDataList = new NativeArray<PathSyncData>(_entityCount, Allocator.Persistent);
            for (int i = 0; i < _entityCount; i++)
            {
                _pathSyncDataList[i] = new PathSyncData();
            }

            //Debug.Log($"PathSyncDataBridge initialized with {_entityCount} entities.");
        }

        /// <summary>
        /// Clears and disposes of the PathSyncDataBridge resources
        /// </summary>
        public void Clear()
        {
            _entityCount = 0;
            for (int i = 0; i < _pathSyncDataList.Length; i++)
            {
                if (_pathSyncDataList[i].PathPositions.IsCreated)
                    _pathSyncDataList[i].PathPositions.Dispose();
            }

            if (_pathSyncDataList.IsCreated)
                _pathSyncDataList.Dispose();

            //Debug.Log("PathSyncDataBridge cleared and disposed.");
        }
    }
}
