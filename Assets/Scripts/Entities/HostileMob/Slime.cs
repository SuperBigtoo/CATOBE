using Assets.Scripts.PathFinding.DOTS_PathFinding;
using Assets.Scripts.Player;
using System.Collections.Generic;
using System.Linq;
using Unity.Collections;
using Unity.Entities;
using Unity.Mathematics;
using UnityEngine;

namespace Assets.Scripts.Entities.HostileMob
{
    public class Slime : MonoBehaviour
    {
        public BoxCollider2D slimeCollider;
        public Rigidbody2D slimeRigidbody;
        public Animator slimeAnimator;

        public bool isAllowedToMove = false;
        public float movingSpeed = 1f;      
        public bool isMoving;

        private Vector2 _chaseTargetPoint;
        private float _velocity;
        bool isDirectChasing;

        // Pathfinding variables
        [SerializeField] private Entity _pathFindingEntity;
        private readonly float _checkInterval = 0.2f; // 1 check per 12 frames at 60 FPS
        private float _checkTimer;
        private bool _isRequestingPath = false;

        [SerializeField] private List<Vector2> _currentPath;
        [SerializeField] private int _currentPathIndex;

        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
            _checkTimer = _checkInterval;
            _currentPath = new List<Vector2>();

            // Initialize DOTS Pathfinding components
            _pathFindingEntity = UtilsClass.CreatePathFindingEntity(gameObject, slimeCollider.bounds.center);
        }

        // Update is called once per frame
        void Update()
        {
            CalculatePathFinding();
            CopyPathIfReady();
        }

        private void CalculatePathFinding()
        {          
            _checkTimer -= Time.deltaTime;
            if (_checkTimer > 0f)
                return;

            _checkTimer = _checkInterval; // roughly every ~12 frames at 60fps

            if (!isAllowedToMove)
                return;

            if (_isRequestingPath)
                return;

            var player = FindObjectsByType<PlayerEntity>(FindObjectsSortMode.None).FirstOrDefault();
            if (player == null)
                return;

            // Do pathfinding check conditions here
            if (!GameGlobalsSystem.EntityManager.IsComponentEnabled<PathFindingRequestTag>(_pathFindingEntity))
            {
                var newStartPosition = new float2(slimeCollider.bounds.center.x, slimeCollider.bounds.center.y);
                var newEndPosition = new float2(
                    player.PlayerBoxCollider.bounds.center.x,
                    player.PlayerBoxCollider.bounds.center.y);
                var pathfindingParams = GameGlobalsSystem.EntityManager.GetComponentData<PathfindingParams>(_pathFindingEntity);

                // If start and end positions have not changed, do nothing
                if (((int)pathfindingParams.startPosition.x == (int)newStartPosition.x && (int)pathfindingParams.startPosition.y == (int)newStartPosition.y)
                    && ((int)pathfindingParams.endPosition.x == (int)newEndPosition.x && (int)pathfindingParams.endPosition.y == (int)newEndPosition.y))
                {
                    //Debug.Log("Start and End positions have not changed.");
                    return;
                }
                else
                {
                    // Update start and end positions and set flag to find path
                    pathfindingParams.startPosition = newStartPosition;
                    pathfindingParams.endPosition = newEndPosition;
                    pathfindingParams.isPathReady = false;
                }

                // If the unit is already at the target position, do nothing
                if (math.distance(newStartPosition, newEndPosition) <= 0.75f)
                {
                    //Debug.Log("Already at target position.");
                    //pathfindingParams.isPathReady = false;
                    //GameGlobalsSystem.EntityManager.SetComponentData(_pathFindingEntity, pathfindingParams);
                    return;
                }

                // Check if start position is inside the grid
                var tilemapBlobAssets = UtilsClass.GetComponentDataArray<TilemapBlobAssetReference>(Allocator.Temp);
                var gridSize = tilemapBlobAssets[0].Value.Value.size;
                if (!AStarDOTSJobSystem.IsPositionInsideGrid(newEndPosition, gridSize))
                {
                    //Debug.Log("Target position is outside the grid.");
                    //pathfindingParams.isPathReady = false;
                    //GameGlobalsSystem.EntityManager.SetComponentData(_pathFindingEntity, pathfindingParams);
                    tilemapBlobAssets.Dispose();
                    return;
                }

                // Check if start or end positions are on blocked nodes
                ref BlobArray<Node> tileNodeArray = ref tilemapBlobAssets[0].Value.Value.tileNodeArray;
                if (tileNodeArray[AStarDOTSJobSystem.CalculateIndex((int)newStartPosition.x, (int)newStartPosition.y, gridSize.x)].type == GameGlobalsSystem.NODE_BLOCK
                    || tileNodeArray[AStarDOTSJobSystem.CalculateIndex((int)newEndPosition.x, (int)newEndPosition.y, gridSize.x)].type == GameGlobalsSystem.NODE_BLOCK)
                {
                    //Debug.Log("Start or End position is on a blocked node.");
                    //pathfindingParams.isPathReady = false;
                    //GameGlobalsSystem.EntityManager.SetComponentData(_pathFindingEntity, pathfindingParams);
                    tilemapBlobAssets.Dispose();
                    return;
                }
               
                GameGlobalsSystem.EntityManager.SetComponentData(_pathFindingEntity, pathfindingParams);
                GameGlobalsSystem.EntityManager.SetComponentEnabled<PathFindingRequestTag>(_pathFindingEntity, true);
                //Debug.Log("Pathfinding request sent");
                _isRequestingPath = true;
                tilemapBlobAssets.Dispose();
            }
        }

