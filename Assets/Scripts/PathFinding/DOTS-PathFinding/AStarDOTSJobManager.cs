using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;
using UnityEngine;

namespace Assets.Scripts.PathFinding.DOTSPathFinding
{
    public class AStarDOTSJobManager : MonoBehaviour
    {
        public const float MOVE_STRAIGHT_COST = 10f; // Cost for horizontal movement
        public const float MOVE_DIAGONAL_COST = 14f; // Cost for vertical movement

        public const int BLOCK = 0; // Represents a block in the grid
        public const int OPEN = 1; // Represents an open node in the grid

        private static readonly int[,] tileNodes = {
                    { OPEN, OPEN, BLOCK, BLOCK, BLOCK},
                    { BLOCK, OPEN, OPEN, OPEN, BLOCK},
                    { BLOCK, OPEN, BLOCK, BLOCK, BLOCK},
                    { BLOCK, OPEN, OPEN, OPEN, OPEN}
                };

        public int2 gridSize = new(tileNodes.GetLength(1), tileNodes.GetLength(0));

        readonly float timeInterval = 1f;
        float timer;

        void Start()
        {
            timer = timeInterval;
        }

        void Update()
        {
            timer -= Time.deltaTime;
            if (timer > 0f)
                return;

            timer = timeInterval;

            float startTime = Time.realtimeSinceStartup;       

            int findPathJobCount = 30;
            NativeArray<JobHandle> jobHandleArray = new(findPathJobCount, Allocator.TempJob);
            NativeArray<int>[] tileIndexArray = new NativeArray<int>[findPathJobCount];

            for (int i = 0; i < findPathJobCount; i++)
            {
                tileIndexArray[i] = CalculateTileIndex(tileNodes.Length, Allocator.TempJob);

                AStarDOTS findPath = new()
                {
                    gridSize = gridSize,
                    tileIndex = tileIndexArray[i],
                    start = new float2(0, 0),
                    end = new float2(4, 3),
                };
                jobHandleArray[i] = findPath.Schedule();
            }

            JobHandle.CompleteAll(jobHandleArray);

            foreach (var tileIndex in tileIndexArray)
                tileIndex.Dispose();

            jobHandleArray.Dispose();

            // Instead of waiting, combine all job handles into a single representative handle.
            //JobHandle combinedDependency = JobHandle.CombineDependencies(jobHandleArray);
            //jobHandleArray.Dispose();
            //tileIndex.Dispose(combinedDependency);
            //combinedDependency.Complete();


            Debug.Log("Time: " + ((Time.realtimeSinceStartup - startTime) * 1000f));
        }

        private NativeArray<int> CalculateTileIndex(int size, Allocator allocator)
        {
            NativeArray<int> tileIndex = new(size, allocator);

            int count = 0;
            for (int y = 0; y < tileNodes.GetLength(0); y++)
            {
                for (int x = 0; x < tileNodes.GetLength(1); x++)
                {
                    tileIndex[count] = tileNodes[y, x];
                    count++;
                }
            }

            return tileIndex;
        }

        
    }
}