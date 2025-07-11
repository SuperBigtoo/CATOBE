using UnityEngine;

namespace Assets.Scripts.Singletons
{
    public class CameraTargetSingleton : MonoBehaviour
    {
        public static CameraTargetSingleton Instance { get; private set; }

        private void Awake()
        {
            if (Instance != null)
            {
                Debug.LogWarning("Multiple instances of CameraTargetSingleton detected. Destroying the new instance.", Instance);
                Destroy(gameObject);
                return;
            }

            Instance = this;
        }
    }
}
