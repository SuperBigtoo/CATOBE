using UnityEngine;

namespace Assets.Scripts.Services
{
    [AddComponentMenu("Utils/Services/Logger Warning")]
    public class LoggerWarning : MonoBehaviour
    {
        [Header("Settings")]
        [SerializeField]
        bool _enabledLogs = true;

        [SerializeField]
        string _prefix;

        [SerializeField]
        Color _prefixColor;

        private string _hexColor;

        void OnValidate()
        {
            _hexColor = "#" + ColorUtility.ToHtmlStringRGB(_prefixColor);
        }

        public void Log(object message, Object sender)
        {
            if (!_enabledLogs)
                return;

            Debug.LogWarning($"<color={_hexColor}>{_prefix}: {message}", sender);
        }
    }
}