        private void CopyPathIfReady()
        {
            if (!_isRequestingPath)
                return;

            var pathfindingParams = GameGlobalsSystem.EntityManager.GetComponentData<PathfindingParams>(_pathFindingEntity);
            var pathBuffer = GameGlobalsSystem.EntityManager.GetBuffer<PathPositionBuffer>(_pathFindingEntity);

            if (pathfindingParams.isPathReady && pathBuffer.Length != 0)
            {
                var pathIndex = GameGlobalsSystem.EntityManager.GetComponentData<PathPositionIndex>(_pathFindingEntity);

                _currentPath.Clear();
                for (int i = 0; i < pathBuffer.Length; i++)
                {
                    _currentPath.Add(pathBuffer[i].Value);
                }
                _currentPathIndex = pathIndex.Value;

                // Reset requesting flag
                _isRequestingPath = false;
            }
        }

        void FixedUpdate()
        {
            if (!isAllowedToMove)
                return;

            MovingThroughPath();
        }

        private void MovingThroughPath()
        {
            if (_currentPathIndex >= GameGlobalsSystem.PATH_POSITION_INDEX_INVALID)
            {
                int index = _currentPathIndex > GameGlobalsSystem.PATH_POSITION_INDEX_INVALID ? _currentPathIndex : 0;
                if (index >= _currentPath.Count || _currentPath.Count == 0)
                {
                    isMoving = false;
                    return;
                }

                Vector2 pathPos = _currentPath[index];
                Vector3 targetPos = new(pathPos.x, pathPos.y);
                Vector2 targetDir = (Vector2)targetPos - (Vector2)transform.position;
                targetDir = targetDir.normalized;

                if (Vector3.Distance(new Vector2(slimeCollider.bounds.center.x, slimeCollider.bounds.center.y), targetPos) <= 0.5f)
                {
                    if (_currentPathIndex > GameGlobalsSystem.PATH_POSITION_INDEX_INVALID)
                        _currentPathIndex--;

                    if (_currentPathIndex == GameGlobalsSystem.PATH_POSITION_INDEX_INVALID)
                    {
                        _currentPath.Clear();
                    }
                }
                else
                {
                    isMoving = true;
                    slimeRigidbody.linearVelocity = targetDir * movingSpeed;
                }
            }
            else
            {
                isMoving = false;
                slimeRigidbody.linearVelocity = Vector2.zero;
            }
        }
    }
}