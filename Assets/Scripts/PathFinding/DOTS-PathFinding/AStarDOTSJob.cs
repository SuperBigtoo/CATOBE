using Assets.Scripts.PathFinding.DOTS_PathFinding;
using Unity.Burst;
using Unity.Collections;
using Unity.Entities;
using Unity.Jobs;
using Unity.Mathematics;
using UnityEngine;
using static UnityEngine.EventSystems.EventTrigger;

namespace Assets.Scripts.PathFinding.DOTSPathFinding
{
    [BurstCompile]
    public struct AStarDOTSJob : IJob
    {       
        public float2 start;
        public float2 end;

        public int2 gridSize;

        public NativeArray<int> tileIndex;

        [ReadOnly] public Entity entity;
        public DynamicBuffer<PathPositionBuffer> pathPositionBuffer;
        public ComponentLookup<PathPositionIndex> pathPositionIndexLookup;

        public void Execute()
        {
            NativeArray<Node> pathNodeArray = new(gridSize.x * gridSize.y, Allocator.Temp);

            for (int y = 0; y < gridSize.y; y++)
            {
                for (int x = 0; x < gridSize.x; x++)
                {
                    Node pathNode = new();
                    pathNode.x = x;
                    pathNode.y = y;
                    pathNode.index = CalculateIndex(x, y, gridSize.x);
                    pathNode.type = tileIndex[pathNode.index];
                    pathNode.gCost = float.MaxValue;
                    pathNode.hCost = CalculateDistanceCost(new float2(x, y), end);
                    pathNode.cameFromNodeIndex = GameGlobalsSystem.NODE_INVALID;

                    pathNodeArray[pathNode.index] = pathNode;
                }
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

            int endNodeIndex = CalculateIndex((int)end.x, (int)end.y, gridSize.x);
            Node startNode = pathNodeArray[CalculateIndex((int)start.x, (int)start.y, gridSize.x)];
            startNode.gCost = 0;
            pathNodeArray[startNode.index] = startNode;

            //Debug.Log("Start Node Index: " + startNode.index);
            //Debug.Log("End Node Index: " + endNodeIndex);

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

            Node endNode = pathNodeArray[endNodeIndex];
            if (endNode.cameFromNodeIndex == GameGlobalsSystem.NODE_INVALID)
            {
                // Didn't find a path
                //Debug.Log("Didn't find a path");
                pathPositionIndexLookup[entity] = new PathPositionIndex { pathIndex = -1 };
            }
            else
            {
                // Found a path
                //Debug.Log("found a path");
                CalculatePath(pathNodeArray, endNode, pathPositionBuffer);
                pathPositionIndexLookup[entity] = new PathPositionIndex { pathIndex = pathPositionBuffer.Length - 1 };
            }

            // Dispose Native Array
            pathNodeArray.Dispose();
            neighbourOffsetArray.Dispose();
            openList.Dispose();
            closedList.Dispose();
        }

        private readonly int CalculateIndex(int x, int y, int gridWidth)
        {
            // Calculate the index in a 1D array from 2D coordinates
            return x + y * gridWidth;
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

                pathPositionBuffer.Add(new PathPositionBuffer { position = new float2(endNode.x, endNode.y) });

                Node currentNode = endNode;
                while (currentNode.cameFromNodeIndex != GameGlobalsSystem.NODE_INVALID)
                {
                    Node cameFromNode = pathNodeArray[currentNode.cameFromNodeIndex];
                    pathPositionBuffer.Add(new PathPositionBuffer { position = new float2(cameFromNode.x, cameFromNode.y) });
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
