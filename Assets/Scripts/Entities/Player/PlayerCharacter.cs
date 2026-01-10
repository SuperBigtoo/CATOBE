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
    public class PlayerCharacter : EntityBase, IAttacker, IDamageable
    {
        [Header("InputSystem SO")]
        public GameInputReaderSO GameInputReader;
        private Vector2 _moveInput = Vector2.zero;

        //[Header("Movement")]
        //public CapsuleCollider2D playerCollider;
        //[SerializeField] private float _movingSpeed = 5f;
        //[SerializeField] private bool _isMoving;    

        [Header("Attacker")]
        [SerializeField] private CircleCollider2D playerAttackRange;
        [SerializeField] private AudioClip attackerSoundFX;
        [SerializeField] private LayerMask _targetLayerMask;
        [SerializeField] private bool _isAttacking = false;
        [SerializeField] private float _attackCooldownInterval = 0.5f;
        [SerializeField] private float _attackCooldownTimer = 0f;
        [SerializeField] private float _attackDelayTime = 0.13f;
        private WaitForSeconds _attackDelayWait; // Cache WaitForSeconds to avoid GC allocation each attack

        public MobSpawner SlimeSpawner;

        protected override void Awake()
        {
            base.Awake();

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
            _entityAnimator.SetBool("IsMoving", isMoving);
            _entityAnimator.SetFloat("MovementX", _moveInput.x);
            _entityAnimator.SetFloat("MovementY", _moveInput.y);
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
                _entityRigidbody.linearVelocity = Vector2.zero;
                return;
            }

            isMoving = _moveInput.magnitude > 0;

            // Update the player's linear velocity instead of the obsolete velocity property
            _entityRigidbody.linearVelocity = new Vector2(_moveInput.x, _moveInput.y) * movingSpeed;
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
            }
        }

        #endregion

        #region IAttackerEntity Implementation
        public IEnumerator DoAttack()
        {
            // Set attacking state and trigger animation
            _isAttacking = true;
            _entityAnimator.SetTrigger("noah_attack_normal");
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
                if (hitColliders[i].TryGetComponent<EntityBase>(out var entity))
                {
                    // Direct component check - slime's hitbox is on the slime itself
                    if (hitColliders[i] == entity.HitBoxCollider)
                    {
                        CalculateDamageTo(entity);
                    }
                }
            }
        }

        public void CalculateDamageTo(EntityBase target)
        {
            // Implement damage application logic here
            Debug.Log($"{EntityName} applied damage to {target.EntityName}");

            if (target is IDamageable damageableTarget)
            {
                damageableTarget.TakeDamage(10); // Example damage amount
                SlimeSpawner.Release(target as Slime); // For testing, release the slime back to the pool
            }  
        }

        public CircleCollider2D GetAttackRangeCollider()
        {
            return playerAttackRange;
        }

        #endregion

        #region IDamageable Implementation
        public void TakeDamage(int damageAmount)
        {
            // Implementation for taking damage
            // This could involve reducing health, playing hit animations, etc.
            Debug.Log($"{EntityName} takes {damageAmount} damage.");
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
