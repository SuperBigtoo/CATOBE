using Assets.Scripts.AudioScripts;
using Assets.Scripts.Entities.Player;
using Assets.Scripts.PathFinding.DOTS_PathFinding;
using System.Collections;
using System.Linq;
using UnityEngine;
using UnityEngine.Pool;

namespace Assets.Scripts.Entities.HostileMob
{
    [RequireComponent(typeof(Rigidbody2D))]
    [RequireComponent(typeof(CapsuleCollider2D))]
    [RequireComponent(typeof(Animator))]
    [RequireComponent(typeof(UnitPathfinder))]
    public class Slime : MonoBehaviour, IAttackerEntity, IEntitySpawning
    {
        [Header("Movement")]
        public bool isAllowedToMove = false;
        public float movingSpeed = 1f;
        public bool isMoving;

        private CapsuleCollider2D _slimeColisionCollider;
        private Rigidbody2D _slimeRigidbody;
        private Animator _slimeAnimator;

        [Header("Attacker")]
        [SerializeField] private CapsuleCollider2D slimeHitBox;
        [SerializeField] private CircleCollider2D slimeAttackRange;
        [SerializeField] private AudioClip attackerSoundFX;
        [SerializeField] private LayerMask _targetLayerMask;
        [SerializeField] private bool _isAttacking = false;
        [SerializeField] private float _attackCooldownInterval = 1.5f;
        [SerializeField] private float _attackDelayTime = 0.2f;
        private WaitForSeconds _attackDelayWait;

        // Pathfinding variables
        private UnitPathfinder _unitPathfinder;

        // Spawner reference
        private ObjectPool<Slime> _pool;

        [field: SerializeField] public int SpawnIndexTable { get; set; }

        // Awake is called when the script instance is being loaded before any Start functions
        void Awake()
        {
            _slimeRigidbody = GetComponent<Rigidbody2D>();
            _slimeColisionCollider = GetComponent<CapsuleCollider2D>();
            _slimeAnimator = GetComponent<Animator>();
            _unitPathfinder = GetComponent<UnitPathfinder>();

            _attackDelayWait = new WaitForSeconds(_attackDelayTime);
        }

        void OnEnable()
        {
            Debug.Log($"{gameObject.name} spawned with SpawnIndexTable: {SpawnIndexTable} (OnEnable)");
        }

        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
            Debug.Log($"{gameObject.name} spawned with SpawnIndexTable: {SpawnIndexTable} (Start)");
        }

        // Update is called once per frame
        void Update()
        {
            var player = FindObjectsByType<PlayerCharacter>(FindObjectsSortMode.None).FirstOrDefault();
            if (player == null)
            {
                Debug.LogWarning("No PlayerCharacter found in the scene.");
                return;
            }

            // Simple distance check to decide between moving and attacking
            float distanceToPlayer = Vector2.Distance(transform.position, player.transform.position);
            if (distanceToPlayer <= slimeAttackRange.radius && !_isAttacking)
            {
                StartCoroutine(DoAttack());
            }

            if (!isAllowedToMove)
                return;
           
            _unitPathfinder.CalculatePathFinding(player.playerCollider.bounds.center.x, player.playerCollider.bounds.center.y);
            _unitPathfinder.CopyPathIfReady();
        }

        void FixedUpdate()
        {
            if (!isAllowedToMove || _isAttacking)
            {
                // Stop movement while attacking
                _slimeRigidbody.linearVelocity = Vector2.zero;
                return;
            }

            _unitPathfinder.PathFollowMoving(movingSpeed);
        }

        #region IAttackerEntity Implementation

        public IEnumerator DoAttack()
        {
            _isAttacking = true;
            _slimeAnimator.SetTrigger("slime_attack");
            SoundManagerSO.PlaySoundFXClip(attackerSoundFX, transform.position, 0.7f);

            yield return _attackDelayWait; // Wait for the attack animation to reach the impact frame

            // Check for overlap with the player's hitbox
            Collider2D[] hitColliders = Physics2D.OverlapCircleAll(
                slimeAttackRange.bounds.center,
                slimeAttackRange.radius,
                _targetLayerMask
            );

            foreach (var hitCollider in hitColliders)
            {
                if (hitCollider.TryGetComponent<IAttackerEntity>(out var entity))
                {
                    // Check if the collider is the player's specific hitbox
                    if (hitCollider == entity.GetHitBoxCollider())
                    {
                        //Debug.Log($"{gameObject.name} attack hit: {entity.GetAttackerName()}");
                        // TODO: Apply damage to the player here
                    }
                }
            }

            yield return new WaitForSeconds(_attackCooldownInterval); // Cooldown period
            _isAttacking = false;
        }

        public void ApplyDamageTo(IAttackerEntity target)
        {
            // Implementation for applying damage to the target entity
            // This could involve reducing health, triggering effects, etc.
            Debug.Log($"{gameObject.name} applies damage to {target.GetAttackerName()}");
        }

        public CapsuleCollider2D GetHitBoxCollider()
        {
            return slimeHitBox;
        }

        public CircleCollider2D GetAttackRangeCollider()
        {
            return slimeAttackRange;
        }

        public string GetAttackerName()
        {
            return gameObject.name;
        }

        #endregion

        // This method is called by the Object Pool to set the pool reference
        public void SetPool<T>(ObjectPool<T> objectPool) where T : MonoBehaviour
        {
            _pool = objectPool as ObjectPool<Slime>;
        }

        public void ResetPathfinder()
        {
            isAllowedToMove = true;
            _isAttacking = false;
            _unitPathfinder.ResetPathfinder();
        }
    }
}