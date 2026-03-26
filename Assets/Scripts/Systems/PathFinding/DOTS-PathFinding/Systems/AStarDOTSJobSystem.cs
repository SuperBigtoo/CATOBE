using System;
using Unity.Burst;
using Unity.Collections;
using Unity.Entities;
using Unity.Jobs;
using Unity.Mathematics;

namespace Assets.Scripts.Systems.PathFinding.DOTS_PathFinding
{
    /// <summary>
    /// The A* Pathfinding System using DOTS and Jobs
    /// </summary>
    [BurstCompile]
    public partial struct AStarDOTSJobSystem : ISystem
    {
        // AStar Pathfinding Constants
        public const int NODE_BLOCK = 0; // Represents a block in the grid
        public const int NODE_OPEN = 1; // Represents an open node in the grid
        public const int NODE_ALLOWABLE = 2; // Represents an walkable node if it's a starting point or ending point
        public const int NODE_INDEX_INVALID = int.MaxValue; // Represents the start node in the grid
        public const float MOVE_STRAIGHT_COST = 10f; // Cost for horizontal movement
        public const float MOVE_DIAGONAL_COST = 14f; // Cost for vertical movement
        public const float NODE_TILE_OFFSET = 0.5f; // Move Tile Offset
        public const int PATH_POSITION_INDEX_OFFSET = 1; // Offset for Path Position Index
        public const int PATH_POSITION_INDEX_INVALID = -1; // Invalid Path Position Index

        private EntityQuery _pathRequestQuery;

        private ComponentLookup<PathPositionIndex> _pathPositionIndexLookup;
        private ComponentLookup<PathfindingParams> _pathfindingParamsLookup;
        private BufferLookup<PathPositionBuffer> _pathPositionBufferLookup;

        private const float _timeInterval = 0.2f; // 0.2f: 1 check per 12 frames at 60 FPS;
        private float _timer;

        public void OnCreate(ref SystemState state)
        {
            _pathRequestQuery = SystemAPI.QueryBuilder()
                .WithAll<PathfindingRequestTag, PathfindingParams, PathPositionIndex, PathPositionBuffer>()
                .Build();

            _pathPositionIndexLookup = state.GetComponentLookup<PathPositionIndex>(false);
            _pathfindingParamsLookup = state.GetComponentLookup<PathfindingParams>(false);
            _pathPositionBufferLookup = state.GetBufferLookup<PathPositionBuffer>(false);
        }

        [BurstCompile]
        public void OnUpdate(ref SystemState state)
        {
            // Timer to control how often the system runs
            _timer -= SystemAPI.Time.DeltaTime;
            if (_timer > 0f)
                return;
            _timer = _timeInterval;

            // Update the Lookups for the entity
            _pathPositionIndexLookup.Update(ref state);
            _pathfindingParamsLookup.Update(ref state);
            _pathPositionBufferLookup.Update(ref state);

            // Get all entities with pathfinding requests
            NativeArray<Entity> entities = _pathRequestQuery.ToEntityArray(Allocator.TempJob);
            if (entities.Length == 0)
            {
                entities.Dispose();
                //Debug.Log("No pathfinding requests found.");
                return;
            }

            // Create the command buffer to use inside the job
            var ecbSingleton = SystemAPI.GetSingleton<EndSimulationEntityCommandBufferSystem.Singleton>();
            var ecbWriter = ecbSingleton.CreateCommandBuffer(state.WorldUnmanaged).AsParallelWriter();

            AStarDOTSJob aStarJob = new()
            {
                Entities = entities,
                EcbWriter = ecbWriter,
                BlobRef = SystemAPI.GetSingleton<TilemapBlobAssetReference>().Value,
                PathParamsLookup = _pathfindingParamsLookup,
                PathIndexLookup = _pathPositionIndexLookup,
                PathBufferLookup = _pathPositionBufferLookup,
            };
            // 1. Pass the system's current dependency handle INTO the schedule call.
            //    This ensures your job waits for any previous jobs it might depend on.
            // 2. Assign the NEW handle returned by Schedule() back to state.Dependency.
            //    This tells all future systems that they must wait for your job to finish.
            // 3. Schedule with Batch Count = 1
            //    This forces 1 entity per batch, spreading load across ALL workers
            state.Dependency = aStarJob.Schedule(entities.Length, 1, state.Dependency);
            state.Dependency = entities.Dispose(state.Dependency);

            //Debug.Log($"A* Pathfinding Job scheduled for {entities.Length} entities.");
        }

