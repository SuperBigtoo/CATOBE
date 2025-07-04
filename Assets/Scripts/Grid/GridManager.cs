using Assets.Scripts;
using Assets.Scripts.Grid;
using Assets.Scripts.PathFinding.DOTS_PathFinding;
using Unity.Collections;
using Unity.Entities;
using UnityEngine;
using Grid = Assets.Scripts.Grid.Grid;

public class GridManager : MonoBehaviour
{
    public int gridWidth;
    public int gridHeight;
    public float gridCellSize = 1f;

    public float originPosX = 0f;
    public float originPosY = 0f;

    private Grid grid;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Start()
    {
        EntityManager entityManager = World.DefaultGameObjectInjectionWorld.EntityManager;
        EntityQuery entityQuery = new EntityQueryBuilder(Allocator.Temp)
            .WithAll<IntBlobArraySingleton>()
            .Build(entityManager);

        NativeArray<IntBlobArraySingleton> query = entityQuery.ToComponentDataArray<IntBlobArraySingleton>(Allocator.Temp);

        gridWidth = query[0].blobReference.Value.gridSize.x;
        gridHeight = query[0].blobReference.Value.gridSize.y;
        grid = new(
            GridSO.CreateInstance(gridWidth, gridHeight, gridCellSize),
            new Vector3(originPosX, originPosY),
            query[0].blobReference.Value.array.ToArray());

        query.Dispose();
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
