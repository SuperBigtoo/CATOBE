using Assets.Scripts.Systems.Spawners;
using UnityEngine;
using UnityEngine.Pool;

namespace Assets.Scripts.Entities.UnitComponents
{
    public interface IEntityRespawn<T> where T : MonoBehaviour
    {
        public const int MOB_RESPAWN_ID_INVALID = -1;

        int RespawnId { get; }
        string SpawnerId { get; }

        void SetSpawner(IObjectSpawner<T> objectSpawner);

        void Despawn();
    }
}
