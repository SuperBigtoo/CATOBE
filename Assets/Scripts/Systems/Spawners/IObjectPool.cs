using UnityEngine;

namespace Assets.Scripts.Systems.Spawners
{
    /// <summary>
    /// Generic method interface for ObjectPool.
    /// </summary>
    /// <typeparam name="T">The MonoBehaviour type to pool.</typeparam>
    public interface IObjectPool<T> where T : MonoBehaviour
    {
        T OnCreateObject();

        void OnGetObject(T obj);

        void OnReleaseObject(T obj);

        void OnDestroyObject(T obj);
    }
}
