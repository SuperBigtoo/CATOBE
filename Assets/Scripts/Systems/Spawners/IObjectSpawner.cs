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
        /// <summary>
        /// Creates and returns a new instance of the specified type parameter.
        /// </summary>
        /// <remarks>Override this method in a derived class to provide custom object creation logic. This
        /// method is typically called by the spawner when a new object is needed.</remarks>
        /// <returns>A new instance of type T.</returns>
        T OnCreateObject();

        /// <summary>
        /// Processes the specified object when it is retrieved from the object pool or data source.
        /// </summary>
        /// <remarks>This method is typically called when an object is fetched from a pool or data source.
        /// Implementations should ensure that the object is in a valid state before performing any
        /// operations.</remarks>
        /// <param name="obj">The object to process. This parameter must not be null.</param>
        void OnGetObject(T obj);

        /// <summary>
        /// Releases the specified object, allowing for cleanup and resource deallocation.
        /// </summary>
        /// <remarks>This method is typically called when the object is no longer needed, ensuring that
        /// any resources held by the object are properly released.</remarks>
        /// <param name="obj">The object to be released. This parameter must not be null.</param>
        void OnReleaseObject(T obj);

        /// <summary>
        /// Handles the destruction of the specified object and performs any necessary cleanup operations.
        /// </summary>
        /// <remarks>This method should be called when an object is no longer needed to ensure that
        /// resources are properly released. After calling this method, references to the object should be cleared to
        /// prevent memory leaks.</remarks>
        /// <param name="obj">The object to be destroyed. This parameter must not be null and represents the instance that requires
        /// cleanup.</param>
        void OnDestroyObject(T obj);

        /// <summary>
        /// Initializes the component, preparing it for use.
        /// </summary>
        /// <remarks>Call this method before invoking any other methods on the component to ensure it is
        /// properly configured. Failing to initialize may result in undefined behavior.</remarks>
        void Initialize();

        /// <summary>
        /// Retrieves the current state of the resource.
        /// </summary>
        /// <remarks>This method does not return any value and is intended to be called to refresh or
        /// update the state of the resource. Ensure that the resource is properly initialized before calling this
        /// method.</remarks>
        void Get();

        /// <summary>
        /// Releases the specified object, making it available for reuse or disposal as appropriate.
        /// </summary>
        /// <remarks>Use this method to explicitly release objects when manual resource management is
        /// required, such as when working with object pools or custom resource lifecycles.</remarks>
        /// <param name="obj">The object to release. This parameter cannot be null and must be a valid instance of type T.</param>
        void Release(T obj);
    }
}
