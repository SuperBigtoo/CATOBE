using Assets.Scripts.ScriptableObjects;
using Assets.Scripts.Services;
using Assets.Scripts.Systems.PathFinding.DOTS_PathFinding;
using Unity.Collections;
using UnityEngine;

namespace Assets.Scripts.Systems.Grid
{
    public class GridManager : MonoBehaviour
    {
        [SerializeField] private GridDataSO gridData;
        private int gridWidth;
        private int gridHeight;
        private float gridCellSize = 1f;
        private float originPosX = 0f;
        private float originPosY = 0f;
        private Grid _grid;
        private bool _isInitialized = false;
        [SerializeField] private bool _debugMode = true;
        [SerializeField] private bool _useGridDataFromSO = false;

        void Start() { }

        void Update()
        {
            if (!_debugMode)
                return;

            if (!_isInitialized)
            {
                NativeArray<TilemapBlobAssetReference> query = UtilsClass.GetComponentDataArray<TilemapBlobAssetReference>(Allocator.Temp);

                if (_useGridDataFromSO)
                {
                    _grid = new(
                        gridData,
                        new Vector3(originPosX, originPosY),
                        query[0].Value.Value.tileTypeArray.ToArray());
                }
                else
                {
                    gridWidth = query[0].Value.Value.size.x;
                    gridHeight = query[0].Value.Value.size.y;
                    originPosX = query[0].Value.Value.originPosition.x;
                    originPosY = query[0].Value.Value.originPosition.y;

                    _grid = new(
                        GridDataSO.CreateInstance(gridWidth, gridHeight, gridCellSize),
                        new Vector3(originPosX, originPosY),
                        query[0].Value.Value.tileTypeArray.ToArray());
                }

                query.Dispose();
                _isInitialized = true;
            }

            //if (Input.GetMouseButtonDown(0))
            //{
            //    _grid.SetValue(UtilsClass.GetMouseWorldPosition(), 13);
            //}

            //if (Input.GetMouseButtonDown(1))
            //{
            //    Debug.Log(_grid.GetValue(UtilsClass.GetMouseWorldPosition()));
            //}
        }
    }
}
