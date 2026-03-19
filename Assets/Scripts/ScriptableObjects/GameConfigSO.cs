using UnityEngine;

namespace Assets.Scripts.ScriptableObjects
{
    [CreateAssetMenu(fileName = "GameConfig", menuName = "Scriptable Objects/Configs/Game Config")]
    public class GameConfigSO : ScriptableObject
    {
        [Header("Tilemap Settings")]
        [Tooltip("Determines if the test tile nodes should be initialized at startup.")]
        public bool IsInitializeTestTileNode = false;

        // global game configurations here later!
    }
}
