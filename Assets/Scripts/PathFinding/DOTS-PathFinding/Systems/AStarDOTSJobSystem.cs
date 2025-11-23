using Unity.Burst;
using Unity.Collections;
using Unity.Entities;
using Unity.Mathematics;
using UnityEngine;

namespace Assets.Scripts.PathFinding.DOTS_PathFinding
{
    // The A* Pathfinding System using DOTS and Jobs
    [BurstCompile]
    //[UpdateAfter(typeof(UnitMoveOrderSystem))]
    public partial struct AStarDOTSJobSystem : ISystem
    {
        //private ComponentLookup<PathPositionIndex> _pathPositionIndexLookup;
        //private ComponentLookup<PathfindingParams> _pathfindingParamsLookup;
        //private BufferLookup<PathPositionBuffer> _pathPositionBufferLookup;

        private readonly BlobAssetReference<TilemapCellBounds> BlobRef => SystemAPI.GetSingleton<TilemapBlobAssetReference>().Value;

        private const float _timeInterval = 0.2f; // 0.2f: 1 check per 12 frames at 60 FPS;
        private float _timer;

        public void OnCreate(ref SystemState state)
        {
            state.RequireForUpdate<PathFindingRequestTag>();
            //_pathPositionIndexLookup = state.GetComponentLookup<PathPositionIndex>();
            //_pathfindingParamsLookup = state.GetComponentLookup<PathfindingParams>();
            //_pathPositionBufferLookup = state.GetBufferLookup<PathPositionBuffer>();
        }

