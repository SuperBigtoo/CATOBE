using Assets.Scripts.Entities;
using Assets.Scripts.Entities.UnitComponents;
using UnityEngine;

namespace Assets.Scripts.ScriptableObjects
{
    [CreateAssetMenu(menuName = "Scriptable Objects/Systems/Spawner/Mob Spawn Data")]
    public class MobSpawnDataSO : ScriptableObject
    {
        //[field: SerializeField]
        //public int RespawnId { get; private set; } = IEntityRespawn<MonoBehaviour>.MOB_RESPAWN_ID_INVALID;

        [field: SerializeField]
        [field: Range(1f, 10f)]
        public int Level { get; private set; } = 1;

        [field: SerializeField]
        public Vector3 SpawnPosition { get; private set; }

        [field: SerializeField]
        public CharacterBase MobPrefab { get; private set; }
    }
}
