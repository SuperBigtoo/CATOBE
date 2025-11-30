using UnityEngine;

namespace Assets.Scripts.PathFinding.DOTS_PathFinding
{
    public class PathResultDataBridge
    {
        private static PathResultDataBridge _instance;

        private int _entityCount = 0;
        public int EntityCount { get => _entityCount++; private set => _entityCount = value;}
        public PathResultData[] PathResultDatas { get; private set; }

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
            PathResultDatas = new PathResultData[_entityCount];
            for (int i = 0; i < _entityCount; i++)
            {
                PathResultDatas[i] = new PathResultData();
            }

            Debug.Log($"PathResultDataBridge initialized with {_entityCount} entities.");
        }

        public void Clear()
        {
            _entityCount = 0;
            PathResultDatas = null;
        }
    }
}
