using Assets.Scripts.Entities.Player;
using Assets.Scripts.Entities.UnitComponents;
using Assets.Scripts.Services;
using UnityEngine;
using VContainer;

namespace Assets.Scripts.Entities.HostileMob
{
    public class Slime : CharacterBase, IDamageable
    {
        [Header("Slime Setting")]
        // Pathfindinr component
        [Header("Pathfinder Component")]
        [SerializeField] private UnitPathfinder _unitPathfinder;

        // Respawner component
        [Header("Respawner Component")]
        [SerializeField] private UnitRespawner _unitRespawner;

        // Attacker component
        [Header("Attacker Component")]
        [SerializeField] private UnitAttacker _unitAttacker;

        // DI references
        private ILoggerService _logger;
        private PlayerManager _playerManager;

        // Awake is called when the script instance is being loaded before any Start functions
        protected override void Awake()
        {
            base.Awake();

            // Component references
            _unitPathfinder = GetComponent<UnitPathfinder>();
            _unitRespawner = GetComponent<UnitRespawner>();
            _unitAttacker = GetComponent<UnitAttacker>();
        }

        // VContainer will automatically call this method and provide needed Managers
        [Inject]
        public void Construct(ILoggerService logger, PlayerManager playerManager)
        {
            _logger = logger;
            _playerManager = playerManager;
        }

        void OnEnable()
        {
            //Debug.Log($"{gameObject.name} spawned with SpawnIndexTable: {SpawnIndexTable} (OnEnable)");
        }

        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
            //Debug.Log($"{gameObject.name} spawned with SpawnIndexTable: {SpawnIndexTable} (Start)");
        }

        void OnDisable()
        {
            //Debug.Log($"{gameObject.name} spawned with SpawnIndexTable: {SpawnIndexTable} (OnEnable)");
            ClearLocalPathfinder();
        }

        // Update is called once per frame
        void Update()
        {
            var player = _playerManager?.PlayerCharacter;

            if (player == null)
            {
                _logger.Log(LoggerType.Entity, "No PlayerCharacter found in the scene.", this);
                return;
            }

            // Simple distance check to decide between moving and attacking
            {
                if (_unitAttacker.CheckIfTargetInRange(player, _unitAttacker.AttackRangeCollider) && !_unitAttacker.IsAttacking)
                {
                    StartCoroutine(_unitAttacker.DoAttack());
                    isMoving = false;
                }
            }

            if (!isAllowedToMove)
                return;

            _unitPathfinder.CalculatePathFinding(player.CollisionCollider.bounds.center.x, player.CollisionCollider.bounds.center.y);
            _unitPathfinder.CopyPathIfReady();
        }

        void FixedUpdate()
        {
            if (!isAllowedToMove || _unitAttacker.IsAttacking)
            {
                // Stop movement while attacking
                _rigidbody.linearVelocity = Vector2.zero;
                return;
            }

            _unitPathfinder.PathFollowMoving(movingSpeed);
        }

        #region IDamageable Implementation
        public bool IsAllowDamage { get; set; } = true;

        public void TakeDamage(int damageAmount)
        {
            // Implementation for taking damage
            // This could involve reducing health, playing hit animations, etc.
            //Debug.Log($"{EntityName} takes {damageAmount} damage.");
            _unitRespawner.Despawn();
        }
        #endregion

        public void ClearLocalPathfinder()
        {
            isAllowedToMove = true;
            _unitAttacker.IsAttacking = false;
            _unitPathfinder.ClearLocalPath();
        }
    }
}