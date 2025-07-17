using Unity.Burst;
using Unity.Collections;
using Unity.Entities;
using Unity.Jobs;
using Unity.Mathematics;

namespace Assets.Scripts.PathFinding.DOTS_PathFinding
{
    public partial struct AStarDOTSJobSystem : ISystem
    {
        private ComponentLookup<PathPositionIndex> _pathPositionIndexLookup;
        private ComponentLookup<PathfindingParams> _pathfindingParamsLookup;
        private BufferLookup<PathPositionBuffer> _pathPositionBufferLookup;

        private const float _timeInterval = 0.2f; // 0.2f: 1 check per 12 frames at 60 FPS;
        private float _timer;

        [BurstCompile]
        public void OnCreate(ref SystemState state)
        {
            state.RequireForUpdate<PathFindingTag>();
            _pathPositionIndexLookup = state.GetComponentLookup<PathPositionIndex>();
            _pathfindingParamsLookup = state.GetComponentLookup<PathfindingParams>();
            _pathPositionBufferLookup = state.GetBufferLookup<PathPositionBuffer>();
        }

        [BurstCompile]
        public void OnUpdate(ref SystemState state)
        {          
            _timer -= SystemAPI.Time.DeltaTime;
            if (_timer > 0f)
                return;

            _timer = _timeInterval;

            // Update the Lookups for the entity
            _pathPositionIndexLookup.Update(ref state);
            _pathfindingParamsLookup.Update(ref state);
            _pathPositionBufferLookup.Update(ref state);

            var intBlobArraySingleton = SystemAPI.GetSingleton<TilemapBoundsSingleton>();
            ref FlatArray2D intBlobArray = ref intBlobArraySingleton.blobReference.Value;
            var ecb = new EntityCommandBuffer(Allocator.Temp);

            NativeList<JobHandle> jobHandleList = new(Allocator.Temp);
            NativeList<AStarDOTSJob> aStarDOTSJobs = new(Allocator.Temp);

            foreach ( var(
                pathParams,
                entity)
                in SystemAPI.Query<
                    RefRW<PathfindingParams>>().WithEntityAccess().WithAll<PathFindingTag>())
            {
                //// Skip if not finding path
                //if (!pathParams.ValueRO.isFindPath)
                //{
                //    //Debug.Log("Skip finding path");
                //    continue;
                //}

                // Start and End are the same, no pathfinding needed
                var startNodeIndex = GetNearestNodeIndex(pathParams.ValueRO.startPosition, intBlobArray.size);
                var endNodeIndex = GetNearestNodeIndex(pathParams.ValueRO.endPosition, intBlobArray.size);
                if (startNodeIndex.Equals(endNodeIndex))
                {
                    //Debug.Log("Start and End are the same, no pathfinding needed.");
                    pathParams.ValueRW.isFindPath = false;
                    pathParams.ValueRW.isFollowPath = false;
                    ecb.RemoveComponent<PathFindingTag>(entity);
                    continue;
                }

                //Debug.Log($"Find Path!");                
                //NativeArray<int> tileIndexArray = CalculateTileIndex(Allocator.TempJob, ref intBlobArray.array);

                AStarDOTSJob aStarJob = new()
                {
                    gridSize = intBlobArray.size,
                    pathNodeArray = GetPathNodeArray(intBlobArray.size, ref intBlobArray.array),
                    startPos = pathParams.ValueRO.startPosition,
                    endPos = pathParams.ValueRO.endPosition,
                    entity = entity,
                    pathPositionBufferLookup = _pathPositionBufferLookup,
                    pathPositionIndexLookup = _pathPositionIndexLookup
                };
                //aStarJob.Run();
                JobHandle handle = aStarJob.Schedule(state.Dependency);
                jobHandleList.Add(handle);
                state.Dependency = handle;

                aStarDOTSJobs.Add(aStarJob);

                // set the component after processing
                pathParams.ValueRW.isFindPath = false;
            }

            // Combine dependencies and ensure safety before using the lookups again
            var combinedHandle = JobHandle.CombineDependencies(jobHandleList.AsArray());
            combinedHandle.Complete();

            foreach (var astarJob in aStarDOTSJobs)
            {
                new SetBufferPathJob
                {
                    entity = astarJob.entity,
                    gridSize = astarJob.gridSize,
                    pathNodeArray = astarJob.pathNodeArray,
                    pathParamsLookup = _pathfindingParamsLookup,
                    pathPositionIndexLookup = _pathPositionIndexLookup,
                    pathPositionBufferLookup = _pathPositionBufferLookup
                }.Run();
            }

            ecb.Playback(state.EntityManager);
            ecb.Dispose();
        }

