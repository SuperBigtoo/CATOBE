using System.Collections;
using UnityEngine;

namespace Assets.Scripts.Entities
{
    /// <summary>
    /// Defines the contract for an entity capable of performing attacks within a 2D environment.
    /// </summary>
    /// <remarks>Implementations of this interface provide mechanisms for executing attack actions, retrieving
    /// the entity's attack range and hit box colliders, and obtaining the attacker's name. This interface is typically
    /// used in game development scenarios to represent characters or objects that can initiate attacks and interact
    /// with collision systems.</remarks>
    public interface IAttackerEntity
    {
        IEnumerator DoAttack();

        void ApplyDamageTo(IAttackerEntity target);

        CapsuleCollider2D GetHitBoxCollider();

        CircleCollider2D GetAttackRangeCollider();

        string GetAttackerName();
    }
}
