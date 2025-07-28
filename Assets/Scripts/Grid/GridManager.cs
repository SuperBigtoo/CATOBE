using Assets.Scripts;
using Assets.Scripts.Grid;
using Assets.Scripts.PathFinding.DOTS_PathFinding;
using Unity.Collections;
using UnityEngine;
using Grid = Assets.Scripts.Grid.Grid;

public class GridManager : MonoBehaviour
{
    public int gridWidth;
    public int gridHeight;
    public float gridCellSize = 1f;
    public float originPosX = 0f;
    public float originPosY = 0f;

    private Grid _grid;
    private bool _isInitialized = false;

    private void Start()
    {
        //EntityManager entityManager = World.DefaultGameObjectInjectionWorld.EntityManager;
        //EntityQuery entityQuery = new EntityQueryBuilder(Allocator.Temp)
        //    .WithAll<IntBlobArraySingleton>()
        //    .Build(entityManager);

        //NativeArray<IntBlobArraySingleton> query = entityQuery.ToComponentDataArray<IntBlobArraySingleton>(Allocator.Temp);
    }

    private void Update()
    {
        if (!_isInitialized)
        {
            NativeArray<TilemapBlobAssetReference> query = UtilsClass.GetComponentDataArray<TilemapBlobAssetReference>(Allocator.Temp);

            gridWidth = query[0].tilemapCellBounds.Value.size.x;
            gridHeight = query[0].tilemapCellBounds.Value.size.y;
            originPosX = query[0].tilemapCellBounds.Value.originPosition.x;
            originPosY = query[0].tilemapCellBounds.Value.originPosition.y;

            _grid = new(
                GridSO.CreateInstance(gridWidth, gridHeight, gridCellSize),
                new Vector3(originPosX, originPosY),
                query[0].tilemapCellBounds.Value.tileTypeArray.ToArray());

            query.Dispose();

            _isInitialized = true;
        }

        //if (Input.GetMouseButtonDown(0))
        //{
        //    _grid.SetValue(UtilsClass.GetMouseWorldPosition(), 13);
        //}

        if (Input.GetMouseButtonDown(1))
        {
            Debug.Log(_grid.GetValue(UtilsClass.GetMouseWorldPosition()));
        }
    }
}
