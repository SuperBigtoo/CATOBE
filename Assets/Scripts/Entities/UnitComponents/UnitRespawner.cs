using Assets.Scripts.PropertyDrawers;
using Assets.Scripts.Systems.Spawners;
using UnityEngine;
using UnityEngine.Pool;

namespace Assets.Scripts.Entities.UnitComponents
{
    [RequireComponent(typeof(CharacterBase))]
    public class UnitRespawner : MonoBehaviour, IEntityRespawn<CharacterBase>
    {
        // Mob character reference
        CharacterBase e_Character;

        // Spawner reference
        private IObjectSpawner<CharacterBase> _objectSpawner;

        [field: SerializeField, ReadOnly]
        public int RespawnId { get; set; } = IEntityRespawn<CharacterBase>.MOB_RESPAWN_ID_INVALID;

        [field: SerializeField, ReadOnly]
        public string SpawnerId { get; set; }

        void Awake()
        {
            e_Character = GetComponent<CharacterBase>();
        }

        public void SetSpawner(IObjectSpawner<CharacterBase> objectSpawner)
        {
            _objectSpawner = objectSpawner;
        }

        public void Despawn()
        {
            if (_objectSpawner == null)
            {
                Debug.LogWarning($"UnitRespawner on {gameObject.name} does not have a spawner reference. Adding to waitlistmob in SpawnerManager.");
                e_Character.gameObject.SetActive(false);
                SpawnerManager.Instance.AddToWaitlist(e_Character);
                return;
            }

            _objectSpawner.Release(e_Character);
        }
    }
}
