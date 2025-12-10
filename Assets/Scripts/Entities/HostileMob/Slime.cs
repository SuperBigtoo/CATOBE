using Assets.Scripts.PathFinding.DOTS_PathFinding;
using Assets.Scripts.Entities.Player;
using System.Linq;
using UnityEngine;

namespace Assets.Scripts.Entities.HostileMob
{
    [RequireComponent(typeof(Rigidbody2D))]
    [RequireComponent(typeof(BoxCollider2D))]
    [RequireComponent(typeof(Animator))]
    [RequireComponent(typeof(UnitPathfinder))]
    public class Slime : MonoBehaviour
    {
        public bool isAllowedToMove = false;
        public float movingSpeed = 1f;
        public bool isMoving;

        private BoxCollider2D _slimeCollider;
        private Rigidbody2D _slimeRigidbody;
        private Animator _slimeAnimator;

        // Pathfinding variables
        private UnitPathfinder _unitPathfinder;

        // Awake is called when the script instance is being loaded before any Start functions
        void Awake()
        {
            _slimeRigidbody = GetComponent<Rigidbody2D>();
            _slimeCollider = GetComponent<BoxCollider2D>();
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

            _unitPathfinder.CalculatePathFinding(
                player.PlayerBoxCollider.bounds.center.x,
                player.PlayerBoxCollider.bounds.min.y
                );
            _unitPathfinder.CopyPathIfReady();
        }

        void FixedUpdate()
        {
            if (!isAllowedToMove)
                return;

            _unitPathfinder.PathFollowMoving(movingSpeed);
        }
    }
}