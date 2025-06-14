using Assets.Scripts;
using Assets.Scripts.Grid;
using UnityEngine;
using Grid = Assets.Scripts.Grid.Grid;

public class GridObject : MonoBehaviour
{
    public int gridWidth = 5;
    public int gridHeight = 5;
    public float gridCellSize = 1f;

    public float originPosX = 0f;
    public float originPosY = 0f;

    private Grid grid;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Start()
    {
        grid = new(GridSO.CreateInstance(gridWidth, gridHeight, gridCellSize), new Vector3(originPosX, originPosY));
    }

    private void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            grid.SetValue(UtilsClass.GetMouseWorldPosition(), 13);
        }

        if (Input.GetMouseButtonDown(1))
        {
            Debug.Log(grid.GetValue(UtilsClass.GetMouseWorldPosition()));
        }
    }
}
