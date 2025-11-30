using Unity.Collections;
using UnityEngine;

namespace Assets.Scripts.PathFinding.DOTS_PathFinding
{
    public class PathResultDataBridge
    {
        private static PathResultDataBridge _instance;

        private int _entityCount = 0;
        public int EntityCount { get => _entityCount++; private set => _entityCount = value;}

        private NativeArray<PathResultData> _pathResultDatas;
        public NativeArray<PathResultData> PathResultDatas { get => _pathResultDatas; private set => _pathResultDatas = value; }

        public static PathResultDataBridge Instance
        {
            get
            {
                _instance ??= new PathResultDataBridge();
                return _instance;
            }
        }

        public void Initialze()
        {
            _pathResultDatas = new NativeArray<PathResultData>(_entityCount, Allocator.Persistent);
            for (int i = 0; i < _entityCount; i++)
            {
                _pathResultDatas[i] = new PathResultData();
            }

            //Debug.Log($"PathResultDataBridge initialized with {_entityCount} entities.");
        }

        public void Clear()
        {
            _entityCount = 0;
            for (int i = 0; i < _pathResultDatas.Length; i++)
            {
                if (_pathResultDatas[i].PathPositions.IsCreated)
                    _pathResultDatas[i].PathPositions.Dispose();
            }

            if (_pathResultDatas.IsCreated)
                _pathResultDatas.Dispose();
        }
    }
}
