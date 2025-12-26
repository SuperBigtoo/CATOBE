using Assets.Scripts.AudioScripts;
using Assets.Scripts.Systems;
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

        [Header("InputSystem SO")]
        public GameInputReaderSO GameInputReader;

        [Header("Audio")]
        public AudioClip PlayerAttackSoundFX;

        [Header("Movement")]      
        [SerializeField] private float _movingSpeed = 5f;
        [SerializeField] private bool _isMoving;
        private Vector2 _moveInput = Vector2.zero;

        [Header("Attack")]
        [SerializeField] private bool _isAttacking = false;
        [SerializeField] private float _attackCooldownInterval = 0.5f;
        [SerializeField] private float _attackCooldownTimer = 0f;

        void Awake()
        {
            PlayerBoxCollider = GetComponent<CapsuleCollider2D>();
            PlayerRigidbody = GetComponent<Rigidbody2D>();
            PlayerAnimator = GetComponent<Animator>();

            if (GameInputReader == null)
            {
                Debug.LogError("GameInputReader is not assigned!");
            }
        }

        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
            GameInputReader.EnableInput();
        }

        void OnEnable()
        {
            SubscribeGameInputEvent();
        }

        void OnDisable()
        {
            UnsubscribeGameInputEvent();
        }

        // Update is called once per frame
        void Update()
        {
            UpdateAnimation();
            UpdateAttackCooldown();
        }

        // FixedUpdate is called every fixed framerate frame, if the MonoBehaviour is enabled
        void FixedUpdate()
        {
            UpdateMovementInput();
        }

        #region Update Methods
        // This method updates the player's animation based on movement and attack states
        private void UpdateAnimation()
        {
            // Update animation parameters
            PlayerAnimator.SetBool("IsMoving", _isMoving);
            PlayerAnimator.SetFloat("MovementX", _moveInput.x);
            PlayerAnimator.SetFloat("MovementY", _moveInput.y);
        }

        private void UpdateAttackCooldown()
        {
            if (_isAttacking)
            {
                _attackCooldownTimer += Time.deltaTime;
                if (_attackCooldownTimer >= _attackCooldownInterval)
                {
                    _isAttacking = false;
                    _attackCooldownTimer = 0f;
                }
            }
        }

        // This method handles player movement and animation
        private void UpdateMovementInput()
        {
            if (_isAttacking)
            {
                // Prevent movement while attacking
                PlayerRigidbody.linearVelocity = Vector2.zero;
                return;
            }

            _isMoving = _moveInput.magnitude > 0;

            // Update the player's linear velocity instead of the obsolete velocity property
            PlayerRigidbody.linearVelocity = new Vector2(_moveInput.x, _moveInput.y) * _movingSpeed;
        }
        #endregion

        #region Game Input Event Subscription
        private void SubscribeGameInputEvent()
        {
            GameInputReader.OnMoveEvent += OnMove;
            GameInputReader.OnAttackEvent += OnAttack;
        }

        private void UnsubscribeGameInputEvent()
        {
            GameInputReader.OnMoveEvent -= OnMove;
            GameInputReader.OnAttackEvent -= OnAttack;
        }

        private void OnMove(Vector2 direction)
        {
            _moveInput = direction.normalized;
        }

        private void OnAttack()
        {
            if (!_isAttacking)
            {
                _isAttacking = true;
                PlayerAnimator.SetTrigger("noah_attack_normal");

                SoundManagerSO.PlaySoundFXClip(PlayerAttackSoundFX, transform.position, 0.7f);
            }
        }
        #endregion

        // This method is called when the collider attached to this GameObject collides with another collider
        void OnCollisionEnter2D(Collision2D collision)
        {
            //if (collision.gameObject.CompareTag("Wall"))
            //{
            //    Debug.Log("Player collided with Entity!");

            //    // Calculate direction away from wall
            //    Vector2 pushDirection = collision.contacts[0].normal;

            //    // Apply a subtle manual pushback
            //    PlayerRigidbody.position += pushDirection * 0.05f; // Tweak 0.05f for feel
            //}
        }
    }
}
