using UnityEngine;

namespace Assets.Scripts.Systems.Spawners
{
    public interface IObjectPool
    {
        T OnCreateObject<T>() where T : MonoBehaviour;

        void OnGetObject<T>(T obj) where T : MonoBehaviour;

        void OnReleaseObject<T>(T obj) where T : MonoBehaviour;

        void OnDestroyObject<T>(T obj) where T : MonoBehaviour;
    }
}
