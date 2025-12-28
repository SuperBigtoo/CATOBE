using Assets.Scripts.Entities.HostileMob;
using UnityEngine;
using UnityEngine.Pool;

namespace Assets.Scripts.Systems.Spawners
{
    public class SlimeSpawner : MonoBehaviour, IObjectPool
    {
        public Slime slimePrefab;
        public ObjectPool<Slime> objectPool;

        void Start()
        {
            objectPool = new ObjectPool<Slime>(
                OnCreateObject<Slime>,
                OnGetObject<Slime>,
                OnReleaseObject<Slime>,
                OnDestroyObject<Slime>,
                collectionCheck: true,
                defaultCapacity: 10,
                maxSize: 20
            );
        }

        public T OnCreateObject<T>() where T : MonoBehaviour
        {
            // Create a new instance of the Slime prefab
            Slime slime = Instantiate(slimePrefab);

            // assign the spawner reference
            slime.SetPool<Slime>(objectPool);

            return slime as T;
        }

        public void OnGetObject<T>(T obj) where T : MonoBehaviour
        {
            obj.gameObject.SetActive(true);
        }

        public void OnReleaseObject<T>(T obj) where T : MonoBehaviour
        {
            obj.gameObject.SetActive(false);
        }

        public void OnDestroyObject<T>(T obj) where T : MonoBehaviour
        {
            Destroy(obj.gameObject);
        }
    }
}
