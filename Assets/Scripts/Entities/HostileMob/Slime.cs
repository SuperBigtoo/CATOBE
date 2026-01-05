using Assets.Scripts.PathFinding.DOTS_PathFinding;
using Assets.Scripts.Entities.Player;
using System.Linq;
using UnityEngine;
using Assets.Scripts.Systems.Spawners;
using UnityEngine.Pool;

namespace Assets.Scripts.Entities.HostileMob
{
    [RequireComponent(typeof(Rigidbody2D))]
    [RequireComponent(typeof(CapsuleCollider2D))]
    [RequireComponent(typeof(Animator))]
    [RequireComponent(typeof(UnitPathfinder))]
    public class Slime : MonoBehaviour, IMobEntity
    {
        [Header("Movement")]
        public bool isAllowedToMove = false;
        public float movingSpeed = 1f;
        public bool isMoving;

        private CapsuleCollider2D _slimeColisionCollider;
        private Rigidbody2D _slimeRigidbody;
        private Animator _slimeAnimator;

        [Header("Attacker")]
        public CapsuleCollider2D slimeHitBox;
        public CircleCollider2D slimeAttackRange;

        // Pathfinding variables
        private UnitPathfinder _unitPathfinder;

        // Spawner reference
        private ObjectPool<Slime> _pool;

        // Awake is called when the script instance is being loaded before any Start functions
        void Awake()
        {
            _slimeRigidbody = GetComponent<Rigidbody2D>();
            _slimeColisionCollider = GetComponent<CapsuleCollider2D>();
            _slimeAnimator = GetComponent<Animator>();
            _unitPathfinder = GetComponent<UnitPathfinder>();
        }

        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start() { }

        // Update is called once per frame
        void Update()
        {
            if (!isAllowedToMove)
                return;

            var player = FindObjectsByType<PlayerCharacter>(FindObjectsSortMode.None).FirstOrDefault();
            if (player == null)
                return;

            _unitPathfinder.CalculatePathFinding(player.playerCollider.bounds.center.x, player.playerCollider.bounds.center.y);
            _unitPathfinder.CopyPathIfReady();
        }

        void FixedUpdate()
        {
            if (!isAllowedToMove)
                return;

            _unitPathfinder.PathFollowMoving(movingSpeed);
        }

        // This method is called by the Object Pool to set the pool reference
        public void SetPool<T>(ObjectPool<T> objectPool) where T : MonoBehaviour
        {
            _pool = objectPool as ObjectPool<Slime>;
        }

        public CapsuleCollider2D GetHitBoxCollider()
        {
            return slimeHitBox;
        }
    }
}