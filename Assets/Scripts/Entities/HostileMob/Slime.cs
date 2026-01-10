using Assets.Scripts.AudioScripts;
using Assets.Scripts.Entities.Player;
using Assets.Scripts.PathFinding.DOTS_PathFinding;
using System.Collections;
using System.Linq;
using UnityEngine;

namespace Assets.Scripts.Entities.HostileMob
{
    [RequireComponent(typeof(UnitPathfinder))]
    [RequireComponent(typeof(UnitRespawner))]
    public class Slime : CharacterBase, IAttacker, IDamageable
    {
        [Header("Attacker")]
        [SerializeField] private CircleCollider2D slimeAttackRange;
        [SerializeField] private AudioClip attackerSoundFX;
        [SerializeField] private LayerMask _targetLayerMask;
        [SerializeField] private bool _isAttacking = false;
        [SerializeField] private float _attackCooldownInterval = 1.5f;
        [SerializeField] private float _attackDelayTime = 0.2f;
        private WaitForSeconds _attackDelayWait;

        // Pathfindinr component
        private UnitPathfinder _unitPathfinder;

        // Respawner component
        private UnitRespawner _unitRespawner;

        // Awake is called when the script instance is being loaded before any Start functions
        protected override void Awake()
        {
            base.Awake();

            // Pathfinding component
            _unitPathfinder = GetComponent<UnitPathfinder>();

            // Respawner component
            _unitRespawner = GetComponent<UnitRespawner>();

            // Attacker setup
            _attackDelayWait = new WaitForSeconds(_attackDelayTime);
        }

        void OnEnable()
        {
            //Debug.Log($"{gameObject.name} spawned with SpawnIndexTable: {SpawnIndexTable} (OnEnable)");
        }

        void OnDisable()
        {
            //Debug.Log($"{gameObject.name} spawned with SpawnIndexTable: {SpawnIndexTable} (OnEnable)");
            ClearLocalPathfinder();
        }

        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
            //Debug.Log($"{gameObject.name} spawned with SpawnIndexTable: {SpawnIndexTable} (Start)");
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
           
            _unitPathfinder.CalculatePathFinding(player.CollisionCollider.bounds.center.x, player.CollisionCollider.bounds.center.y);
            _unitPathfinder.CopyPathIfReady();
        }

        void FixedUpdate()
        {
            if (!isAllowedToMove || _isAttacking)
            {
                // Stop movement while attacking
                _rigidbody.linearVelocity = Vector2.zero;
                return;
            }

            _unitPathfinder.PathFollowMoving(movingSpeed);
        }

        #region IAttackerEntity Implementation
        public IEnumerator DoAttack()
        {
            _isAttacking = true;
            _entityAnimator.SetTrigger("slime_attack");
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
                if (hitCollider.TryGetComponent<EntityBase>(out var entity))
                {
                    // Check if the collider is the player's specific hitbox
                    if (hitCollider == entity.HitBoxCollider)
                    {
                        //Debug.Log($"{gameObject.name} attack hit: {entity.GetAttackerName()}");
                        // TODO: Apply damage to the player here
                        CalculateDamageTo(entity);
                    }
                }
            }

            yield return new WaitForSeconds(_attackCooldownInterval); // Cooldown period
            _isAttacking = false;
        }

        public void CalculateDamageTo(EntityBase target)
        {
            // Implementation for applying damage to the target entity
            // This could involve reducing health, triggering effects, etc.
            Debug.Log($"{EntityName} applies damage to {target.EntityName}");

            if (target is IDamageable damageableTarget)
            {
                damageableTarget.TakeDamage(10); // Example damage amount
            }
        }

        public CircleCollider2D GetAttackRangeCollider()
        {
            return slimeAttackRange;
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

        // This method is called by the Object Pool to set the pool reference
        //public void SetPool<T>(ObjectPool<T> objectPool) where T : MonoBehaviour
        //{
        //    _pool = objectPool as ObjectPool<Slime>;
        //}

        public void ClearLocalPathfinder()
        {
            isAllowedToMove = true;
            _isAttacking = false;
            _unitPathfinder.ClearLocalPath();
        }
    }
}