        // Calculate the index in a 1D array from 2D coordinates
        public static int CalculateIndex(int x, int y, int gridWidth)
        {
            return x + y * gridWidth;
        }

        // Calculate the index in a 1D array from float2 grid position and grid size
        public static int CalculateIndex(float2 gridPos, int2 gridSize)
        {
            // Check if the position is outside the grid
            if (!IsPositionInsideGrid(gridPos, gridSize.x))
            {
                int index = GetNearestNodeIndex(gridPos, gridSize);
                return index;
            }
            else
            {
                // Position is inside the grid, then calculate the index directly
                int x = (int)gridPos.x;
                int y = (int)gridPos.y;
                return CalculateIndex(x, y, gridSize.x);
            }
        }

        // Get the nearest node index if the position is outside the grid
        public static int GetNearestNodeIndex(float2 currentPos, int2 gridSize)
        {
            float minDistance = float.MaxValue;

            int closestNodeIndex = NODE_INDEX_INVALID;
            for (int y = 0; y < gridSize.y; y++)
            {
                for (int x = 0; x < gridSize.x; x++)
                {
                    float2 nodePos = new(x + NODE_TILE_OFFSET, y + NODE_TILE_OFFSET);
                    float distance = math.distance(currentPos, nodePos);
                    if (distance < minDistance)
                    {
                        minDistance = distance;
                        closestNodeIndex = CalculateIndex(x, y, gridSize.x);
                    }
                }
            }
            return closestNodeIndex;
        }

        // Get the nearest node index from a given pathNodeArray
        public static int GetNearestNodeIndex(NativeArray<Node> pathNodeArray, float2 currentPos, int2 gridSize)
        {
            float minDistance = float.MaxValue;

            int closestNodeIndex = CalculateIndex((int)currentPos.x, (int)currentPos.y, gridSize.x);
            for (int i = 0; i < pathNodeArray.Length; i++)
            {
                Node node = pathNodeArray[i];
                float2 nodePos = new(node.x, node.y);
                float distance = math.distance(currentPos, nodePos);
                if (distance < minDistance)
                {
                    minDistance = distance;
                    closestNodeIndex = node.index;
                }
            }
            return closestNodeIndex;
        }

        // Calculate the reference index in the new grid segment area
        public static int CalculateReferenceIndex(float2 gridPos, int2 DL, int2 gridSize, int2 gridSizeNew)
        {
            int indexDL = CalculateIndex(DL.x, DL.y, gridSize.x);
            int newY = (int)gridPos.y - DL.y;
            return ((int)gridPos.x + ((int)gridPos.y * gridSize.x)) - (indexDL + (gridSize.x - gridSizeNew.x) * newY);
        }

        // Check if the position is inside the grid
        public static bool IsPositionInsideGrid(float2 gridPos, float2 gridSize)
        {
            return
                gridPos.x >= 0 &&
                gridPos.y >= 0 &&
                gridPos.x < gridSize.x &&
                gridPos.y < gridSize.y;
        }

        // Check if the position is inside the defined DL and TR bounds
        public static bool IsPositionInsideGrid(float2 gridPos, int2 DL, int2 TR)
        {
            return
                gridPos.x > DL.x &&
                gridPos.y > DL.y &&
                gridPos.x < TR.x &&
                gridPos.y < TR.y;
        }

        // The A* Pathfinding Job
        [BurstCompile]
        public struct AStarDOTSJob : IJobParallelFor
        {
            [Unity.Collections.ReadOnly] public NativeArray<Entity> Entities;
            [Unity.Collections.ReadOnly] public BlobAssetReference<TilemapCellBounds> BlobRef;

