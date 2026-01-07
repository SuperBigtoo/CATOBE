using Assets.Scripts.AudioScripts;
using Assets.Scripts.Entities.HostileMob;
using Assets.Scripts.Systems;
using Assets.Scripts.Systems.Spawners;
using System.Collections;
using UnityEngine;

namespace Assets.Scripts.Entities.Player
{
    [RequireComponent(typeof(Rigidbody2D))]
    [RequireComponent(typeof(Animator))]
    public class PlayerCharacter : MonoBehaviour, IAttackerEntity
    {
        public Rigidbody2D PlayerRigidbody { get; private set; }
        public Animator PlayerAnimator { get; private set; }

        [Header("InputSystem SO")]
        public GameInputReaderSO GameInputReader;
        
        [Header("Movement")]
        public CapsuleCollider2D playerCollider;
        [SerializeField] private float _movingSpeed = 5f;
        [SerializeField] private bool _isMoving;
        private Vector2 _moveInput = Vector2.zero;

        [Header("Attacker")]
        [SerializeField] private CapsuleCollider2D playerHitBox;
        [SerializeField] private CircleCollider2D playerAttackRange;
        [SerializeField] private AudioClip attackerSoundFX;
        [SerializeField] private LayerMask _targetLayerMask;
        [SerializeField] private bool _isAttacking = false;
        [SerializeField] private float _attackCooldownInterval = 0.5f;
        [SerializeField] private float _attackCooldownTimer = 0f;
        [SerializeField] private float _attackDelayTime = 0.13f;
        private WaitForSeconds _attackDelayWait; // Cache WaitForSeconds to avoid GC allocation each attack

        public MobSpawner SlimeSpawner;

        void Awake()
        {
            PlayerRigidbody = GetComponent<Rigidbody2D>();
            PlayerAnimator = GetComponent<Animator>();

            // Cache the WaitForSeconds object
            _attackDelayWait = new WaitForSeconds(_attackDelayTime);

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

            if (Input.GetMouseButtonDown(1))
            {
                SlimeSpawner.Get(); // Spawn a slime for testing
            }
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
                // Check for enemies in range and apply damage
                StartCoroutine(DoAttack());

                //SlimeSpawner.Pool.Get(); // Spawn a slime for testing
            }
        }

        #endregion

        #region IAttackerEntity Implementation

        public IEnumerator DoAttack()
        {
            _isAttacking = true;
            PlayerAnimator.SetTrigger("noah_attack_normal");
            SoundManagerSO.PlaySoundFXClip(attackerSoundFX, transform.position, 0.7f);

            // Use cached WaitForSeconds to avoid GC allocation
            yield return _attackDelayWait;

            // Use LayerMask to filter only enemy colliders (reduces iterations)
            Collider2D[] hitColliders = Physics2D.OverlapCircleAll(
                playerAttackRange.bounds.center,
                playerAttackRange.radius,
                _targetLayerMask
            );

            for (int i = 0; i < hitColliders.Length; i++)
            {
                // TryGetComponent is faster and avoids null checks
                if (hitColliders[i].TryGetComponent<IAttackerEntity>(out var mobEntity))
                {
                    // Direct component check - slime's hitbox is on the slime itself
                    if (hitColliders[i] == mobEntity.GetHitBoxCollider())
                    {
                        ApplyDamageTo(mobEntity);
                    }
                }
            }
        }

        public void ApplyDamageTo(IAttackerEntity target)
        {
            // Implement damage application logic here
            Debug.Log($"{gameObject.name} applied damage to {target.GetAttackerName()}");
            SlimeSpawner.Release(target as Slime); // For testing, release the slime back to the pool
        }

        public CapsuleCollider2D GetHitBoxCollider()
        {
            return playerHitBox;
        }

        public CircleCollider2D GetAttackRangeCollider()
        {
            return playerAttackRange;
        }

        public string GetAttackerName()
        {
            return gameObject.name;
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
