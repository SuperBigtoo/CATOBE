using Assets.Scripts.Entities;
using UnityEngine;

namespace Assets.Scripts.ScriptableObjects
{
    [CreateAssetMenu(menuName = "Scriptable Objects/Systems/Spawner/Mob Spawn Data")]
    public class MobSpawnDataSO : ScriptableObject
    {
        [field: SerializeField]
        [field: Range(1f, 10f)]
        public int Level { get; private set; } = 1;

        [field: SerializeField]
        public Vector3 SpawnPosition { get; private set; }

        [field: SerializeField]
        public CharacterBase MobPrefab { get; private set; }
    }
}
