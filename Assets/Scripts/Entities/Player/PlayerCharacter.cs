using Assets.Scripts.AudioScripts;
using Assets.Scripts.Entities.HostileMob;
using Assets.Scripts.Entities.UnitComponents;
using Assets.Scripts.Systems;
using Assets.Scripts.Systems.Spawners;
using UnityEngine;

namespace Assets.Scripts.Entities.Player
{
    public class PlayerCharacter : CharacterBase, IDamageable
    {
        [Header("PlayerCharacter Setting")]

        [Header("Attacker Component")]
        [SerializeField] private UnitAttacker _unitAttacker;

        // Local variables
        private GameInputReaderSO _inputReader;
        private Vector2 _moveInput = Vector2.zero;

        protected override void Awake()
        {
            base.Awake();

            PlayerManager.Instance.RegisterPlayer(this);

            _inputReader = PlayerManager.Instance.InputReader;
        }

        void OnEnable()
        {
            SubscribeGameInputEvent();
        }

        // Called once after OnApplicationQuit() but before OnDestroy()
        void OnDisable()
        {
            UnsubscribeGameInputEvent();
        }

        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
            _inputReader.EnableInput();
        }

        // Update is called once per frame
        void Update()
        {
            UpdateAnimation();

            // Temporary testing code to spawn a slime when space is pressed
            if (Input.GetKeyDown(KeyCode.Space))
            {
                SpawnerManager.Instance.MobSpawnerList[0].Get();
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
            _inputReader.OnMoveEvent += OnMove;
            _inputReader.OnAttackEvent += OnAttack;
            _inputReader.OntargetSelectEvent += OnTargetSelect;
        }

        private void UnsubscribeGameInputEvent()
        {
            _inputReader.OnMoveEvent -= OnMove;
            _inputReader.OnAttackEvent -= OnAttack;
            _inputReader.OntargetSelectEvent -= OnTargetSelect;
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

        private void OnTargetSelect()
        {
            PlayerManager.Instance.TrySelectTargetEntity();
        }     
        #endregion

        #region IDamageable Implementation
        public bool IsAllowDamage { get; set; } = true;

        public void TakeDamage(int damageAmount)
        {
            // Implementation for taking damage
            // This could involve reducing health, playing hit animations, etc.
            //Debug.Log($"{EntityName} takes {damageAmount} damage.");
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
