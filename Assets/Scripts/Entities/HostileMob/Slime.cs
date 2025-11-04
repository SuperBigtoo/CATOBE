using Assets.Scripts.ComponentDatas;
using Assets.Scripts.PathFinding.DOTS_PathFinding;
using Assets.Scripts.Player;
using System.Linq;
using Unity.Collections;
using Unity.Entities;
using Unity.Mathematics;
using Unity.Transforms;
using UnityEngine;

namespace Assets.Scripts.Entities.HostileMob
{
    public class Slime : MonoBehaviour
    {
        public BoxCollider2D slimeCollider;
        public Rigidbody2D slimeRigidbody;
        public Animator slimeAnimator;

        public bool isAllowedToMove = false;
        public float movingSpeed = 0.5f;      
        public bool isMoving;

        private Vector2 _chaseTargetPoint;
        private float _velocity;
        bool isDirectChasing;

        // Pathfinding variables
        [SerializeField] private Entity _pathFindingEntity;
        private readonly float _checkInterval = 0.2f; // 1 check per 12 frames at 60 FPS
        private float _checkTimer;

        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
            _checkTimer = _checkInterval;

            // Initialize DOTS Pathfinding components
            _pathFindingEntity = UtilsClass.CreatePathFindingEntity(gameObject, slimeCollider.bounds.center);
        }

        // Update is called once per frame
        void Update()
        {
            CalculatePathFinding();
        }

        private void CalculatePathFinding()
        {
            if (!isAllowedToMove)
                return;

            _checkTimer -= Time.deltaTime;
            if (_checkTimer > 0f)
                return;

            _checkTimer = _checkInterval; // roughly every ~12 frames at 60fps

            var player = FindObjectsByType<PlayerEntity>(FindObjectsSortMode.None).FirstOrDefault();
            if (player == null)
                return;

            // Do pathfinding calculation here
            {
                var newStartPosition = new float2(slimeCollider.bounds.center.x, slimeCollider.bounds.center.y);
                var newEndPosition = new float2(
                    player.PlayerBoxCollider.bounds.center.x,
                    player.PlayerBoxCollider.bounds.center.y);

                // Initialize flags to find and follow path
                var pathfindingParams = GameGlobalsSystem.EntityManager.GetComponentData<PathfindingParams>(_pathFindingEntity);
                pathfindingParams.startPosition = newStartPosition;
                pathfindingParams.endPosition = newEndPosition;
                pathfindingParams.isFindPath = true;
                pathfindingParams.isFollowPath = true;

                // If the unit is already at the target position, do nothing
                if (math.distance(newStartPosition, newEndPosition) <= 0.75f)
                {
                    //Debug.Log("Already at target position.");
                    pathfindingParams.isFindPath = false;
                    GameGlobalsSystem.EntityManager.SetComponentData(_pathFindingEntity, pathfindingParams);
                    return;
                }

                // Check if start position is inside the grid
                var tilemapBlobAssets = UtilsClass.GetComponentDataArray<TilemapBlobAssetReference>(Allocator.Temp);
                var gridSize = tilemapBlobAssets[0].Value.Value.size;
                if (!AStarDOTSJobSystem.IsPositionInsideGrid(newEndPosition, gridSize))
                {
                    //Debug.Log("Target position is outside the grid.");
                    pathfindingParams.isFindPath = false;
                    GameGlobalsSystem.EntityManager.SetComponentData(_pathFindingEntity, pathfindingParams);
                    return;
                }

                // Check if start or end positions are on blocked nodes
                ref BlobArray<Node> tileNodeArray = ref tilemapBlobAssets[0].Value.Value.tileNodeArray;
                if (tileNodeArray[AStarDOTSJobSystem.CalculateIndex((int)newStartPosition.x, (int)newStartPosition.y, gridSize.x)].type == GameGlobalsSystem.NODE_BLOCK
                    || tileNodeArray[AStarDOTSJobSystem.CalculateIndex((int)newEndPosition.x, (int)newEndPosition.y, gridSize.x)].type == GameGlobalsSystem.NODE_BLOCK)
                {
                    //Debug.Log("Start or End position is on a blocked node.");
                    pathfindingParams.isFindPath = false;
                    GameGlobalsSystem.EntityManager.SetComponentData(_pathFindingEntity, pathfindingParams);
                    return;
                }
               
                GameGlobalsSystem.EntityManager.SetComponentData(_pathFindingEntity, pathfindingParams);
                if (!GameGlobalsSystem.EntityManager.HasComponent<PathFindingTag>(_pathFindingEntity))
                {
                    //Debug.Log("Add PathFindingTag.");
                    GameGlobalsSystem.EntityManager.AddComponent<PathFindingTag>(_pathFindingEntity);
                }

                tilemapBlobAssets.Dispose();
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
            var pathParams = GameGlobalsSystem.EntityManager.GetComponentData<PathfindingParams>(_pathFindingEntity);
            var pathIndex = GameGlobalsSystem.EntityManager.GetComponentData<PathPositionIndex>(_pathFindingEntity);
            var pathBuffer = GameGlobalsSystem.EntityManager.GetBuffer<PathPositionBuffer>(_pathFindingEntity);
            
            if (pathIndex.Value >= GameGlobalsSystem.PATH_POSITION_INDEX_INVALID)
            {
                int index = pathIndex.Value > GameGlobalsSystem.PATH_POSITION_INDEX_INVALID ? pathIndex.Value : 0;
                if (index >= pathBuffer.Length || pathBuffer.Length == 0)
                {
                    isMoving = false;
                    //Debug.Log("Path length is 0, isMoving = false.");
                    return;
                }

                float2 pathPos = pathBuffer[index].Value;
                Vector3 targetPos = new(pathPos.x, pathPos.y);
                Vector2 targetDir = targetPos - transform.position;
                targetDir = targetDir.normalized;

                if (Vector3.Distance(new Vector2(slimeCollider.bounds.center.x, slimeCollider.bounds.center.y), targetPos) <= 0.5f)
                {
                    if (pathIndex.Value > GameGlobalsSystem.PATH_POSITION_INDEX_INVALID)
                        pathIndex.Value--;

                    if (pathIndex.Value == GameGlobalsSystem.PATH_POSITION_INDEX_INVALID)
                    {
                        // If the path is finished, remove the PathFindingTag
                        pathBuffer.Clear();
                        pathParams.isFollowPath = false;
                        GameGlobalsSystem.EntityManager.SetComponentData(_pathFindingEntity, pathParams);                       
                        GameGlobalsSystem.EntityManager.RemoveComponent<PathFindingTag>(_pathFindingEntity);
                        Debug.Log("Remove PathFindingTag.");
                    }

                    GameGlobalsSystem.EntityManager.SetComponentData(_pathFindingEntity, pathIndex);
                }
                else
                {
                    isMoving = true;
                    slimeRigidbody.linearVelocity = targetDir * movingSpeed;
                }
            }
        }
    }
}
