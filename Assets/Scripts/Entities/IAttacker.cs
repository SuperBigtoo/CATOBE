using System.Collections;
using UnityEngine;

namespace Assets.Scripts.Entities
{
    public interface IAttacker
    {
        IEnumerator DoAttack();

        void CalculateDamageTo(EntityBase target);

        CircleCollider2D GetAttackRangeCollider();
    }
}
