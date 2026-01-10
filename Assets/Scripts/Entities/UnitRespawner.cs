using Assets.Scripts.PropertyDrawers;
using UnityEngine;
using UnityEngine.Pool;

namespace Assets.Scripts.Entities
{
    public class UnitRespawner : MonoBehaviour, IEntityRespawn<EntityBase>
    {
        // Spawner reference
        private ObjectPool<EntityBase> _pool;

        [field: SerializeField, ReadOnly]
        public int SpawnTableIndex { get; set; } = IEntityRespawn<EntityBase>.MOB_SPAWN_ID_INVALID;

        public void SetPool(ObjectPool<EntityBase> objectPool)
        {
            _pool = objectPool;
        }
    }
}
