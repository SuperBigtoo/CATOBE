using Assets.Scripts.PropertyDrawers;
using Assets.Scripts.Services;
using Assets.Scripts.Systems.PathFinding.DOTS_PathFinding;
using System.Collections.Generic;
using Unity.Entities;
using Unity.Mathematics;
using UnityEngine;
using VContainer;

namespace Assets.Scripts.Entities.UnitComponents
{
    [RequireComponent(typeof(Rigidbody2D))]
    [RequireComponent(typeof(CapsuleCollider2D))]
    /// <summary>
    /// Provides pathfinding and path-following functionality for a unit using DOTS-based pathfinding, integrating with
    /// Unity's MonoBehaviour system.
    /// </summary>
    /// <remarks>This component manages the process of requesting, receiving, and following navigation paths
    /// for a unit in a 2D environment. It synchronizes path data between the MonoBehaviour and the DOTS pathfinding
    /// system, handling path requests, path updates, and movement along calculated paths. Attach this component to a
    /// GameObject to enable automated navigation using DOTS pathfinding. The component assumes the presence of required
    /// physics components such as CapsuleCollider2D and Rigidbody2D.</remarks>
    public class UnitPathfinder : MonoBehaviour
    {
        private Rigidbody2D _rigidbody;
        private CapsuleCollider2D _boxCollider;

        // Pathfinding variables
        [Header("Pathfinding")]
        /// <summary>
        /// The identifier used to synchronize path data between this MonoBehaviour and the DOTS side via <see cref="PathSyncDataBridge"/>.
        /// </summary>
        [SerializeField, ReadOnly] private int _pathSyncDataId = -1;

        /// <summary>
        /// Current index into the path list indicating the next waypoint to move toward.
        /// Decrements as waypoints are reached.
        /// </summary>
        [SerializeField, ReadOnly] private int _currentPathIndex;

        /// <summary>
        /// The local path represented as an ordered list of world-space positions (waypoints).
        /// Populated from the DOTS pathfinding result.
        /// </summary>
        [SerializeField, ReadOnly] private List<Vector2> _localPath;

        /// <summary>
        /// Indicates whether a pathfinding request has been sent and the component is awaiting a computed path.
        /// </summary>
        private bool _isRequestingPath = false;

        /// <summary>
        /// The DOTS entity representing this unit in the pathfinding system.
        /// </summary>
        private Entity _pathfinderEntity;

        private const float DISTANCE_THRESHOLE = 0.4f; // Distance threshold to consider a waypoint reached
        private readonly float _checkInterval = 0.2f; // 1 check per 12 frames at 60 FPS
        private float _checkTimer;

        // DI logger reference
        private ILoggerService _logger;
        private TilemapInitiator _tilemapInitiator;

        void Awake()
        {
            _rigidbody = GetComponent<Rigidbody2D>();
            _boxCollider = GetComponent<CapsuleCollider2D>();

            _checkTimer = _checkInterval;
            _localPath = new List<Vector2>();
        }

        [Inject]
        public void Construct(ILoggerService logger, TilemapInitiator tilemapInitiator)
        {
            _logger = logger;
            _tilemapInitiator = tilemapInitiator;

            _rigidbody = _rigidbody != null ? _rigidbody : GetComponent<Rigidbody2D>();
            _boxCollider = _boxCollider != null ? _boxCollider : GetComponent<CapsuleCollider2D>();

            // Create the pathfinding entity on the DOTS side and store the reference for future synchronization
            _pathSyncDataId = PathSyncDataBridge.Instance.EntityCount;
            _pathfinderEntity = UtilsClass.CreatePathfindingEntity(gameObject, _pathSyncDataId, _boxCollider.bounds.center);
            _logger.Log(LoggerType.UnitPathfinder, $"Created pathfinder entity for {gameObject.name}", this);
        }

