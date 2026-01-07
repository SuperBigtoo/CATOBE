using UnityEngine;

namespace Assets.Scripts.ScriptableObjects
{
    [CreateAssetMenu(menuName = "Scriptable Objects/Systems/Grid")]
    public class GridDataSO : ScriptableObject
    {
        [field: SerializeField]
        public int GridWidth { get; private set; } = 10;

        [field: SerializeField]
        public int GridHeight { get; private set; } = 10;

        [field: SerializeField]
        [field: Range(1f, 10f)]
        public float GridCellSize { get; private set; } = 1f;

        public void Initial(int gridWidth, int gridHeight, float gridCellSize)
        {
            GridWidth = gridWidth;
            GridHeight = gridHeight;
            GridCellSize = gridCellSize;
        }

        public static GridDataSO CreateInstance(int gridWidth, int gridHeight, float gridCellSize)
        {
            var data = CreateInstance<GridDataSO>();
            data.Initial(gridWidth, gridHeight, gridCellSize);
            return data;
        }
    }
}
