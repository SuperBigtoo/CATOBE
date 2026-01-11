using Assets.Scripts.PropertyDrawers;
using UnityEngine;
using UnityEngine.Pool;

namespace Assets.Scripts.Entities.UnitComponents
{
    public class UnitRespawner : MonoBehaviour, IEntityRespawn<CharacterBase>
    {
        // Spawner reference
        private ObjectPool<CharacterBase> _pool;

        [field: SerializeField, ReadOnly]
        public int SpawnTableIndex { get; set; } = IEntityRespawn<CharacterBase>.MOB_SPAWN_ID_INVALID;

        public void SetPool(ObjectPool<CharacterBase> objectPool)
        {
            _pool = objectPool;
        }
    }
}