        /// <summary>
        /// Initiates a pathfinding request toward the specified target position if all conditions for pathfinding are
        /// met.
        /// </summary>
        /// <remarks>This method performs several checks before sending a pathfinding request, including
        /// verifying that the target position is within the grid, is not blocked, and is different from the current
        /// position. If the unit is already at the target position or the request conditions are not met, no
        /// pathfinding request is sent. The method should be called periodically to update the pathfinding target as
        /// needed.</remarks>
        /// <param name="targetPosX">The target X position in world coordinates.</param>
        /// <param name="targetPosY">The target Y position in world coordinates.</param>
        public void CalculatePathFinding(float targetPosX, float targetPosY)
        {
            _checkTimer -= Time.deltaTime;
            if (_checkTimer > 0f)
                return;

            _checkTimer = _checkInterval;

            // If already requesting a path, do not send another request until the current one is resolved
            if (_isRequestingPath)
            {
                _logger.Log(LoggerType.UnitPathfinder, "Not currently requesting a path, sending new pathfinding request.", this);
                return;
            }

            // Do pathfinding check conditions here
            {
                var newStartPosition = new float2(_boxCollider.bounds.center.x, _boxCollider.bounds.center.y);
                var newEndPosition = new float2(targetPosX, targetPosY);
                _logger.Log(LoggerType.UnitPathfinder, $"Attempting to calculate path from {newStartPosition} to {newEndPosition}", this);

                var gridSize = _tilemapInitiator.GridSize;

                // If start and end positions have not changed, do nothing
                if (AStarDOTSJobSystem.CalculateIndex((int)newStartPosition.x, (int)newStartPosition.y, gridSize.x)
                    == AStarDOTSJobSystem.CalculateIndex((int)newEndPosition.x, (int)newEndPosition.y, gridSize.x))
                {
                    _logger.Log(LoggerType.UnitPathfinder, "Start and End positions have not changed.", this);
                    return;
                }

                // If the unit is already at the target position, do nothing
                if (math.distance(newStartPosition, newEndPosition) <= DISTANCE_THRESHOLE)
                {
                    _logger.Log(LoggerType.UnitPathfinder, "Already at target position.", this);
                    return;
                }

                // Check if start position is inside the grid
                if (!AStarDOTSJobSystem.IsPositionInsideGrid(newEndPosition, gridSize))
                {
                    _logger.Log(LoggerType.UnitPathfinder, "Target position is outside the grid.", this);
                    return;
                }

                // Check if start or end positions are on blocked nodes
                var tileNodeArray = _tilemapInitiator.TileNodes;
                var startIndex = AStarDOTSJobSystem.CalculateIndex((int)newStartPosition.x, (int)newStartPosition.y, gridSize.x);
                var endIndex = AStarDOTSJobSystem.CalculateIndex((int)newEndPosition.x, (int)newEndPosition.y, gridSize.x);
                if (tileNodeArray[startIndex] == AStarDOTSJobSystem.NODE_BLOCK || tileNodeArray[endIndex] == AStarDOTSJobSystem.NODE_BLOCK)
                {
                    _logger.Log(LoggerType.UnitPathfinder, $"Start:{startIndex} or End:{endIndex} position is on a blocked node on Total Nodes: {tileNodeArray.Length}.", this);
                    return;
                }

                // Enqueue pathfinding request via the PathSyncDataBridge to be processed by the DOTS pathfinding system
                PathSyncDataBridge.Instance.EnqueuePathRequest(_pathSyncDataId, newStartPosition, newEndPosition);
                _isRequestingPath = true;
                _logger.Log(LoggerType.UnitPathfinder, "Pathfinder request enqueued", this);
            }
        }

        /// <summary>
        /// Copies the calculated path from the DOTS pathfinding system to the MonoBehaviour when the path is ready.
        /// </summary>
        public void CopyPathIfReady()
        {
            if (!_isRequestingPath)
            {
                _logger.Log(LoggerType.UnitPathfinder, "Not currently requesting a path, skipping path copy.", this);
                return;
            }

            var pathData = PathSyncDataBridge.Instance.PathSyncDataList[_pathSyncDataId];
            if (!pathData.PathPositions.IsCreated)
            {
                _logger.Log(LoggerType.UnitPathfinder, "Path not ready yet.", this);
                return;
            }

            if (pathData.IsPathReady)
            {
                // Copy path to local variables
                _localPath.Clear();
                for (int i = 0; i < pathData.PathPositions.Length; i++)
                {
                    _localPath.Add(pathData.PathPositions[i]);
                }
                _currentPathIndex = pathData.PathIndex;
                _isRequestingPath = false;

                _logger.Log(LoggerType.UnitPathfinder, $"Path copied from DOTS to MonoBehaviour. Path length: {_localPath.Count}", this);
            }
        }

        /// <summary>
        /// Moves the object along its current path at the specified speed, updating its velocity and path index as it
        /// approaches each waypoint.
        /// </summary>
        /// <remarks>If the object reaches the current waypoint, the path index is decremented and the
        /// path is cleared when all waypoints have been reached. The object's velocity is set to zero if there are no
        /// waypoints to follow.</remarks>
        /// <param name="movingSpeed">The speed at which the object moves along the path, in units per second. Must be non-negative.</param>
        /// <returns>true if the object is actively following the path; otherwise, false if the path is empty or completed.</returns>
        public bool PathFollowMoving(float movingSpeed)
        {
            int index = _currentPathIndex > AStarDOTSJobSystem.PATH_POSITION_INDEX_INVALID ? _currentPathIndex : 0;
            if (index >= _localPath.Count || _localPath.Count == 0)
            {
                _rigidbody.linearVelocity = Vector2.zero;
                return false;
            }

            Vector2 pathPos = _localPath[index];
            Vector3 targetPos = new(pathPos.x, pathPos.y);
            Vector2 targetDir = (Vector2)targetPos - (Vector2)transform.position;
            targetDir = targetDir.normalized;

            if (Vector3.Distance(new Vector2(_boxCollider.bounds.center.x, _boxCollider.bounds.center.y), targetPos) <= DISTANCE_THRESHOLE)
            {
                if (_currentPathIndex > AStarDOTSJobSystem.PATH_POSITION_INDEX_INVALID) _currentPathIndex--;

                if (_currentPathIndex == AStarDOTSJobSystem.PATH_POSITION_INDEX_INVALID) _localPath.Clear();
            }
            else
                _rigidbody.linearVelocity = targetDir * movingSpeed;

            return true;
        }

        /// <summary>
        /// Clears the current navigation path and resets related pathfinding state for the object.
        /// </summary>
        /// <remarks>Call this method to remove any active path and reset the object's pathfinding
        /// progress. This is typically used when the current path is no longer valid or a new pathfinding request will
        /// be initiated. After calling this method, the object will have no assigned path until a new one is
        /// set.</remarks>
        public void ClearLocalPath()
        {
            // Clear local path data
            _localPath.Clear();
            _currentPathIndex = AStarDOTSJobSystem.PATH_POSITION_INDEX_INVALID;
            _rigidbody.linearVelocity = Vector2.zero;
            _isRequestingPath = false;

            _logger.Log(LoggerType.UnitPathfinder, "Local path cleared.", this);
        }
    }
}
