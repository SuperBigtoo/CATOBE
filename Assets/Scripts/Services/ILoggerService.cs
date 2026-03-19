using UnityEngine;

namespace Assets.Scripts.Services
{
    public interface ILoggerService
    {
        void Log(LoggerType loggerType, object message, Object context = null);
        void LogWarning(LoggerType loggerType, object message, Object context = null);
        void LogError(LoggerType loggerType, object message, Object context = null);

        void Log(LoggerType loggerType, object message, string sender);
        void LogWarning(LoggerType loggerType, object message, string sender);
        void LogError(LoggerType loggerType, object message, string sender);
    }
}
