using UnityEngine;

namespace Assets.Scripts.CameraScripts
{
    public class CameraTargetSingleton : MonoBehaviour
    {
        public static CameraTargetSingleton Instance { get; private set; }

        [SerializeField] private Vector3 _offSet;
        [SerializeField] private Transform _targetTransform;

        public Transform TrackingTarget { get => transform; set => _targetTransform = value; }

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
            if (_targetTransform == null)
            {
                Debug.LogWarning("Camera traget is null", _targetTransform);
                return;
            }

            transform.position = _offSet + new Vector3(
                _targetTransform.position.x,
                _targetTransform.position.y,
                _targetTransform.position.z);
        }
    }
}
