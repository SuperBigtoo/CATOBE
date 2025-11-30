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
    [RequireComponent(typeof(Rigidbody2D))]
    [RequireComponent(typeof(BoxCollider2D))]
    [RequireComponent(typeof(Animator))]
    public class Slime : MonoBehaviour
    {
        public bool isAllowedToMove = false;
        public float movingSpeed = 1f;
        public bool isMoving;

        private BoxCollider2D _slimeCollider;
        private Rigidbody2D _slimeRigidbody;
        private Animator _slimeAnimator;

        // Pathfinding variables
        [SerializeField] private int _pathFindingEntityId;
        [SerializeField] private Entity _pathFindingEntity;
        private readonly float _checkInterval = 0.2f; // 1 check per 12 frames at 60 FPS
        private float _checkTimer;
        private bool _isRequestingPath = false;

        [SerializeField] private List<Vector2> _currentPath;
        [SerializeField] private int _currentPathIndex;

        // Awake is called when the script instance is being loaded before any Start functions
        void Awake()
        {
            _slimeRigidbody = GetComponent<Rigidbody2D>();
            _slimeCollider = GetComponent<BoxCollider2D>();
            _slimeAnimator = GetComponent<Animator>();

            _checkTimer = _checkInterval;
            _currentPath = new List<Vector2>();

            // Initialize DOTS Pathfinding components
            _pathFindingEntityId = PathResultDataBridge.Instance.EntityCount;         
            _pathFindingEntity = UtilsClass.CreatePathFindingEntity(gameObject, _pathFindingEntityId, _slimeCollider.bounds.center);
        }

        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
            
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

            var player = FindObjectsByType<PlayerEntity>(FindObjectsSortMode.None).FirstOrDefault();
            if (player == null)
                return;

            // Do pathfinding check conditions here
            if (!GameGlobalsSystem.EntityManager.IsComponentEnabled<PathFindingRequestTag>(_pathFindingEntity))
            {
                var newStartPosition = new float2(_slimeCollider.bounds.center.x, _slimeCollider.bounds.center.y);
                var newEndPosition = new float2(
                    player.PlayerBoxCollider.bounds.center.x,
                    player.PlayerBoxCollider.bounds.center.y);
                var pathfindingParams = GameGlobalsSystem.EntityManager.GetComponentData<PathFindingParams>(_pathFindingEntity);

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
                    return;
                }

                // Check if start position is inside the grid
                var tilemapBlobAssets = UtilsClass.GetComponentDataArray<TilemapBlobAssetReference>(Allocator.Temp);
                var gridSize = tilemapBlobAssets[0].Value.Value.size;
                if (!AStarDOTSJobSystem.IsPositionInsideGrid(newEndPosition, gridSize))
                {
                    //Debug.Log("Target position is outside the grid.");
                    tilemapBlobAssets.Dispose();
                    return;
                }

                // Check if start or end positions are on blocked nodes
                ref BlobArray<Node> tileNodeArray = ref tilemapBlobAssets[0].Value.Value.tileNodeArray;
                if (tileNodeArray[AStarDOTSJobSystem.CalculateIndex((int)newStartPosition.x, (int)newStartPosition.y, gridSize.x)].type == GameGlobalsSystem.NODE_BLOCK
                    || tileNodeArray[AStarDOTSJobSystem.CalculateIndex((int)newEndPosition.x, (int)newEndPosition.y, gridSize.x)].type == GameGlobalsSystem.NODE_BLOCK)
                {
                    //Debug.Log("Start or End position is on a blocked node.");
                    tilemapBlobAssets.Dispose();
                    return;
                }

                // Send pathfinding request
                GameGlobalsSystem.EntityManager.SetComponentData(_pathFindingEntity, pathfindingParams);
                GameGlobalsSystem.EntityManager.SetComponentEnabled<PathFindingRequestTag>(_pathFindingEntity, true);
                _isRequestingPath = true;
                //Debug.Log("Pathfinding request sent");

                tilemapBlobAssets.Dispose();
            }
        }

        private void CopyPathIfReady()
        {
            var dataBridge = PathResultDataBridge.Instance.PathResultDatas[_pathFindingEntityId];
            // Assuming PathPositions is null if not initialized.
            if (dataBridge.PathPositions == null)
            {
                //Debug.Log("Path not ready yet.");
                return;
            }

            if (!_isRequestingPath)
            {
                //Debug.Log("Not requesting path.");
                return;
            }

            if (dataBridge.IsPathReady)
            {         
                // Copy path to local variables
                _currentPath.Clear();
                for (int i = 0; i < dataBridge.PathPositions.Length; i++)
                {
                    _currentPath.Add(dataBridge.PathPositions[i]);
                }
                _currentPathIndex = dataBridge.PathIndex;

                // Reset requesting flag
                _isRequestingPath = false;

                //Debug.Log("Copying path from DOTS to MonoBehaviour.");
            }
        }

        void FixedUpdate()
        {
            if (!isAllowedToMove)
                return;

            PathFollowMoving();
        }

        private void PathFollowMoving()
        {
            int index = _currentPathIndex > GameGlobalsSystem.PATH_POSITION_INDEX_INVALID ? _currentPathIndex : 0;
            if (index >= _currentPath.Count || _currentPath.Count == 0)
            {
                isMoving = false;
                _slimeRigidbody.linearVelocity = Vector2.zero;
                return;
            }

            Vector2 pathPos = _currentPath[index];
            Vector3 targetPos = new(pathPos.x, pathPos.y);
            Vector2 targetDir = (Vector2)targetPos - (Vector2)transform.position;
            targetDir = targetDir.normalized;

            if (Vector3.Distance(new Vector2(_slimeCollider.bounds.center.x, _slimeCollider.bounds.center.y), targetPos) <= 0.5f)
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
                _slimeRigidbody.linearVelocity = targetDir * movingSpeed;
            }
        }
    }
}