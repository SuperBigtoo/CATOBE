using UnityEngine;

namespace Assets.Scripts.CameraScripts
{
    public class CameraTargetSingleton : MonoBehaviour
    {    
        public static CameraTargetSingleton Instance { get; private set; }

        [SerializeField] private Vector3 _offSet;
        [SerializeField] private Transform _cameraTargetTransform;

        void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Debug.LogWarning("Multiple instances of CameraTargetSingleton detected. Destroying the new instance.", Instance);
                Destroy(gameObject);
                return;
            }

            Instance = this;
        }

        void LateUpdate()
        {
            if (_cameraTargetTransform == null)
            {
                Debug.LogWarning("Camera traget is null", _cameraTargetTransform);
                return;
            }

            transform.position = _offSet + new Vector3(
                _cameraTargetTransform.position.x,
                _cameraTargetTransform.position.y,
                _cameraTargetTransform.position.z);
        }
    }
}
