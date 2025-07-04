using UnityEngine;

namespace Assets.Scripts.Grid
{
    public class Grid
    {
        private readonly GridSO gridData;

        private readonly int width;
        private readonly int height;
        private readonly float cellSize;
        private readonly Vector3 originPosition;

        private readonly int[,] gridArray;
        private readonly TextMesh[,] textMeshes;

        const float drawLineDuration = 360f;

        public Grid(GridSO gridData, Vector3 originPosition, int[] tileNodes)
        {
            this.gridData = gridData;
            this.originPosition = originPosition;

            width = gridData.GridWidth;
            height = gridData.GridHeight;
            cellSize = gridData.GridCellSize;     

            gridArray = new int[width, height];
            textMeshes = new TextMesh[width, height];

            int count = 0;
            for (int y = 0; y < gridArray.GetLength(0); y++)
            {
                for (int x = 0; x < gridArray.GetLength(1); x++)
                {
                    gridArray[y, x] = count;
                    textMeshes[y, x] = UtilsClass.CreateWorldText(
                        $"{x},{y}:{tileNodes[count]}",//gridArray[y, x].ToString(),
                        null, GetWorldPosition(x, y) + new Vector3(cellSize, cellSize) * 0.5f, 30, 0.1f, Color.white, TextAnchor.MiddleCenter);

                    Debug.DrawLine(GetWorldPosition(x, y), GetWorldPosition(x + 1, y), Color.white, drawLineDuration);
                    Debug.DrawLine(GetWorldPosition(x, y), GetWorldPosition(x, y + 1), Color.white, drawLineDuration);

                    count++;
                }
            }
            Debug.DrawLine(GetWorldPosition(width, 0), GetWorldPosition(width, height), Color.white, drawLineDuration);
            Debug.DrawLine(GetWorldPosition(0, height), GetWorldPosition(width, height), Color.white, drawLineDuration);
            this.originPosition = originPosition;
        }

        private Vector3 GetWorldPosition(int x, int y)
        {
            return new Vector3(x, y) * cellSize + originPosition;
        }

        private void GetXY(Vector3 worldPosition, out int x, out int y)
        {
            x = Mathf.FloorToInt((worldPosition - originPosition).x / cellSize);
            y = Mathf.FloorToInt((worldPosition - originPosition).y / cellSize);
        }

        public void SetValue(int x, int y, int value)
        {
            if (x >= 0 && y >= 0 && x < width && y < height)
            {
                gridArray[y, x] = value;
                textMeshes[y, x].text = gridArray[y, x].ToString();
            }
        }

        public void SetValue(Vector3 worldPosition, int value)
        {
            int x, y;
            GetXY(worldPosition, out x, out y);
            SetValue(x, y, value);
        }

        public int GetValue(int x, int y)
        {
            if (x >= 0 && y >= 0 && x < width && y < height)
            {
                return gridArray[y, x];
            }
            else
            {
                return -1;
            }
        }

        public int GetValue(Vector3 worldPosition)
        {
            int x, y;
            GetXY(worldPosition, out x, out y);
            return GetValue(x, y);
        }
    }

    [CreateAssetMenu(fileName = "GridData_UsageName", menuName = "Scriptable Objects/Systems/Grid")]
    public class GridSO : ScriptableObject
    {
        [field: SerializeField] public int GridWidth { get; private set; } = 10;
        [field: SerializeField] public int GridHeight { get; private set; } = 10;
        [field: SerializeField][field: Range(1f, 10f)] public float GridCellSize { get; private set; } = 10f;

        public void Initial(int gridWidth, int gridHeight, float gridCellSize)
        {
            GridWidth = gridWidth;
            GridHeight = gridHeight;
            GridCellSize = gridCellSize;
        }

        public static GridSO CreateInstance(int gridWidth, int gridHeight, float gridCellSize)
        {
            var data = CreateInstance<GridSO>();
            data.Initial(gridWidth, gridHeight, gridCellSize);
            return data;
        }
    }
}