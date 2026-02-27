using Assets.Scripts.PropertyDrawers;
using UnityEngine;

namespace Assets.Scripts.Entities
{
    /// <summary>
    /// Serves as the abstract base class for all character entities, providing common functionality such as movement
    /// control and animation handling.
    /// </summary>
    /// <remarks>Inherit from this class to implement specific character behaviors. This class exposes
    /// properties and fields for managing movement and animation, and should be extended to define character-specific
    /// logic.</remarks>
    public abstract class CharacterBase : EntityBase
    {
        [Header("CharacterBase Setting")]
        [SerializeField]
        protected Animator _entityAnimator;
        public Animator EntityAnimator => _entityAnimator;

        [Header("Movement")]
        public bool isAllowedToMove = true;
        [ReadOnly] public bool isMoving = false;
        public float movingSpeed = 1f;

        protected override void Awake()
        {
            base.Awake();

            _entityAnimator = GetComponent<Animator>();
        }
    }
}
