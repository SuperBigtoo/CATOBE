using UnityEngine;
using UnityEngine.Pool;

namespace Assets.Scripts.Entities
{
    public interface IEntitySpawning
    {
        public const int MOB_SPAWN_ID_INVALID = -1;

        int SpawnTableIndex { get; }

        void SetPool<T>(ObjectPool<T> objectPool) where T : MonoBehaviour;
    }
}
