using Assets.Scripts.ComponentDatas;
using Assets.Scripts.PathFinding.DOTS_PathFinding;
using Unity.Collections;
using UnityEngine;

namespace Assets.Scripts.Entities.Player
{
    [RequireComponent(typeof(Rigidbody2D))]
    [RequireComponent(typeof(Animator))]
    [RequireComponent(typeof(CapsuleCollider2D))]
    public class PlayerCharacter : MonoBehaviour
    {              
        public CapsuleCollider2D PlayerBoxCollider { get; private set; }
        public Rigidbody2D PlayerRigidbody { get; private set; }
        public Animator PlayerAnimator { get; private set; }

        [SerializeField] private float _movingSpeed = 3f;
        [SerializeField] private Vector2 _velocity = Vector2.zero;

        [SerializeField] private bool _isMoving;
        [SerializeField] private bool _isAttacking;

        void Awake()
        {
            PlayerBoxCollider = GetComponent<CapsuleCollider2D>();
            PlayerRigidbody = GetComponent<Rigidbody2D>();
            PlayerAnimator = GetComponent<Animator>();         
        }

        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start() { }

        // Update is called once per frame
        void Update()
        {
            ProcessInputs();
        }

        // This method processes player inputs and updates the velocity vector
        private void ProcessInputs()
        {
            var playerMoveDir = UtilsClass.GetComponentDataArray<PlayerMoveDirection>(Allocator.Temp);
            _velocity = new Vector2(playerMoveDir[0].Value.x, playerMoveDir[0].Value.y).normalized;

            //// Get input from WASD or arrow keys
            //float moveX = Input.GetAxisRaw("Horizontal");
            //float moveY = Input.GetAxisRaw("Vertical");

            // Normalize movement vector to prevent faster diagonal movement
            //_velocity = new Vector2(moveX, moveY).normalized;

            // Update animation parameters
            _isMoving = _velocity.magnitude > 0;
            _isAttacking = Input.GetMouseButton(0); // Left mouse button for attack

            // Set Animator parameters
            PlayerAnimator.SetBool("IsMoving", _isMoving);
            
            PlayerAnimator.SetFloat("MovementX", _velocity.x);
            PlayerAnimator.SetFloat("MovementY", _velocity.y);

            PlayerAnimator.SetBool("IsAttacking", _isAttacking);
            PlayerAnimator.SetBool("IsNormalAttack", _isAttacking);

            playerMoveDir.Dispose();
        }

        // FixedUpdate is called every fixed framerate frame, if the MonoBehaviour is enabled
        void FixedUpdate()
        {
            Movement();
        }

        // This method handles player movement and animation
        private void Movement()
        {
            // Update the player's linear velocity instead of the obsolete velocity property
            PlayerRigidbody.linearVelocity = new Vector2(_velocity.x, _velocity.y) * _movingSpeed;
        }

        // This method is called when the collider attached to this GameObject collides with another collider
        void OnCollisionEnter2D(Collision2D collision)
        {
            if (collision.gameObject.CompareTag("Wall"))
            {
                Debug.Log("Player collided with Entity!");

                // Calculate direction away from wall
                Vector2 pushDirection = collision.contacts[0].normal;

                // Apply a subtle manual pushback
                PlayerRigidbody.position += pushDirection * 0.05f; // Tweak 0.05f for feel
            }
        }
    }
}
