using UnityEngine;

namespace Assets.Scripts.CameraScripts
{
    public class CameraTargetSingleton : MonoBehaviour
    {
        [SerializeField] private Vector3 _offSet;
        [SerializeField] private Transform _targetTransform;

        public Transform TrackingTarget { get => transform; set => _targetTransform = value; }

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
