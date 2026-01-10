using UnityEngine;

namespace Assets.Scripts.Entities
{
    /// <summary>
    /// Provides a base class for 2D game entities with common components and properties.
    /// </summary>
    /// <remarks>This abstract class is intended to be inherited by specific entity types in a Unity 2D game.
    /// It initializes and exposes references to key physics and collision components, such as Rigidbody2D and
    /// CapsuleCollider2D, to facilitate consistent entity behavior. Derived classes can override initialization logic
    /// as needed.</remarks>
    public abstract class EntityBase : MonoBehaviour
    {
        // Base components
        protected Rigidbody2D _rigidbody;
        protected CapsuleCollider2D _colisionCollider;   
        protected CapsuleCollider2D _hitBoxCollider;    

        public string EntityName { get; protected set; }
        public Rigidbody2D EntityRigidbody => _rigidbody;
        public CapsuleCollider2D CollisionCollider => _colisionCollider;
        public CapsuleCollider2D HitBoxCollider => _hitBoxCollider;    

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