            [NativeDisableParallelForRestriction] public ComponentLookup<PathfindingParams> PathParamsLookup;
            [NativeDisableParallelForRestriction] public ComponentLookup<PathPositionIndex> PathIndexLookup;
            [NativeDisableParallelForRestriction] public BufferLookup<PathPositionBuffer> PathBufferLookup;

            public EntityCommandBuffer.ParallelWriter EcbWriter;

            public void Execute(int index)
            {
                Entity entity = Entities[index];
                PathfindingParams pathParams = PathParamsLookup[entity];
                PathPositionIndex pathIndex = PathIndexLookup[entity];
                DynamicBuffer<PathPositionBuffer> pathPositionBuffer = PathBufferLookup[entity];

                int2 gridSize = BlobRef.Value.size;
                ref BlobArray<Node> tileNodeArray = ref BlobRef.Value.tileNodeArray;

                float2 startPos = pathParams.startPosition;
                float2 endPos = pathParams.endPosition;
                pathParams.isPathReady = false;

                // 1.) find the radius between startPos and endPos by distance
                // assume y:0 for startPos and endPos, startPos x: 15 and endPos x: 18. the distance is 3
                int radius = (int)math.round(math.distance(startPos, endPos));
                //Debug.Log($"radius: {radius++}");
                radius += 3; // add "number" to radius to make sure the area is big enough

                // 2.) find DL and TR positions
                int2 DL = new int2(-1 * radius, -1 * radius) + new int2((int)startPos.x, (int)startPos.y);
                // check if DL is outside the grid
                {
                    if (DL.x < 0) DL.x = 0;
                    if (DL.y < 0) DL.y = 0;
                }
                int2 TR = new int2(1 * radius, 1 * radius) + new int2((int)startPos.x, (int)startPos.y);
                // check if TR is outside the grid
                {
                    if (TR.x >= gridSize.x) TR.x = gridSize.x - 1;
                    if (TR.y >= gridSize.y) TR.y = gridSize.y - 1;
                }
                //Debug.Log($"DL: {DL}, TR: {TR}");

                // 3.) make an segment area to limit the pathfinding search area
                // create new grid size
                int2 gridSizeNew = new(TR.x - DL.x + 1, TR.y - DL.y + 1);
                //Debug.Log($"gridSizeNew: {gridSizeNew}");

                // create new tile array
                NativeArray<Node> newPathNodeArray = new(gridSizeNew.x * gridSizeNew.y, Allocator.Temp);
                for (int y = DL.y; y <= TR.y; y++)
                {
                    for (int x = DL.x; x <= TR.x; x++)
                    {
                        int newIndex = CalculateIndex(x - DL.x, y - DL.y, gridSizeNew.x);
                        Node pathNode = tileNodeArray[CalculateIndex(x, y, gridSize.x)];
                        pathNode.hCost = CalculateDistanceCost(new float2(pathNode.x, pathNode.y), endPos);
                        pathNode.index = newIndex;
                        newPathNodeArray[newIndex] = pathNode;
                    }
                }

                //int newPathNodeArrayLength = newPathNodeArray.Length;
                //Debug.Log($"newTileArray: {newPathNodeArrayLength}");
                //Debug.Log($"DL Node: index({newPathNodeArray[0].index}) pos({newPathNodeArray[0].x}, {newPathNodeArray[0].y})");
                //Debug.Log($"TR Node: index({newPathNodeArray[newPathNodeArrayLength - 1].index}) pos({newPathNodeArray[newPathNodeArrayLength - 1].x}, {newPathNodeArray[newPathNodeArrayLength - 1].y})");

                // 5.) to use the actual Pos x, y from game world position to refer to the index of the node segment area
                // this is done in CalculateReferenceIndex function
                // reference point is (x + (y * sizeOriginal.x)) - (indexDL + (sizeOriginal.x - sizeNew.x) * yNew)
                // use this reference point in newPathNodeArray
                // example: startPos
                //int referenceStartPoint = -1;
                //{
                //    int indexDL = CalculateIndex(DL.x, DL.y, gridSize.x);
                //    int newY = (int)startPos.y - DL.y;
                //    referenceStartPoint = ((int)startPos.x + ((int)startPos.y * gridSize.x)) - (indexDL + (gridSize.x - gridSizeNew.x) * newY);
                //    Debug.Log($"indexDL: {indexDL}, newY: {newY}, referencePoint: {referenceStartPoint}");
                //}

                // Offset neighbour node array
                NativeArray<int2> neighbourOffsetArray = new(8, Allocator.Temp);
                neighbourOffsetArray[0] = new int2(-1, 0);   // Left
                neighbourOffsetArray[1] = new int2(+1, 0);   // Right
                neighbourOffsetArray[2] = new int2(0, +1);   // Up
                neighbourOffsetArray[3] = new int2(0, -1);   // Down
                neighbourOffsetArray[4] = new int2(-1, -1);  // Left Down
                neighbourOffsetArray[5] = new int2(-1, +1);  // Left Up
                neighbourOffsetArray[6] = new int2(+1, -1);  // Right Down
                neighbourOffsetArray[7] = new int2(+1, +1);  // Right Up

                // Use a MinHeap for the open list and a boolean array for the closed list
                var openList = new NativeMinHeap(Allocator.Temp, newPathNodeArray);
                var closedList = new NativeArray<bool>(newPathNodeArray.Length, Allocator.Temp, NativeArrayOptions.ClearMemory);

                int endNodeIndex = CalculateReferenceIndex(endPos, DL, gridSize, gridSizeNew);
                Node endNode = newPathNodeArray[endNodeIndex];
                endNode.type = NODE_OPEN; // make sure the end node is walkable
                newPathNodeArray[endNodeIndex] = endNode;

                Node startNode = newPathNodeArray[CalculateReferenceIndex(startPos, DL, gridSize, gridSizeNew)];
                startNode.type = NODE_OPEN; // make sure the start node is walkable
                startNode.gCost = 0;
                newPathNodeArray[startNode.index] = startNode;

                openList.Enqueue(startNode.index);

                while (openList.Count > 0)
                {
                    int curNodeIndex = openList.Dequeue();
                    Node curNode = newPathNodeArray[curNodeIndex];

                    // If reached end node
                    if (curNodeIndex == endNodeIndex)
                        break;

                    // The node is processed, so add it to the closed list
                    closedList[curNodeIndex] = true;

                    // cycle through the offset
                    for (int i = 0; i < neighbourOffsetArray.Length; i++)
                    {
                        int2 neighbourOffset = neighbourOffsetArray[i];
                        float2 neighbourPos = new(curNode.x + neighbourOffset.x, curNode.y + neighbourOffset.y);

                        // check if the neighbourPos is inside the grid segment area
                        if (!IsPositionInsideGrid(neighbourPos, DL, TR))
                        {
                            // neighbour not valid
                            continue;
                        }

                        // check if the neighbourNodeIndex is already in closed list
                        int neighbourNodeIndex = CalculateReferenceIndex(neighbourPos, DL, gridSize, gridSizeNew);
                        if (closedList[neighbourNodeIndex])
                        {
                            // already searched this node
                            continue;
                        }

                        // check if the neighbourNode is walkable
                        Node neighbourNode = newPathNodeArray[neighbourNodeIndex];
                        if (neighbourNode.type == NODE_BLOCK || neighbourNode.type == NODE_ALLOWABLE)
                        {
                            // not walkable
                            continue;
                        }

                        float2 curNodePos = new(curNode.x, curNode.y);
                        float tentativeGCost = curNode.gCost + CalculateDistanceCost(curNodePos, neighbourPos);
                        // check if the new path to neighbour is better
                        if (tentativeGCost < neighbourNode.gCost)
                        {
                            neighbourNode.cameFromNodeIndex = curNodeIndex;
                            neighbourNode.gCost = tentativeGCost;
                            newPathNodeArray[neighbourNodeIndex] = neighbourNode;

                            // Enqueue the neighbor to the open list
                            openList.Enqueue(neighbourNode.index);
                        }
                    }
                }

                endNode = newPathNodeArray[endNodeIndex];
                if (endNode.cameFromNodeIndex == NODE_INDEX_INVALID)
                {
                    // Couldn't find a path
                    //Debug.Log("Couldn't find a path!");
                    pathIndex.Value = PATH_POSITION_INDEX_INVALID;
                }
                else
                {
                    // Found a path
                    //Debug.Log("Found a path!");
                    CalculatePath(newPathNodeArray, endNode, pathPositionBuffer);
                    pathIndex.Value = pathPositionBuffer.Length - (1 + PATH_POSITION_INDEX_OFFSET);
                    // Mark path as ready
                    pathParams.isPathReady = true;
                }

                // Update the component data            
                PathParamsLookup[entity] = pathParams;
                PathIndexLookup[entity] = pathIndex;

                // Set request tag to disabled so it won't be processed again next frame
                EcbWriter.SetComponentEnabled<PathfindingRequestTag>(index, entity, false);

                // Set PathSyncRequestTag to notify the Path Sync System to sync the path to MonoBehaviour world
                EcbWriter.SetComponentEnabled<PathSyncRequestTag>(index, entity, true);

                //Debug.Log($"A* Pathfinding Job completed for Entity: {entity.Index}, Path Length: {pathPositionBuffer.Length}");

                // Dispose Native Array and Native Lists when done
                newPathNodeArray.Dispose();
                neighbourOffsetArray.Dispose();
                openList.Dispose();
                closedList.Dispose();
            }

