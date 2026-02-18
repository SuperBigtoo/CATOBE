using Assets.Scripts.Entities;
using Assets.Scripts.Entities.UnitComponents;
using Assets.Scripts.ScriptableObjects;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;

namespace Assets.Scripts.Systems.Spawners
{
    // Spanwer that uses Object Pooling to manage mob instances
    public class MobSpawner : MonoBehaviour, IObjectPool<CharacterBase>
    {
        [Header("Mob Spawner Settings")]
        [SerializeField] private MobSpawningSO[] _mobSpawningTable;

        private int _currentSpawnIndex = 0;
        private ObjectPool<CharacterBase> _pool;
        private HashSet<GameObject> _activeObjects; // The Registry: Only objects in this list are allowed back in

        void Awake()
        {
            int size = _mobSpawningTable.Length;

            _activeObjects = new HashSet<GameObject>();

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

        void Start()
        {
            Initialize();
        }

        void OnDisable()
        {
            // Clean up the pool when the spawner is disabled
            _pool.Clear();
            _activeObjects.Clear();
        }

        public CharacterBase OnCreateObject()
        {
            if (_currentSpawnIndex >= _mobSpawningTable.Length)
            {
                Debug.LogWarning("All mobs have been spawned from the spawning table.");
                return null;
            }

            // Get mob data from the spawning table
            var mobData = _mobSpawningTable[_currentSpawnIndex++];

            // Create a new instance of the Slime prefab
            var entity = Instantiate(mobData.MobPrefab, mobData.SpawnPosition, Quaternion.identity);

            if (entity.TryGetComponent<UnitRespawner>(out var unitRespawner))
            {
                // assign the spawner reference
                unitRespawner.SpawnTableIndex = mobData.SpawnId;
                unitRespawner.SetPool(_pool);
            }

            entity.EntityName = entity.EntityName + "_" + mobData.SpawnId; // Optional: Append spawn ID to the entity name for easier debugging 

            return entity;
        }

        public void OnGetObject(CharacterBase obj)
        {
            if (obj == null)
            {
                //Debug.LogWarning("Attempted to get a null object from the pool.");
                return;
            }

            if (obj.TryGetComponent<UnitRespawner>(out var unitRespawner))
            {
                // re-initialize the mob's position based on its spawn data
                var mobData = _mobSpawningTable[unitRespawner.SpawnTableIndex];
                obj.transform.position = mobData.SpawnPosition;

                obj.gameObject.SetActive(true);
                _activeObjects.Add(obj.gameObject);
            }
        }

        public void OnReleaseObject(CharacterBase obj)
        {
            //Debug.Log("Releasing mob back to pool: " + obj.GetAttackerName());

            obj.gameObject.SetActive(false);          
        }

        public void OnDestroyObject(CharacterBase obj)
        {
            if (obj == null)
            {
                //Debug.LogWarning("Attempted to destroy a null object from the pool.");
                return;
            }

            Destroy(obj.gameObject);
        }

        public void Initialize()
        {
            // Pre-instantiate all mobs defined in the spawning table
            _currentSpawnIndex = 0;
            _activeObjects.Clear();

            for (int i = 0; i < _mobSpawningTable.Length; i++)
            {
                _pool.Get();
            }
        }

        public void Get()
        {
            _pool.Get();
        }

        public void Release(CharacterBase obj)
        {
            if (_activeObjects.Contains(obj.gameObject))
            {
                _activeObjects.Remove(obj.gameObject);
                _pool.Release(obj);
            }
            else
            {
                // Attempting to release an object not managed by this spawner
                Debug.LogWarning("Attempted to release an object not managed by this spawner.");
                obj.gameObject.SetActive(false);
            }
        }
    }
}
