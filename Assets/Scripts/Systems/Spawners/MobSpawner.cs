using Assets.Scripts.Entities.HostileMob;
using UnityEngine;
using UnityEngine.Pool;

namespace Assets.Scripts.Systems.Spawners
{
    public class MobSpawner : MonoBehaviour, IObjectPool<Slime>
    {
        [SerializeField] private Slime slimePrefab;
        [SerializeField] private int maxSize = 10;
        [SerializeField] private Vector3[] spawnPoint;

        public ObjectPool<Slime> Pool { get; private set; }

        void Awake()
        {
            Pool = new ObjectPool<Slime>(
                createFunc: OnCreateObject,
                actionOnGet: OnGetObject,
                actionOnRelease: OnReleaseObject,
                actionOnDestroy: OnDestroyObject,
                collectionCheck: true,
                defaultCapacity: maxSize,
                maxSize: maxSize
            );
        }

        public Slime OnCreateObject()
        {
            // Create a new instance of the Slime prefab
            var slime = Instantiate(slimePrefab, spawnPoint[Random.Range(0, spawnPoint.Length - 1)], Quaternion.identity);

            // assign the spawner reference
            slime.SetPool(Pool);

            return slime;
        }

        public void OnGetObject(Slime obj)
        {
            obj.gameObject.SetActive(true);
        }

        public void OnReleaseObject(Slime obj)
        {
            obj.gameObject.SetActive(false);
        }

        public void OnDestroyObject(Slime obj)
        {
            Destroy(obj.gameObject);
        }
    }
}
