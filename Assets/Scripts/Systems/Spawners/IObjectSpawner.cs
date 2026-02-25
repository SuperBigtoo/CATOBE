using UnityEngine;

namespace Assets.Scripts.Systems.Spawners
{
    /// <summary>
    /// Defines a contract for managing a pool of reusable objects of type T, typically to optimize performance by
    /// minimizing object instantiation and destruction.
    /// </summary>
    /// <remarks>Implementations of this interface are commonly used in scenarios where frequent creation and
    /// destruction of objects would be costly, such as in game development for managing bullets, enemies, or other
    /// frequently reused entities. The interface provides methods for creating, retrieving, releasing, and destroying
    /// pooled objects. Implementers should ensure that objects are properly initialized and cleaned up as they are
    /// obtained from or returned to the pool.</remarks>
    /// <typeparam name="T">The type of object managed by the pool. Must derive from MonoBehaviour.</typeparam>
    public interface IObjectSpawner<T> where T : MonoBehaviour
    {
        T OnCreateObject();

        void OnGetObject(T obj);

        void OnReleaseObject(T obj);

        void OnDestroyObject(T obj);

        void Initialize();

        void Get();

        void Release(T obj);
    }
}
