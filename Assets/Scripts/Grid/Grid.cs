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

        public Grid(GridSO gridData, Vector3 originPosition)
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
                    gridArray[y, x] = count++;
                    textMeshes[y, x] = UtilsClass.CreateWorldText(gridArray[y, x].ToString(), null, GetWorldPosition(x, y) + new Vector3(cellSize, cellSize) * 0.5f, 30, 0.1f, Color.white, TextAnchor.MiddleCenter);
                    Debug.DrawLine(GetWorldPosition(x, y), GetWorldPosition(x + 1, y), Color.white, drawLineDuration);
                    Debug.DrawLine(GetWorldPosition(x, y), GetWorldPosition(x, y + 1), Color.white, drawLineDuration);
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

    //public class Grid
    //{
    //    // Configuration data for the grid
    //    private GridSO _gridData;

    //    // Grid dimensions
    //    private int _width;
    //    private int _height;
    //    private float _cellSize;

    //    // Grid storage
    //    private int[,] _gridArray;

    //    // Visual debug elements
    //    private TextMesh[,] _debugTextMeshArray; // For debug visualization only

    //    private GameObject _textHolderGameObject;

    //    /// <summary>
    //    /// Creates a new grid with the specified configuration
    //    /// </summary>
    //    /// <param name="gridData">ScriptableObject containing grid configuration</param>
    //    public Grid(GridSO gridData, GameObject gameObject = null)
    //    {
    //        _gridData = gridData;

    //        _width = _gridData.GridWidth;
    //        _height = _gridData.GridHeight;
    //        _cellSize = _gridData.GridCellSize;

    //        // Initialize grid arrays
    //        _gridArray = new int[_width, _height];
    //        _debugTextMeshArray = new TextMesh[_width, _height];


    //        if (gameObject == null)
    //        {
    //            _textHolderGameObject = new GameObject("Grid_Text_Holder");
    //            return;
    //        }

    //        _textHolderGameObject = gameObject;
    //    }

    //    /// <summary>
    //    /// Draws a grid and adds a text field in the center of each cell for debugging
    //    /// </summary>
    //    public void DrawGrid(bool drawLines = true)
    //    {
    //        // Calculate center offset for text positioning
    //        Vector3 cellCenterPosition = new Vector3(_cellSize, 0, _cellSize) * 0.5f;

    //        // Configure text appearance
    //        //Quaternion textRotation = Quaternion.Euler(90, 0, 0); // Rotate text to face upward
    //        int fontSize = 40;
    //        //float characterSize = _cellSize * 0.1f;

    //        // Iterate through each cell in the grid
    //        for (int x = 0; x < _gridArray.GetLength(0); x++) // Rows
    //        {
    //            for (int y = 0; y < _gridArray.GetLength(1); y++) // Columns
    //            {
    //                // Get cell position in world space
    //                Vector3 parentPosition = GetPositionFromCoordinate(x, y);
    //                Vector3 cellCenterPositionInWorldPosition = GetPositionFromCoordinate(x, y, false) + cellCenterPosition;

    //                // Create debug text in the center of the cell
    //                _debugTextMeshArray[x, y] = UtilsClass.CreateWorldText(
    //                    _gridArray[x, y].ToString(),
    //                    _textHolderGameObject.transform,
    //                    cellCenterPositionInWorldPosition,
    //                    fontSize,
    //                    0.1f,
    //                    Color.white,
    //                    TextAnchor.MiddleCenter);

    //                // Calculate positions for grid lines
    //                Vector3 nextRowWorldPosition = GetNextPositionFromCoordinate(x, y, false);
    //                Vector3 nextColumnWorldPosition = GetNextPositionFromCoordinate(x, y, true);

    //                if (drawLines)
    //                {
    //                    // Draw grid lines
    //                    Debug.DrawLine(parentPosition, nextRowWorldPosition, Color.yellow, 100f);
    //                    Debug.DrawLine(parentPosition, nextColumnWorldPosition, Color.green, 100f);
    //                }
    //            }
    //        }

    //        if (drawLines)
    //        {
    //            // Draw boundary lines
    //            Debug.DrawLine(GetPositionFromCoordinate(0, _height), GetPositionFromCoordinate(_width, _height), Color.yellow, 100f);
    //            Debug.DrawLine(GetPositionFromCoordinate(_width, 0), GetPositionFromCoordinate(_width, _height), Color.green, 100f);
    //        }
    //    }

    //    private void GetXY(Vector3 worldPosition, out int x, out int y)
    //    {
    //        x = Mathf.FloorToInt((worldPosition).x / _cellSize);
    //        y = Mathf.FloorToInt((worldPosition).y / _cellSize);
    //    }

    //    /// <summary>
    //    /// Converts grid coordinates to world position
    //    /// </summary>
    //    /// <param name="x">X coordinate in grid</param>
    //    /// <param name="y">Y coordinate in grid</param>
    //    /// <returns>World position Vector3</returns>
    //    private Vector3 GetPositionFromCoordinate(int x, int y, bool useLocalParentPosition = true)
    //    {
    //        Vector3 worldPosition = new Vector3(x, 0, y) * _cellSize;

    //        if (!useLocalParentPosition)
    //        {
    //            return worldPosition;
    //        }

    //        return worldPosition + _textHolderGameObject.transform.position;
    //    }

    //    /// <summary>
    //    /// Gets the next world position in either row or column direction
    //    /// </summary>
    //    /// <param name="x">Current X coordinate</param>
    //    /// <param name="y">Current Y coordinate</param>
    //    /// <param name="getY">If true, increment Y coordinate; otherwise increment X</param>
    //    /// <returns>World position of the next cell</returns>
    //    private Vector3 GetNextPositionFromCoordinate(int x, int y, bool getY = false, bool useParentGridTransform = true)
    //    {
    //        if (useParentGridTransform)
    //        {
    //            if (getY)
    //                return GetPositionFromCoordinate(x, y + 1, useParentGridTransform);
    //            return GetPositionFromCoordinate(x + 1, y, useParentGridTransform);
    //        }

    //        if (getY)
    //            return GetPositionFromCoordinate(x, y + 1);
    //        return GetPositionFromCoordinate(x + 1, y);
    //    }

    //    /// <summary>
    //    /// Sets a value to a specific cell in the grid
    //    /// </summary>
    //    /// <param name="x">X (width) coordinate of the cell</param>
    //    /// <param name="y">Y (height) coordinate of the cell</param>
    //    /// <param name="value">The new value to set</param>
    //    public void SetCellValue(int x, int y, int value)
    //    {
    //        // Validate coordinates
    //        if (x < 0 || y < 0) // Ignore negative coordinates
    //            return;
    //        if (x >= _width || y >= _height) // Ignore out-of-bounds coordinates
    //            return;

    //        // Update grid value
    //        _gridArray[x, y] = value;

    //        // Update debug visualization if it exists
    //        if (_debugTextMeshArray[x, y] != null)
    //            _debugTextMeshArray[x, y].text = _gridArray[x, y].ToString();
    //    }

    //    public void SetValue(Vector3 worldPosition, int value)
    //    {
    //        int x, y;
    //        GetXY(worldPosition, out x, out y);
    //        SetCellValue(x, y, value);
    //    }

    //    /// <summary>
    //    /// Gets the value of a specific cell in the grid
    //    /// </summary>
    //    /// <param name="x">X coordinate of the cell</param>
    //    /// <param name="y">Y coordinate of the cell</param>
    //    /// <returns>The cell value, or 0 if coordinates are invalid</returns>
    //    public int GetCellValue(int x, int y)
    //    {
    //        // Validate coordinates
    //        if (x < 0 || y < 0 || x >= _width || y >= _height)
    //            return 0; // Return default value for invalid coordinates

    //        return _gridArray[x, y];
    //    }

    //    /// <summary>
    //    /// Checks if the given coordinates are within the grid bounds
    //    /// </summary>
    //    /// <param name="x">X coordinate to check</param>
    //    /// <param name="y">Y coordinate to check</param>
    //    /// <returns>True if coordinates are valid, false otherwise</returns>
    //    public bool IsValidCoordinate(int x, int y)
    //    {
    //        return x >= 0 && y >= 0 && x < _width && y < _height;
    //    }
    //}
}