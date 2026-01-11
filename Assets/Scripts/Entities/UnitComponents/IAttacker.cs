using System.Collections;
using UnityEngine;

namespace Assets.Scripts.Entities.UnitComponents
{
    public interface IAttacker
    {
        public CircleCollider2D AttackRangeCollider { get; }

        public bool IsAttacking { get; }

        IEnumerator DoAttack();

        void CalculateDamageTo(EntityBase target);
    }
}
