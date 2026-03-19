using Assets.Scripts.AudioScripts;
using Assets.Scripts.PropertyDrawers;
using Assets.Scripts.Services;
using System.Collections;
using UnityEngine;
using VContainer;

namespace Assets.Scripts.Entities.UnitComponents
{
    [RequireComponent(typeof(Animator))]
    [RequireComponent(typeof(CircleCollider2D))]
    public class UnitAttacker : MonoBehaviour, IAttacker
    {
        private Animator _entityAnimator;

        [Header("Attacker")]
        [SerializeField] private CircleCollider2D _attackRangeCollider;
        [SerializeField] private LayerMask _targetLayerMask;
        [SerializeField, ReadOnly] private bool _isAttacking = false;
        private WaitForSeconds _attackDelayWait;

        [Header("Normal Attack")]
        [SerializeField] private string _animationName = "attack_normal";
        [SerializeField] private AudioClip _soundFXAttackClip;
        [SerializeField] private float _soundFXAttackVolume = 0.7f;
        [SerializeField] private float _attackDelayTime = 0f;
        [SerializeField] private float _attackCooldownInterval = 0f;

        // DI logger reference
        private ILoggerService _logger;

        void Awake()
        {
            _entityAnimator = GetComponent<Animator>();
            _attackRangeCollider = GetComponent<CircleCollider2D>();

            // Cache the WaitForSeconds object
            _attackDelayWait = new WaitForSeconds(_attackDelayTime);
        }

        [Inject]
        public void Construct(ILoggerService logger)
        {
            _logger = logger;
        }

        public CircleCollider2D AttackRangeCollider
        {
            get => _attackRangeCollider;
            private set => _attackRangeCollider = value;
        }

        public bool IsAttacking
        {
            get => _isAttacking;
            set => _isAttacking = value;
        }

        public bool CheckIfTargetInRange(EntityBase target, CircleCollider2D attackRangeCollider)
        {
            float distanceToTarget = Vector2.Distance(transform.position, target.transform.position);
            return distanceToTarget <= attackRangeCollider.radius;
        }

        public IEnumerator DoAttack()
        {
            // Set attacking state and trigger animation
            _isAttacking = true;
            _entityAnimator.SetTrigger(_animationName);
            SoundManagerSO.PlaySoundFXClip(_soundFXAttackClip, transform.position, _soundFXAttackVolume);

            yield return _attackDelayWait; // Wait for the attack animation to reach the impact frame

            // Use LayerMask to filter only target colliders (reduces iterations)
            Collider2D[] hitColliders = Physics2D.OverlapCircleAll(
                _attackRangeCollider.bounds.center,
                _attackRangeCollider.radius,
                _targetLayerMask
            );

            // Check each hit collider
            foreach (var hitCollider in hitColliders)
            {
                // TryGetComponent is faster and avoids null checks
                if (hitCollider.TryGetComponent<EntityBase>(out var entity))
                {
                    // Check if the hit collider is the entity's hitbox
                    if (hitCollider == entity.HitBoxCollider)
                    {
                        _logger.Log(LoggerType.UnitAttacker, $"{gameObject.name} attack hit: {entity.EntityName}", this);
                        CalculateDamageTo(entity);
                    }
                }
            }

            yield return new WaitForSeconds(_attackCooldownInterval); // Cooldown period
            _isAttacking = false;
        }

        public void CalculateDamageTo(EntityBase target)
        {
            _logger.Log(LoggerType.UnitAttacker, $"{gameObject.name} applies damage to {target.EntityName}", this);

            // Check if the target implements IDamageable and apply damage
            if (target is IDamageable damageableTarget)
            {
                damageableTarget.TakeDamage(10); // Example damage amount
            }
        }
    }
}