        private NativeArray<Node> GetPathNodeArray(int2 gridSize, ref BlobArray<int> blobArray)
        {
            NativeArray<Node> pathNodeArray = new(gridSize.x * gridSize.y, Allocator.TempJob);

            for (int y = 0; y < gridSize.y; y++)
            {
                for (int x = 0; x < gridSize.x; x++)
                {
                    Node pathNode = new();
                    pathNode.x = x + GameGlobalsSystem.NODE_TILE_OFFSET;
                    pathNode.y = y + GameGlobalsSystem.NODE_TILE_OFFSET;
                    pathNode.index = CalculateIndex(x, y, gridSize.x);
                    pathNode.type = blobArray[pathNode.index];
                    pathNode.gCost = float.MaxValue;

                    pathNode.cameFromNodeIndex = GameGlobalsSystem.NODE_INVALID;

                    pathNodeArray[pathNode.index] = pathNode;
                }
            }

            return pathNodeArray;
        }

        public static int CalculateIndex(int x, int y, int gridWidth)
        {
            // Calculate the index in a 1D array from 2D coordinates
            return x + y * gridWidth;
        }

        public static int GetNearestNodeIndex(float2 currentPos, int2 gridSize)
        {
            float minDistance = float.MaxValue;

            int closestNodeIndex = GameGlobalsSystem.NODE_INVALID;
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

        private readonly NativeArray<int> CalculateTileIndex(Allocator allocator, ref BlobArray<int> blobArray)
        {
            NativeArray<int> tileIndex = new(blobArray.Length, allocator);

            for (int i = 0; i < blobArray.Length; i++)
            {
                tileIndex[i] = blobArray[i];
            }

            return tileIndex;
        }  

        [BurstCompile]
        public struct SetBufferPathJob : IJob
        {
            public int2 gridSize;

            [DeallocateOnJobCompletion]
            public NativeArray<Node> pathNodeArray;

            [ReadOnly]
            public Entity entity;

            public ComponentLookup<PathfindingParams> pathParamsLookup;
            public ComponentLookup<PathPositionIndex> pathPositionIndexLookup;
            public BufferLookup<PathPositionBuffer> pathPositionBufferLookup;

            public void Execute()
            {
                var pathPositionBuffer = pathPositionBufferLookup[entity];
                var pathParams = pathParamsLookup[entity];
                int endNodeIndex = CalculateIndex((int)pathParams.endPosition.x, (int)pathParams.endPosition.y, gridSize.x);
                var endNode = pathNodeArray[endNodeIndex];

                if (endNode.cameFromNodeIndex == GameGlobalsSystem.NODE_INVALID)
                {
                    // Couldn't find a path
                    pathPositionIndexLookup[entity] = new PathPositionIndex { Value = -1 };
                }
                else
                {
                    // Found a path
                    CalculatePath(pathNodeArray, endNode, pathPositionBuffer);
                    pathPositionIndexLookup[entity] = new PathPositionIndex { Value = pathPositionBuffer.Length - (1 + GameGlobalsSystem.PATH_POSITION_INDEX_OFFSET) };
                }
            }

            private readonly void CalculatePath(NativeArray<Node> pathNodeArray, Node endNode, DynamicBuffer<PathPositionBuffer> pathPositionBuffer)
            {
                if (endNode.cameFromNodeIndex == GameGlobalsSystem.NODE_INVALID)
                {
                    // Couldn't find a path!
                }
                else
                {
                    // Found a path
                    pathPositionBuffer.Clear();
                    pathPositionBuffer.Add(new PathPositionBuffer { Value = new float2(endNode.x, endNode.y) });

                    Node currentNode = endNode;
                    while (currentNode.cameFromNodeIndex != GameGlobalsSystem.NODE_INVALID)
                    {
                        Node cameFromNode = pathNodeArray[currentNode.cameFromNodeIndex];
                        pathPositionBuffer.Add(new PathPositionBuffer { Value = new float2(cameFromNode.x, cameFromNode.y) });
                        currentNode = cameFromNode;
                    }
                }
            }
        }

        [BurstCompile]
        public struct AStarDOTSJob : IJob
        {
            public float2 startPos;
            public float2 endPos;

            public int2 gridSize;
            //[DeallocateOnJobCompletion]
            public NativeArray<Node> pathNodeArray;

            [ReadOnly] public Entity entity;
            public BufferLookup<PathPositionBuffer> pathPositionBufferLookup;
            public ComponentLookup<PathPositionIndex> pathPositionIndexLookup;

            public void Execute()
            {
                for (int i = 0; i < pathNodeArray.Length; i++)
                {
                    Node pathNode = pathNodeArray[i];
                    pathNode.hCost = CalculateDistanceCost(new float2(pathNode.x, pathNode.y), endPos);
                    pathNode.cameFromNodeIndex = GameGlobalsSystem.NODE_INVALID;

                    pathNodeArray[pathNode.index] = pathNode;
                }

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

                int endNodeIndex = CalculateIndex((int)endPos.x, (int)endPos.y, gridSize.x);

                Node startNode = pathNodeArray[GetNearestNodeIndex(pathNodeArray, startPos, gridSize)];
                startNode.gCost = 0;
                pathNodeArray[startNode.index] = startNode;

                // openList & closedList
                NativeList<int> openList = new(Allocator.Temp);
                NativeList<int> closedList = new(Allocator.Temp);

                openList.Add(startNode.index);

                while (openList.Length > 0)
                {
                    int curNodeIndex = GetLowestCostFNodeIndex(openList, pathNodeArray);
                    Node curNode = pathNodeArray[curNodeIndex];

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

                        if (!IsPositionInsideGrid(neighbourPos, gridSize))
                        {
                            // neighbour not valid
                            continue;
                        }

                        int neighbourNodeIndex = CalculateIndex((int)neighbourPos.x, (int)neighbourPos.y, gridSize.x);
                        if (closedList.Contains(neighbourNodeIndex))
                        {
                            // already searched this node
                            continue;
                        }

                        Node neighbourNode = pathNodeArray[neighbourNodeIndex];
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
                            pathNodeArray[neighbourNodeIndex] = neighbourNode;

                            if (!openList.Contains(neighbourNode.index))
                            {
                                openList.Add(neighbourNode.index);
                            }
                        }
                    }
                }

                //Node endNode = pathNodeArray[endNodeIndex];
                //if (endNode.cameFromNodeIndex == GameGlobalsSystem.NODE_INVALID)
                //{
                //    // Didn't find a path
                //    //Debug.Log("Didn't find a path");
                //    pathPositionIndexLookup[entity] = new PathPositionIndex { Value = -1 };
                //}
                //else
                //{
                //    // Found a path
                //    //Debug.Log("found a path");
                //    var pathPositionBuffer = pathPositionBufferLookup[entity];
                //    CalculatePath(pathNodeArray, endNode, pathPositionBuffer);
                //    pathPositionIndexLookup[entity] = new PathPositionIndex { Value = pathPositionBuffer.Length - (1 + GameGlobalsSystem.PATH_POSITION_INDEX_OFFSET) };
                //}

                // Dispose Native Array
                neighbourOffsetArray.Dispose();
                openList.Dispose();
                closedList.Dispose();
            }

