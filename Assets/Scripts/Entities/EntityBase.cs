using UnityEngine;

namespace Assets.Scripts.Entities
{
    /// <summary>
    /// Provides a base abstraction class for 2D game entities with common components and movement properties.
    /// </summary>
    /// <remarks>This class requires the GameObject to have Rigidbody2D, CapsuleCollider2D, and Animator
    /// components. It exposes references to these components and provides basic movement-related fields. Inherit from
    /// this class to implement specific entity behaviors.</remarks>  
    public abstract class EntityBase : MonoBehaviour
    {
        // Base components
        protected Rigidbody2D _entityRigidbody;
        protected CapsuleCollider2D _colisionCollider;
        protected Animator _entityAnimator;
        protected CapsuleCollider2D _hitBoxCollider;

        public Rigidbody2D EntityRigidbody => _entityRigidbody;
        public CapsuleCollider2D CollisionCollider => _colisionCollider;
        public CapsuleCollider2D HitBoxCollider => _hitBoxCollider;
        public string EntityName { get; protected set; }

        [Header("Movement")]
        public bool isAllowedToMove = true;
        public bool isMoving = false;
        public float movingSpeed = 1f;

        protected virtual void Awake()
        {
            _entityRigidbody = GetComponent<Rigidbody2D>();        
            _entityAnimator = GetComponent<Animator>();

            var CapsuleCollider = GetComponents<CapsuleCollider2D>();
            _colisionCollider = CapsuleCollider[0];
            _hitBoxCollider = CapsuleCollider[1];

            // Default initialization
            EntityName = gameObject.name;
        }
    }
}
