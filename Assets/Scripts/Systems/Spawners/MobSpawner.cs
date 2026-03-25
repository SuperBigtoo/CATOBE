using Assets.Scripts.Entities;
using Assets.Scripts.Entities.UnitComponents;
using Assets.Scripts.ScriptableObjects;
using Assets.Scripts.Services;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;
using VContainer;
using VContainer.Unity;

namespace Assets.Scripts.Systems.Spawners
{
    // Spanwer that uses Object Pooling to manage mob instances
    public class MobSpawner : MonoBehaviour, IObjectSpawner<CharacterBase>
    {
        [Header("Mob Spawner Settings")]
        [SerializeField] private string _spawnerName;
        [SerializeField] private string _spawnerId;
        [SerializeField] private MobSpawnDataListSO _mobSpawnDataList;
        public const string MobSpawningFieldName = nameof(_mobSpawnDataList);

        private int _currentSpawnIndex = 0;
        private ObjectPool<CharacterBase> _pool;
        private HashSet<GameObject> _registryObjects; // The Registry: Only objects in this list are allowed back in

        // The DI Container
        private IObjectResolver _objectResolver;

        // Logger for debugging and warnings
        private ILoggerService _logger;

        void Awake()
        {
            int size = _mobSpawnDataList.Count;

            _registryObjects = new HashSet<GameObject>();

            _pool = new ObjectPool<CharacterBase>(
                createFunc: OnCreateObject,
                actionOnGet: OnGetObject,
                actionOnRelease: OnReleaseObject,
                actionOnDestroy: OnDestroyObject,
                collectionCheck: false,
                defaultCapacity: size,
                maxSize: size
            );
        }

        [Inject]
        public void Construct(IObjectResolver objectResolver, ILoggerService logger)
        {
            _objectResolver = objectResolver;
            _logger = logger;
        }

        void Start() { }

        void OnDisable()
        {
            // Clean up the pool when the spawner is disabled
            _pool.Clear();
            _registryObjects.Clear();
        }

        public CharacterBase OnCreateObject()
        {
            if (_currentSpawnIndex >= _mobSpawnDataList.Count)
            {
                _logger.LogWarning(LoggerType.Environment, "Again!! All mobs have been spawned from the spawning table.", this);
                return null;
            }

            // Get mob data from the spawning table
            var mobData = _mobSpawnDataList.GetMobSpawnData(_currentSpawnIndex);

            // Create a new instance of the Slime prefab
            var entity = _objectResolver.Instantiate(mobData.MobPrefab, mobData.SpawnPosition, Quaternion.identity);

            if (entity.TryGetComponent<UnitRespawner>(out var unitRespawner))
            {
                // assign the spawner reference
                unitRespawner.RespawnId = _currentSpawnIndex;
                unitRespawner.SpawnerId = _spawnerId;
                unitRespawner.SetSpawner(this);
            }

            entity.EntityName = entity.EntityName + "_" + unitRespawner.RespawnId; // Optional: Append spawn ID to the entity name for easier debugging 

            _currentSpawnIndex++;
            return entity;
        }

        public void OnGetObject(CharacterBase obj)
        {
            if (obj == null)
            {
                _logger.LogWarning(LoggerType.Environment, "Attempted to get a null object from the pool.", this);
                return;
            }

            // Get the UnitRespawner component to determine the spawn data for this mob
            if (obj.TryGetComponent<UnitRespawner>(out var unitRespawner))
            {
                // re-initialize the mob's position based on its spawn data
                var mobData = _mobSpawnDataList.GetMobSpawnData(unitRespawner.RespawnId);
                obj.transform.position = mobData.SpawnPosition;

                obj.gameObject.SetActive(true);
                _registryObjects.Add(obj.gameObject);
            }
        }

        public void OnReleaseObject(CharacterBase obj)
        {
            obj.gameObject.SetActive(false);
        }

        public void OnDestroyObject(CharacterBase obj)
        {
            if (obj == null)
            {
                _logger.LogWarning(LoggerType.Environment, "Attempted to destroy a null object from the pool.", this);
                return;
            }

            Destroy(obj.gameObject);
        }

        public void Initialize()
        {
            // Pre-instantiate all mobs defined in the spawning table
            _currentSpawnIndex = 0;
            _registryObjects.Clear();

            for (int i = 0; i < _mobSpawnDataList.Count; i++)
            {
                _pool.Get();
            }
        }

        public bool Get()
        {
            if (_registryObjects.Count == _currentSpawnIndex)
            {
                _logger.LogWarning(LoggerType.Environment, "All mobs have been spawned from the spawning table.", this);
                return false;
            }

            _pool.Get();
            return true;
        }

        public bool Release(CharacterBase obj)
        {
            if (_registryObjects.Contains(obj.gameObject))
            {
                _registryObjects.Remove(obj.gameObject);
                _pool.Release(obj);
                return true;
            }
            else
            {
                // Attempting to release an object not managed by this spawner
                _logger.LogWarning(LoggerType.Environment, "Attempted to release an object not managed by this spawner.", this);
                obj.gameObject.SetActive(false);
                return false;
            }
        }
    }
}
