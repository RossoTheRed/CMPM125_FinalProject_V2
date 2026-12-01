using UnityEngine;


namespace NavigationSolver
{
    public static class GridSolver
    {
        public static Vector2Int[] directions = new Vector2Int[4]
        {
            new Vector2Int(1, 0), new Vector2Int(0, 1),
            new Vector2Int(-1, 0), new Vector2Int(0, -1),
        };
        public static Vector3 GridToPosition(Vector2Int gridPos, Vector3 origin, float roomSize)
        {
            float centerX = origin.x + (gridPos.x * roomSize) + (roomSize / 2f);
            float centerZ = origin.z + (gridPos.y * roomSize) + (roomSize / 2f);
            float centerY = origin.y; 
            Vector3 newPos = new Vector3(centerX, centerY, centerZ);
            return newPos;
        }

        public static Vector2Int PositionToGrid(Vector3 pos, Vector3 origin, float roomSize)
        {
            // Subtract the origin to get the local position relative to the bottom-left corner
            float localX = pos.x - origin.x;
            float localZ = pos.z - origin.z; 
            //float localY = origin.y;

            Debug.Log($"World: ({pos.x:F2}, {pos.z:F2}) | Origin: {origin} | Size: {roomSize} | Local: ({localX:F2}, {localZ:F2})");

            //room size and floor to get index
            int gridX = Mathf.FloorToInt((localX + (roomSize / 2f)) / roomSize);
            int gridZ = Mathf.FloorToInt((localZ + (roomSize / 2f)) / roomSize);
            return new Vector2Int(gridX, gridZ);
        }

        /*public static Vector2Int NeighborToGridPosition(Vector2Int gridPos)
        {
            
        }*/

        public static bool CheckBounds(Vector2Int pos, int width, int height)
        {
            if (pos.x >= 0 && pos.x < width && pos.y >= 0 && pos.y < height) return true;
            return false;
        }
        
    }
    
}
