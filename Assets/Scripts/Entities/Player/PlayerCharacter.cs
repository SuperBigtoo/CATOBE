using Assets.Scripts.AudioScripts;
using Assets.Scripts.Entities.HostileMob;
using Assets.Scripts.Entities.UnitComponents;
using Assets.Scripts.Systems;
using Assets.Scripts.Systems.Spawners;
using System.Collections;
using UnityEngine;

namespace Assets.Scripts.Entities.Player
{
    public class PlayerCharacter : CharacterBase, IDamageable
    {
        [Header("InputSystem SO")]
        public GameInputReaderSO GameInputReader;
        private Vector2 _moveInput = Vector2.zero;

        //[Header("Attacker")]
        //[SerializeField] private CircleCollider2D _attackRangeCollider;
        //[SerializeField] private AudioClip _soundFXAttack;
        //[SerializeField] private LayerMask _targetLayerMask;
        //[SerializeField] private bool _isAttacking = false;
        //[SerializeField] private float _attackCooldownInterval = 0.5f;
        //[SerializeField] private float _attackDelayTime = 0.13f;
        //private WaitForSeconds _attackDelayWait;

        [Header("Attacker Component")]
        [SerializeField] private UnitAttacker _unitAttacker;

        public MobSpawner SlimeSpawner;

        protected override void Awake()
        {
            base.Awake();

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

            // Testing: Spawn a slime on right mouse button click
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

        // This method handles player movement and animation
        private void UpdateMovementInput()
        {
            if (_unitAttacker.IsAttacking)
            {
                // Prevent movement while attacking
                _rigidbody.linearVelocity = Vector2.zero;
                return;
            }

            isMoving = _moveInput.magnitude > 0;

            // Update the player's linear velocity instead of the obsolete velocity property
            _rigidbody.linearVelocity = new Vector2(_moveInput.x, _moveInput.y) * movingSpeed;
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
            if (!_unitAttacker.IsAttacking)
            {
                // Check for enemies in range and apply damage
                StartCoroutine(_unitAttacker.DoAttack());
                isMoving = false;
            }
        }

        #endregion

        #region IAttackerEntity Implementation
        //public CircleCollider2D AttackRangeCollider => _attackRangeCollider;
        //public bool IsAttacking => _isAttacking;

        //public IEnumerator DoAttack()
        //{
        //    // Set attacking state and trigger animation
        //    _isAttacking = true;
        //    _entityAnimator.SetTrigger("noah_attack_normal");
        //    SoundManagerSO.PlaySoundFXClip(_soundFXAttack, transform.position, 0.7f);

        //    // Use cached WaitForSeconds to avoid GC allocation
        //    yield return _attackDelayWait;

        //    // Use LayerMask to filter only enemy colliders (reduces iterations)
        //    Collider2D[] hitColliders = Physics2D.OverlapCircleAll(
        //        _attackRangeCollider.bounds.center,
        //        _attackRangeCollider.radius,
        //        _targetLayerMask
        //    );

        //    // Check each hit collider
        //    for (int i = 0; i < hitColliders.Length; i++)
        //    {
        //        // TryGetComponent is faster and avoids null checks
        //        if (hitColliders[i].TryGetComponent<EntityBase>(out var entity))
        //        {
        //            // Check if the hit collider is the entity's hitbox
        //            if (hitColliders[i] == entity.HitBoxCollider)
        //            {
        //                CalculateDamageTo(entity);
        //            }
        //        }
        //    }

        //    yield return new WaitForSeconds(_attackCooldownInterval); // Cooldown period
        //    _isAttacking = false;
        //}

        //public void CalculateDamageTo(EntityBase target)
        //{
        //    // Implement damage application logic here
        //    Debug.Log($"{EntityName} applied damage to {target.EntityName}");

        //    if (target is IDamageable damageableTarget)
        //    {
        //        damageableTarget.TakeDamage(10); // Example damage amount
        //        //SlimeSpawner.Release(target as CharacterBase); // For testing, release the slime back to the pool
        //    }  
        //}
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
