using Assets.Scripts.ScriptableObjects;
using UnityEngine;
using VContainer;

namespace Assets.Scripts.Services
{
    public enum LoggerType
    {
        GameManager,
        System,
        Environment,
        Entity,
        UnitAttacker,
        UnitPathfinder,
        UnitRespawner
    }

    public class LoggerService : ILoggerService
    {
        private readonly LoggerServiceConfigSO _loggerConfig;

        [Inject]
        public LoggerService(LoggerServiceConfigSO loggerConfig)
        {
            _loggerConfig = loggerConfig;
        }

        private (bool isEnabled, Color color) GetLoggerConfig(LoggerType loggerType)
        {
            return loggerType switch
            {
                LoggerType.GameManager => (
                    _loggerConfig.EnableGameManagerDebugLogs,
                    _loggerConfig.GameManagerLoggerColor),
                LoggerType.System => (
                    _loggerConfig.EnableSystemDebugLogs,
                    _loggerConfig.SystemLoggerColor),
                LoggerType.Environment => (
                    _loggerConfig.EnableEnvironmentDebugLogs,
                    _loggerConfig.EnvironmentLoggerColor),
                LoggerType.Entity => (
                    _loggerConfig.EnableEntityDebugLogs,
                    _loggerConfig.EntityLoggerColor),
                LoggerType.UnitAttacker => (
                    _loggerConfig.EnableUnitAttackerDebugLogs,
                    _loggerConfig.UnitAttackerLoggerColor),
                LoggerType.UnitPathfinder => (
                    _loggerConfig.EnableUnitPathfinderDebugLogs,
                    _loggerConfig.UnitPathfinderLoggerColor),
                LoggerType.UnitRespawner => (
                    _loggerConfig.EnableUnitRespawnerDebugLogs,
                    _loggerConfig.UnitRespawnerLoggerColor),
                _ => (true, Color.white)
            };
        }

        private string SetLogColor(Color color)
        {
            return "#" + ColorUtility.ToHtmlStringRGB(color);
        }

        private (string hexColor, string prefix) SetLogSettings(Color color, Object context)
        {
            var hexColor = SetLogColor(color);
            var prefix = context != null ? context.GetType().Name : "LoggerManager";
            return (hexColor, prefix);
        }

        #region Log Functions
        public void Log(LoggerType loggerType, object message, Object context = null)
        {
            var (isEnabled, color) = GetLoggerConfig(loggerType);

            if (!isEnabled) return;

            var (hexColor, prefix) = SetLogSettings(color, context);

            if (context != null)
                Debug.Log($"<color={hexColor}>{prefix}: {message}", context);
            else
                Debug.Log($"<color={hexColor}>{prefix}: {message}");
        }

        public void Log(LoggerType loggerType, object message, string sender)
        {
            var (isEnabled, color) = GetLoggerConfig(loggerType);

            if (!isEnabled) return;

            var hexColor = SetLogColor(color);

            Debug.Log($"<color={hexColor}>{sender}: {message}");
        }
        #endregion

        #region LogWarning Functions
        public void LogWarning(LoggerType loggerType, object message, Object context = null)
        {
            var (_, color) = GetLoggerConfig(loggerType);

            var (hexColor, prefix) = SetLogSettings(color, context);

            if (context != null)
                Debug.LogWarning($"<color={hexColor}>{prefix}: {message}", context);
            else
                Debug.LogWarning($"<color={hexColor}>{prefix}: {message}");
        }

        public void LogWarning(LoggerType loggerType, object message, string sender)
        {
            var (_, color) = GetLoggerConfig(loggerType);

            var hexColor = SetLogColor(color);

            Debug.LogWarning($"<color={hexColor}>{sender}: {message}");
        }
        #endregion


        #region LogError Functions
        public void LogError(LoggerType loggerType, object message, Object context = null)
        {
            var (_, color) = GetLoggerConfig(loggerType);

            var (hexColor, prefix) = SetLogSettings(color, context);

            if (context != null)
                Debug.LogError($"<color={hexColor}>{prefix}: {message}", context);
            else
                Debug.LogError($"<color={hexColor}>{prefix}: {message}");
        }

        public void LogError(LoggerType loggerType, object message, string sender)
        {
            var (_, color) = GetLoggerConfig(loggerType);

            var hexColor = SetLogColor(color);

            Debug.LogError($"<color={hexColor}>{sender}: {message}");
        }
        #endregion
    }
}
