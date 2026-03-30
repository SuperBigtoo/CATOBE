using UnityEngine;

namespace Assets.Scripts.ScriptableObjects
{
    [CreateAssetMenu(fileName = "LoggerConfig", menuName = "Scriptable Objects/Configs/Logger Config")]
    public class LoggerServiceConfigSO : ScriptableObject
    {
        [Header("Logging Settings"), Tooltip("If false, normal logs will be ignored (Warnings and Errors will still show).")]
        [Header("Game Manager Logs Settings")]
        public bool EnableGameManagerDebugLogs = true;
        public Color GameManagerLoggerColor;

        [Header("System Logs Settings")]
        public bool EnableSystemDebugLogs = true;
        public Color SystemLoggerColor;

        [Header("Environment Logs Settings")]
        public bool EnableEnvironmentDebugLogs = true;
        public Color EnvironmentLoggerColor;

        [Header("Entity Logs Settings")]
        public bool EnableEntityDebugLogs = true;
        public Color EntityLoggerColor;

        [Header("Unit Attacker Logs Settings")]
        public bool EnableUnitAttackerDebugLogs = true;
        public Color UnitAttackerLoggerColor;

        [Header("Unit Pathfinder Logs Settings")]
        public bool EnableUnitPathfinderDebugLogs = true;
        public Color UnitPathfinderLoggerColor;

        [Header("Unit Respawner Logs Settings")]
        public bool EnableUnitRespawnerDebugLogs = true;
        public Color UnitRespawnerLoggerColor;
    }
}
