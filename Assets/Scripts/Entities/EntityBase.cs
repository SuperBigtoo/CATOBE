using UnityEngine;

namespace Assets.Scripts.Entities
{
    /// <summary>
    /// Provides a base class for 2D game entities, encapsulating common components and properties such as rigidbody,
    /// colliders, and entity name.
    /// </summary>
    /// <remarks>Inherit from this class to implement custom entity behavior in Unity. The base class
    /// automatically initializes references to the Rigidbody2D and CapsuleCollider2D components attached to the
    /// GameObject. Ensure that the GameObject has at least two CapsuleCollider2D components for correct
    /// initialization.</remarks>
    public abstract class EntityBase : MonoBehaviour
    {
        // Base components
        protected Rigidbody2D _rigidbody;
        protected CapsuleCollider2D _colisionCollider;
        protected CapsuleCollider2D _hitBoxCollider;    

        public Rigidbody2D EntityRigidbody => _rigidbody;
        public CapsuleCollider2D CollisionCollider => _colisionCollider;
        public CapsuleCollider2D HitBoxCollider => _hitBoxCollider;
        public string EntityName { get; protected set; }

        protected virtual void Awake()
        {
            _rigidbody = GetComponent<Rigidbody2D>();        

            var CapsuleCollider = GetComponents<CapsuleCollider2D>();
            _colisionCollider = CapsuleCollider[0];
            _hitBoxCollider = CapsuleCollider[1];

            // Default initialization
            EntityName = gameObject.name;
        }
    }
}