            // Calculate the distance between two nodes
            private readonly float CalculateDistanceCost(float2 a, float2 b)
            {
                float deltaX = math.abs(a.x - b.x);
                float deltaY = math.abs(a.y - b.y);
                float remaining = math.abs(deltaX - deltaY);

                return MOVE_DIAGONAL_COST * math.min(deltaX, deltaY) + MOVE_STRAIGHT_COST * remaining;
            }

            [Obsolete]
            // Not used anymore since using MinHeap for open list
            // Get the node index with the lowest F cost from the open list
            private readonly int GetLowestCostFNodeIndex(NativeList<int> openList, NativeArray<Node> pathNodeArray)
            {
                Node lowestCostPathNode = pathNodeArray[openList[0]];

                for (int i = 1; i < openList.Length; i++)
                {
                    Node tempPathNode = pathNodeArray[openList[i]];

                    if (tempPathNode.FCost < lowestCostPathNode.FCost)
                        lowestCostPathNode = tempPathNode;
                }
                return lowestCostPathNode.index;
            }

            // Calculate the final path from the end node to the start node
            private readonly void CalculatePath(NativeArray<Node> pathNodeArray, Node endNode, DynamicBuffer<PathPositionBuffer> pathPositionBuffer)
            {
                if (endNode.cameFromNodeIndex != NODE_INDEX_INVALID)
                {
                    // If found the path then clear existing path positions
                    pathPositionBuffer.Clear();
                    pathPositionBuffer.Add(new PathPositionBuffer { Value = new float2(endNode.x, endNode.y) });

                    // Backtrack from end node to start node, adding each node's position to the path buffer in reverse order
                    // until reaching the start node. the start node's cameFromNodeIndex should be NODE_INDEX_INVALID so the loop ends there
                    Node currentNode = endNode;
                    while (currentNode.cameFromNodeIndex != NODE_INDEX_INVALID)
                    {
                        Node cameFromNode = pathNodeArray[currentNode.cameFromNodeIndex];
                        pathPositionBuffer.Add(new PathPositionBuffer { Value = new float2(cameFromNode.x, cameFromNode.y) });
                        currentNode = cameFromNode;
                    }
                }
            }
        }
    }
}