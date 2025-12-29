using Assets.Scripts.Entities.HostileMob;
using UnityEngine;
using UnityEngine.Pool;

namespace Assets.Scripts.Systems.Spawners
{
    public class SlimeSpawner : MonoBehaviour, IObjectPool<Slime>
    {
        [SerializeField] private Slime slimePrefab;
        [SerializeField] private int defaultCapacity = 10;
        [SerializeField] private int maxSize = 20;

        public ObjectPool<Slime> Pool { get; private set; }

        void Awake()
        {
            Pool = new ObjectPool<Slime>(
                createFunc: OnCreateObject,
                actionOnGet: OnGetObject,
                actionOnRelease: OnReleaseObject,
                actionOnDestroy: OnDestroyObject,
                collectionCheck: true,
                defaultCapacity: defaultCapacity,
                maxSize: maxSize
            );
        }

        public Slime OnCreateObject()
        {
            // Create a new instance of the Slime prefab
            Slime slime = Instantiate(slimePrefab);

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