            private readonly float CalculateDistanceCost(float2 a, float2 b)
            {
                // Calculate the distance between two nodes
                float deltaX = math.abs(a.x - b.x);
                float deltaY = math.abs(a.y - b.y);
                float remaining = math.abs(deltaX - deltaY);

                return GameGlobalsSystem.MOVE_DIAGONAL_COST * math.min(deltaX, deltaY) + GameGlobalsSystem.MOVE_STRAIGHT_COST * remaining;
            }

            private readonly void CalculatePath(NativeArray<Node> pathNodeArray, Node endNode, DynamicBuffer<PathPositionBuffer> pathPositionBuffer)
            {
                if (endNode.cameFromNodeIndex == GameGlobalsSystem.NODE_INVALID)
                {
                    // Couldn't find a path!
                }
                else
                {
                    // Found a path
                    pathPositionBuffer.Clear();
                    pathPositionBuffer.Add(new PathPositionBuffer { Value = new float2(endNode.x, endNode.y) });

                    Node currentNode = endNode;
                    while (currentNode.cameFromNodeIndex != GameGlobalsSystem.NODE_INVALID)
                    {
                        Node cameFromNode = pathNodeArray[currentNode.cameFromNodeIndex];
                        pathPositionBuffer.Add(new PathPositionBuffer { Value = new float2(cameFromNode.x, cameFromNode.y) });
                        currentNode = cameFromNode;
                    }
                }
            }

            private readonly NativeList<float2> CalculatePath(NativeArray<Node> pathNodeArray, Node endNode)
            {
                if (endNode.cameFromNodeIndex == GameGlobalsSystem.NODE_INVALID)
                {
                    // Couldn't find a path!
                    return new NativeList<float2>(Allocator.Temp);
                }
                else
                {
                    // Found a path
                    NativeList<float2> path = new(Allocator.Temp);
                    path.Add(new float2(endNode.x, endNode.y));

                    Node currentNode = endNode;
                    while (currentNode.cameFromNodeIndex != GameGlobalsSystem.NODE_INVALID)
                    {
                        Node cameFromNode = pathNodeArray[currentNode.cameFromNodeIndex];
                        path.Add(new float2(cameFromNode.x, cameFromNode.y));
                        currentNode = cameFromNode;
                    }

                    return path;
                }
            }

            private readonly bool IsPositionInsideGrid(float2 gridPos, float2 gridSize)
            {
                return
                    gridPos.x >= 0 &&
                    gridPos.y >= 0 &&
                    gridPos.x < gridSize.x &&
                    gridPos.y < gridSize.y;
            }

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
        }
    }
}