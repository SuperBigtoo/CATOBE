using Unity.Mathematics;

namespace Assets.Scripts
{
    public class GameGlobals
    {
        public const int OPEN = 1; // Represents an open node in the grid
        public const int BLOCK = 0; // Represents a block in the grid
        public const float MOVE_STRAIGHT_COST = 10f; // Cost for horizontal movement
        public const float MOVE_DIAGONAL_COST = 14f; // Cost for vertical movement

        public static readonly int[] tileNodes = {
                OPEN, OPEN, OPEN, OPEN, OPEN,
                OPEN, OPEN, OPEN, OPEN, OPEN,
                OPEN, OPEN, OPEN, OPEN, OPEN,
                OPEN, OPEN, OPEN, OPEN, OPEN,
                OPEN, OPEN, OPEN, OPEN, OPEN,
            };

        public static readonly int2 GridSize = new(5, 5); // Example grid size, can be adjusted as needed

        public static int[] FlatingTileIndex()
        {
            int[] tileIndex = new int[GridSize.x * GridSize.y];

            for (int i = 0; i < GridSize.y; i++)
            {
                tileIndex[i] = tileNodes[i];
            }
            return tileIndex;
        }
    }
}
