using Assets.Scripts.PathFinding;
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

        public float movingSpeed = 2f;
        public Vector2 velocity;
        public bool isMoving;

        // Pathfinding variables
        public PathFindingManager pathFinding;
        public float checkInterval = 0.2f; // 1 check per 12 frames at 60 FPS
        private float checkTimer;

        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
            pathFinding = new PathFindingManager(slimeCollider.bounds.center);
            checkTimer = checkInterval;
        }

        // Update is called once per frame
        void Update()
        {
            var player = FindObjectsByType<PlayerEntity>(FindObjectsSortMode.None).FirstOrDefault();
            pathFinding.targetNode = player.curNode;

            //Create a new path if the current path is empty
            if (pathFinding.targetNode != null)
            {
                if (Vector2.Distance(slimeCollider.bounds.center, player.myCollider.bounds.center) >= 0.64f && player.isMoving)
                {                   
                    checkTimer -= Time.deltaTime;
                    if (checkTimer > 0f)
                        return;

                    pathFinding.GeneratePath();
                }
            }
        }

        void FixedUpdate()
        {                      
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

                if (Vector2.Distance(slimeCollider.bounds.center, pathFinding.curPath[x].position) <= 0.32f)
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
    }
}
