using Assets.Scripts.Entities.HostileMob;
using Assets.Scripts.ScriptableObjects;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;

namespace Assets.Scripts.Systems.Spawners
{
    public class MobSpawner : MonoBehaviour, IObjectPool<Slime>
    {
        [Header("Mob Spawner Settings")]
        public GameObject _mobPrefab;
        [SerializeField] private MobSpawningSO[] _mobSpawningTable;

        private int _currentSpawnIndex = 0;
        private ObjectPool<Slime> _pool;
        private HashSet<GameObject> _activeObjects; // The Registry: Only objects in this list are allowed back in

        void Awake()
        {
            int size = _mobSpawningTable.Length;

            _activeObjects = new HashSet<GameObject>();
            
            _pool = new ObjectPool<Slime>(
                createFunc: OnCreateObject,
                actionOnGet: OnGetObject,
                actionOnRelease: OnReleaseObject,
                actionOnDestroy: OnDestroyObject,
                collectionCheck: true,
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

        public Slime OnCreateObject()
        {
            if (_currentSpawnIndex >= _mobSpawningTable.Length)
            {
                Debug.LogWarning("All mobs have been spawned from the spawning table.");
                return null;
            }

            // Get mob data from the spawning table
            var mobData = _mobSpawningTable[_currentSpawnIndex++];

            // Create a new instance of the Slime prefab
            var slime = Instantiate(mobData.MobPrefab, mobData.SpawnPosition, Quaternion.identity);

            // assign the spawner reference
            slime.SpawnIndexTable = mobData.SpawnId;
            slime.SetPool(_pool);

            return slime;
        }

        public void OnGetObject(Slime obj)
        {
            if (obj == null)
            {
                Debug.LogWarning("Attempted to get a null object from the pool.");
                return;
            }

            // re-initialize the mob's position based on its spawn data
            var mobData = _mobSpawningTable[obj.SpawnIndexTable];
            obj.transform.position = mobData.SpawnPosition;
            //obj.ResetPathfinder();

            obj.gameObject.SetActive(true);
            _activeObjects.Add(obj.gameObject);
        }

        public void OnReleaseObject(Slime obj)
        {
            Debug.Log("Releasing mob back to pool: " + obj.GetAttackerName());

            obj.gameObject.SetActive(false);
            obj.ResetPathfinder();
        }

        public void OnDestroyObject(Slime obj)
        {
            if (obj == null)
            {
                Debug.LogWarning("Attempted to destroy a null object from the pool.");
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

        public void Release(Slime obj)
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