        [BurstCompile]
        public void OnUpdate(ref SystemState state)
        {          
            _timer -= SystemAPI.Time.DeltaTime;
            if (_timer > 0f)
                return;

            _timer = _timeInterval;

            // Update the Lookups for the entity
            //_pathPositionIndexLookup.Update(ref state);
            //_pathfindingParamsLookup.Update(ref state);
            //_pathPositionBufferLookup.Update(ref state);

            //var ecbSingleton = SystemAPI.GetSingleton<EndSimulationEntityCommandBufferSystem.Singleton>();
            //var ecb = ecbSingleton.CreateCommandBuffer(state.WorldUnmanaged).AsParallelWriter();

            AStarDOTSJob aStarJob = new()
            {
                blobRef = BlobRef,
            };
            // 1. Pass the system's current dependency handle INTO the schedule call.
            //    This ensures your job waits for any previous jobs it might depend on.
            // 2. Assign the NEW handle returned by ScheduleParallel() back to state.Dependency.
            //    This tells all future systems that they must wait for your job to finish.
            state.Dependency = aStarJob.ScheduleParallel(state.Dependency);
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

            int closestNodeIndex = GameGlobalsSystem.NODE_INDEX_INVALID;
            for (int y = 0; y < gridSize.y; y++)
            {
                for (int x = 0; x < gridSize.x; x++)
                {
                    float2 nodePos = new(x + GameGlobalsSystem.NODE_TILE_OFFSET, y + GameGlobalsSystem.NODE_TILE_OFFSET);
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
        public partial struct AStarDOTSJob : IJobEntity
        {
            [ReadOnly] public BlobAssetReference<TilemapCellBounds> blobRef;

            public void Execute(
                ref PathPositionIndex pathIndex,
                ref PathfindingParams pathParams,
                ref DynamicBuffer<PathPositionBuffer> pathPositionBuffer,
                in PathFindingRequestTag requestTag)
            {
                var gridSize = blobRef.Value.size;
                //ref BlobArray<int> tileTypeArray = ref blobRef.Value.tileTypeArray;
                ref BlobArray<Node> tileNodeArray = ref blobRef.Value.tileNodeArray;

                var startPos = pathParams.startPosition;
                var endPos = pathParams.endPosition;

                // If !isFindPath then no need to find a path
                //if (pathParams.isFindPath == true)
                {
                    // test
                    //Debug.Log($"startPos: {startPos}, endPos: {endPos}");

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
                    int2 gridSizeNew = new int2(TR.x - DL.x + 1, TR.y - DL.y + 1);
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

                    // openList & closedList
                    NativeList<int> openList = new(Allocator.Temp);
                    NativeList<int> closedList = new(Allocator.Temp);

                    int endNodeIndex = CalculateReferenceIndex(endPos, DL, gridSize, gridSizeNew);
                    Node startNode = newPathNodeArray[CalculateReferenceIndex(startPos, DL, gridSize, gridSizeNew)];
                    startNode.gCost = 0;
                    newPathNodeArray[startNode.index] = startNode;

                    openList.Add(startNode.index);

                    while (openList.Length > 0)
                    {
                        int curNodeIndex = GetLowestCostFNodeIndex(openList, newPathNodeArray);
                        Node curNode = newPathNodeArray[curNodeIndex];

                        // If reached end node
                        if (curNodeIndex == endNodeIndex)
                            break;

                        // Remove current node from Open List & add it to the Closed List
                        for (int i = 0; i < openList.Length; i++)
                        {
                            if (openList[i] == curNodeIndex)
                            {
                                openList.RemoveAt(i);
                                break;
                            }
                        }
                        closedList.Add(curNodeIndex);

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
                            if (closedList.Contains(neighbourNodeIndex))
                            {
                                // already searched this node
                                continue;
                            }

                            // check if the neighbourNode is walkable
                            Node neighbourNode = newPathNodeArray[neighbourNodeIndex];
                            if (neighbourNode.type == GameGlobalsSystem.NODE_BLOCK)
                            {
                                // not walkable
                                continue;
                            }

                            float2 curNodePos = new(curNode.x, curNode.y);
                            float tentativeGCost = curNode.gCost + CalculateDistanceCost(curNodePos, neighbourPos);
                            if (tentativeGCost < neighbourNode.gCost)
                            {
                                neighbourNode.cameFromNodeIndex = curNodeIndex;
                                neighbourNode.gCost = tentativeGCost;
                                newPathNodeArray[neighbourNodeIndex] = neighbourNode;

                                // if not in open list then add it
                                if (!openList.Contains(neighbourNode.index))
                                {
                                    openList.Add(neighbourNode.index);
                                }
                            }
                        }
                    }

                    Node endNode = newPathNodeArray[endNodeIndex];
                    if (endNode.cameFromNodeIndex == GameGlobalsSystem.NODE_INDEX_INVALID)
                    {
                        // Couldn't find a path
                        //Debug.Log("Couldn't find a path!");
                        pathIndex = new PathPositionIndex { Value = -1 };
                        pathParams.isPathReady = false;
                    }
                    else
                    {
                        // Found a path
                        //Debug.Log("Found a path!");
                        CalculatePath(newPathNodeArray, endNode, pathPositionBuffer);
                        pathIndex = new PathPositionIndex { Value = pathPositionBuffer.Length - (1 + GameGlobalsSystem.PATH_POSITION_INDEX_OFFSET) };
                        pathParams.isPathReady = true;
                    }

                    // Dispose Native Array and Native Lists when done
                    newPathNodeArray.Dispose();
                    neighbourOffsetArray.Dispose();
                    openList.Dispose();
                    closedList.Dispose();
                }
            }

            // Calculate the distance between two nodes
            private readonly float CalculateDistanceCost(float2 a, float2 b)
            {            
                float deltaX = math.abs(a.x - b.x);
                float deltaY = math.abs(a.y - b.y);
                float remaining = math.abs(deltaX - deltaY);

                return GameGlobalsSystem.MOVE_DIAGONAL_COST * math.min(deltaX, deltaY) + GameGlobalsSystem.MOVE_STRAIGHT_COST * remaining;
            }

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
                if (endNode.cameFromNodeIndex != GameGlobalsSystem.NODE_INDEX_INVALID)
                {
                    // If found the path then clear existing path positions
                    pathPositionBuffer.Clear();
                    pathPositionBuffer.Add(new PathPositionBuffer { Value = new float2(endNode.x, endNode.y) });

                    // Backtrack from end node to start node, adding each node's position to the path buffer in reverse order
                    // until reaching the start node. the start node's cameFromNodeIndex should be NODE_INDEX_INVALID so the loop ends there
                    Node currentNode = endNode;
                    while (currentNode.cameFromNodeIndex != GameGlobalsSystem.NODE_INDEX_INVALID)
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