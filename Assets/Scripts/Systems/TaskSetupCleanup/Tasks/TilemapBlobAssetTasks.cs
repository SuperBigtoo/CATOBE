using Assets.Scripts.Services;
using Assets.Scripts.Systems.PathFinding.DOTS_PathFinding;
using Unity.Collections;
using Unity.Entities;
using Unity.Mathematics;

namespace Assets.Scripts.Systems.TaskSetupCleanup.Tasks
{
    public class CreateTilemapBlobAssetTask : TaskRoot
    {
        private readonly TilemapInitiator _tilemapInitiator;

        public CreateTilemapBlobAssetTask(TilemapInitiator tilemapInitiator)
        {
            _tilemapInitiator = tilemapInitiator;
        }

        public override void Execute()
        {
            // Create Tilemap Blob Asset Reference Singleton
            CreatingTilemapBlobAssetReference();

            // Call next task
            base.Execute();
        }

        private void CreatingTilemapBlobAssetReference()
        {
            var tilemapSingleton = _tilemapInitiator;
            var originPosition = tilemapSingleton.OriginPosition;
            var gridSize = tilemapSingleton.GridSize;
            var tileNodes = tilemapSingleton.TileNodes;

            // Create initial blob
            var builder = new BlobBuilder(Allocator.Temp);
            ref var root = ref builder.ConstructRoot<TilemapCellBounds>();
            var tileTypeArrayBuilder = builder.Allocate(ref root.tileTypeArray, tileNodes.Length);
            var tileNodeArrayBuilder = builder.Allocate(ref root.tileNodeArray, tileNodes.Length);

            root.originPosition = new int2((int)originPosition.x, (int)originPosition.y);
            root.size = gridSize;

            // Fill the blob arrays with tile data
            for (int i = 0; i < tileNodes.Length; i++)
            {
                tileTypeArrayBuilder[i] = tileNodes[i];
            }

            // Initialize the tileNodeArrayBuilder with Node data
            for (int y = 0; y < gridSize.y; y++)
            {
                for (int x = 0; x < gridSize.x; x++)
                {
                    Node pathNode = new()
                    {
                        x = x + AStarDOTSJobSystem.NODE_TILE_OFFSET,
                        y = y + AStarDOTSJobSystem.NODE_TILE_OFFSET,
                        cameFromNodeIndex = AStarDOTSJobSystem.NODE_INDEX_INVALID,
                        index = AStarDOTSJobSystem.CalculateIndex(x, y, gridSize.x)
                    };
                    pathNode.type = tileTypeArrayBuilder[pathNode.index];
                    pathNode.gCost = float.MaxValue;

                    tileNodeArrayBuilder[pathNode.index] = pathNode;
                }
            }

            var tilemapCellBounds = builder.CreateBlobAssetReference<TilemapCellBounds>(Allocator.Persistent);
            builder.Dispose();

            // Create singleton entity with the blob asset reference
            UtilsClass.EntityManager.CreateSingleton(new TilemapBlobAssetReference
            {
                Value = tilemapCellBounds
            });
            //Debug.Log($"TilemapBlobAssetReference created. Origin: {root.originPosition}, Size: {root.size.x}x{root.size.y}, Total Nodes: {tileNodes.Length}");
        }
    }

    public class DisposeTilemapBlobAssetTask : TaskRoot
    {
        public override void Execute()
        {
            // Dispose Tilemap Blob Asset Reference Singleton
            DisposeTilemapBlobAssetReference();
            // Call next task
            base.Execute();
        }
        private void DisposeTilemapBlobAssetReference()
        {
            UtilsClass.DisposeSingletonEntity<TilemapBlobAssetReference>();
        }
    }
}
