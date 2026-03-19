using Assets.Scripts.PropertyDrawers;
using Assets.Scripts.Services;
using Assets.Scripts.Systems.Spawners;
using UnityEngine;
using VContainer;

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

        // DI logger reference
        private ILoggerService _logger;
        private SpawnerManager _spawnerManager;

        void Awake()
        {
            e_Character = GetComponent<CharacterBase>();
        }

        [Inject]
        public void Construct(ILoggerService logger, SpawnerManager spawnerManager)
        {
            _logger = logger;
            _spawnerManager = spawnerManager;
        }

        public void SetSpawner(IObjectSpawner<CharacterBase> objectSpawner)
        {
            _objectSpawner = objectSpawner;
        }

        public void Despawn()
        {
            if (_objectSpawner == null)
            {
                _logger.Log(LoggerType.UnitRespawner, $"UnitRespawner on {gameObject.name} does not have a spawner reference. Adding to waitlistmob in SpawnerManager.", this);
                _spawnerManager.AddToWaitlist(e_Character);
                return;
            }

            _objectSpawner.Release(e_Character);
        }
    }
}
