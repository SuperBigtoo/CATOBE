using Assets.Scripts.PathFinding.ObjectPathFinding;
using Assets.Scripts.Player;
using System.Linq;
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
        Vector2 velocity;
        Vector2 chaseTarget;
        Vector2 boundsCenter;
        bool isDirectChasing;

        // Pathfinding variables
        public PathFindingManager pathFinding;
        public float checkInterval = 0.2f; // 1 check per 12 frames at 60 FPS
        float checkTimer;

        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
            boundsCenter = slimeCollider.bounds.center;
            pathFinding = new PathFindingManager(boundsCenter);
            checkTimer = checkInterval;
        }

        // Update is called once per frame
        void Update()
        {
            var player = FindObjectsByType<PlayerEntity>(FindObjectsSortMode.None).FirstOrDefault();
            if (player == null)
                return;

            pathFinding.targetNode = player.curNode;

            chaseTarget = player.myCollider.bounds.center;
            boundsCenter = slimeCollider.bounds.center;

            float distanceToPlayer = Vector2.Distance(boundsCenter, chaseTarget);

            // Move directly toward player without pathfinding if close enough
            if (distanceToPlayer <= 1f)
            {
                isDirectChasing = true;
                pathFinding.curPath.Clear(); // Optional: stop following path
                return;
            }

            isDirectChasing = false;

            //Create a new path if the current path is empty
            if (pathFinding.targetNode != null)
            {             
                if (Vector2.Distance(boundsCenter, chaseTarget) >= 0.64f)
                {
                    checkTimer -= Time.deltaTime;
                    if (checkTimer > 0f)
                        return;

                    checkTimer = checkInterval; // roughly every ~12 frames at 60fps

                    if (!player.isMoving && pathFinding.curPath.Count != 0)
                        return;

                    float startTime = Time.realtimeSinceStartup;

                    int findPathJobCount = 1;
                    for (int i = 0; i < findPathJobCount; i++)
                    {
                        pathFinding.GeneratePath();
                    }

                    Debug.Log("Time: " + ((Time.realtimeSinceStartup - startTime) * 1000f));
                }
            }
        }

        void FixedUpdate()
        {
            if (!isAllowedToMove)
                return;

            if (isDirectChasing)
                MoveDirectlyToPlayer();
            else
                MovingThroughPath();
        }

        void MovingThroughPath()
        {
            if (pathFinding.curPath.Count > 1)
            {
                isMoving = true;

                int x = 1;
                slimeRigidbody.MovePosition(
                    Vector2.MoveTowards(
                        transform.position,
                        new Vector2(pathFinding.curPath[x].position.x, pathFinding.curPath[x].position.y),
                        movingSpeed * Time.fixedDeltaTime));

                if (Vector2.Distance(boundsCenter, pathFinding.curPath[x].position) <= 0.32f)
                {
                    pathFinding.curNode = PathFindingManager.GetCurrentNode(pathFinding.curPath[x].position);//pathFinding.curPath[x];
                    pathFinding.curPath.RemoveAt(x);
                }
            }
            else
            {
                isMoving = false;
            }
        }

        void MoveDirectlyToPlayer()
        {
            float distanceToPlayer = Vector2.Distance(boundsCenter, chaseTarget);

            if (distanceToPlayer > 0.32f)
            {
                isMoving = true;

                slimeRigidbody.MovePosition(
                    Vector2.MoveTowards(
                        transform.position,
                        chaseTarget,
                        movingSpeed * Time.fixedDeltaTime));

                pathFinding.curNode = PathFindingManager.GetCurrentNode(boundsCenter);
            }
            else
            {
                isMoving = false;
            }
        }
    }
}
