using UnityEngine;

namespace Assets.Scripts.Services
{
    public class LoggerManager : MonoBehaviour
    {
        [Header("Settings")]
        [Header("General Loggers")]
        [SerializeField] private Logger _loggerSystem;
        [SerializeField] private Logger _loggerEnvironment;
        [SerializeField] private Logger _loggerEntity;
        [SerializeField] private LoggerWarning _loggerWarning;

        public Logger LoggerSystem => _loggerSystem;
        public Logger LoggerEnvironment => _loggerEnvironment;
        public Logger LoggerEntity => _loggerEntity;
        public LoggerWarning LoggerWarning => _loggerWarning;

        [Header("Unit Component Loggers")]
        [SerializeField] private Logger _loggerUnitAttacker;
        [SerializeField] private Logger _loggerUnitPathfinder;

        public Logger LoggerUnitAttacker => _loggerUnitAttacker;
        public Logger LoggerUnitPathfinder => _loggerUnitPathfinder;

        public static LoggerManager Instance { get; private set; }

        void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Debug.LogWarning("Multiple instances of LoggerManager detected. Destroying the new one.");
                Destroy(gameObject);
                return;
            }
            Instance = this;
        }
    }
}
