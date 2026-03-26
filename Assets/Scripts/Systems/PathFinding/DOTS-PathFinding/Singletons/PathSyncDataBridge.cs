using Assets.Scripts.Services;
using Unity.Collections;
using Unity.Mathematics;
using VContainer;

namespace Assets.Scripts.Systems.PathFinding.DOTS_PathFinding
{
    public class PathSyncDataBridge
    {
        private NativeList<PathSyncData> _pathSyncDataList;

        /// <summary>
        /// Singleton NativeList of PathSyncData to sync pathfinding results from DOTS to managed code
        /// </summary>
        public NativeList<PathSyncData> PathSyncDataList { get => _pathSyncDataList; private set => _pathSyncDataList = value; }

        private NativeList<PathRequestData> _pathRequestDataList;

        /// <summary>
        /// Singleton NativeList of PathRequestData to send pathfinding requests from managed code to DOTS
        /// </summary>
        public NativeList<PathRequestData> PathRequestDataList { get => _pathRequestDataList; private set => _pathRequestDataList = value; }

        private int _entityCount = 0;

        /// <summary>
        /// Singleton Entity Count for PathSyncData, increments on each access and adds a new element to the list
        /// </summary>
        public int EntityCount
        {
            get
            {
                if (_pathSyncDataList.IsCreated)
                {
                    _pathSyncDataList.Add(new PathSyncData());
                }
                if (_pathRequestDataList.IsCreated)
                {
                    _pathRequestDataList.Add(new PathRequestData());
                }
                return _entityCount++;
            }
            private set => _entityCount = value;
        }

        private static PathSyncDataBridge _instance;
        public static PathSyncDataBridge Instance
        {
            get
            {
                _instance ??= new PathSyncDataBridge();
                return _instance;
            }
        }

        // DI injected reference
        private ILoggerService _logger;

        [Inject]
        public void Construct(ILoggerService logger)
        {
            _logger = logger;
        }

        /// <summary>
        /// Initializes the PathSyncDataBridge with the current entity count, Being called in InitializePathSyncDataTask.Execute()
        /// </summary>
        public void Initialze()
        {
            _pathSyncDataList = new NativeList<PathSyncData>(_entityCount, Allocator.Persistent);
            _pathRequestDataList = new NativeList<PathRequestData>(_entityCount, Allocator.Persistent);

            for (int i = 0; i < _entityCount; i++)
            {
                _pathSyncDataList.Add(new PathSyncData());
                _pathRequestDataList.Add(new PathRequestData());
            }

            _logger.Log(LoggerType.Environment, $"PathSyncDataBridge initialized with {_entityCount} entities.", nameof(PathSyncDataBridge));
        }

        /// <summary>
        /// Clears and disposes of the PathSyncDataBridge resources
        /// </summary>
        public void Clear()
        {
            int disposedCount = _entityCount;

            _entityCount = 0;
            // Clear and dispose sub NativeArray in each PathSyncData
            for (int i = 0; i < _pathSyncDataList.Length; i++)
            {
                if (_pathSyncDataList[i].PathPositions.IsCreated)
                    _pathSyncDataList[i].PathPositions.Dispose();
            }

            if (_pathSyncDataList.IsCreated)
                _pathSyncDataList.Dispose();

            if (_pathRequestDataList.IsCreated)
                _pathRequestDataList.Dispose();

            _logger.Log(LoggerType.Environment, $"PathSyncDataBridge cleared and disposed {disposedCount} entities.", nameof(PathSyncDataBridge));
        }

        /// <summary>
        /// Queues a pathfinding request for the entity identified by <paramref name="id"/>.
        /// The request is consumed by <see cref="PathRequestSystem"/> on the next ECS update.
        /// </summary>
        public void EnqueuePathRequest(int index, float2 startPos, float2 endPos)
        {
            var request = _pathRequestDataList[index];
            request.StartPosition = startPos;
            request.EndPosition = endPos;
            request.HasPendingRequest = true;
            _pathRequestDataList[index] = request;
        }
    }
}
