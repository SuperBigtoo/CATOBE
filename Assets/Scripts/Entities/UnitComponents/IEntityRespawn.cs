using UnityEngine;
using UnityEngine.Pool;

namespace Assets.Scripts.Entities.UnitComponents
{
    public interface IEntityRespawn<T> where T : MonoBehaviour
    {
        public const int MOB_SPAWN_ID_INVALID = -1;

        int SpawnTableIndex { get; }

        void SetPool(ObjectPool<T> objectPool);
    }
}
