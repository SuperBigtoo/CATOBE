using UnityEngine;

namespace Assets.Scripts.Services
{
    [AddComponentMenu("Utils/Services/Logger")]
    public class Logger : MonoBehaviour
    {
        [Header("Settings")]
        [SerializeField]
        bool _enabledLogs = true;

        [SerializeField]
        string _prefix;

        [SerializeField]
        Color _prefixColor;

        private string _hexColor;

        void Awake()
        {
            _hexColor = "#" + ColorUtility.ToHtmlStringRGB(_prefixColor);
        }

        void OnValidate()
        {
            _hexColor = "#" + ColorUtility.ToHtmlStringRGB(_prefixColor);
        }

        public void Log(object message, Object sender)
        {
            if (!_enabledLogs)
                return;

            Debug.Log($"<color={_hexColor}>{_prefix}: {message}", sender);
        }

        public void Log(object message, string sender)
        {
            if (!_enabledLogs)
                return;

            Debug.Log($"<color={_hexColor}>{_prefix}: {message} (Sender: {sender})");
        }
    }
}
