using System.Collections.Generic;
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

            //Debug.Log($"World: ({pos.x:F2}, {pos.z:F2}) | Origin: {origin} | Size: {roomSize} | Local: ({localX:F2}, {localZ:F2})");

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

    public static class SearchSolver
    {
        // Sources i found on 2d Grid Pathfinding
        // https://www.geeksforgeeks.org/dsa/breadth-first-search-or-bfs-for-a-graph/ 
        /*public static List<Vector2Int> FindFirstOfComponentBFS(GridCell[,] grid, Vector2Int src, Vector2Int target, int width, int height) 
        {
            HashSet<Vector2Int> visited = new HashSet<Vector2Int>();

            Queue<Vector2Int> q = new Queue<Vector2Int>();
            visited.Add(src);
            q.Enqueue(src);

            while (q.Count > 0) 
            {
                Vector2Int curr = q.Dequeue();
                
                // visit all the unvisited
                // neighbours of current node
                foreach (Vector2Int gridPos in GridSolver.directions)
                {
                    if (!GridSolver.CheckBounds(gridPos, width, height)) continue;
                    if ()
                    if (!visited.Contains(gridPos) && grid[gridPos.x, gridPos.y].tileType != TileType.Empty) 
                    {
                        visited.Add(gridPos);
                        q.Enqueue(gridPos);
                    }
                }
            }
        
            return res;
        }*/
        
        // source room is the room to avoid when doing search
        public static Vector2Int PredictRoomWithBFS(GridCell[,] grid, int gridWidth, int gridHeight, Vector2Int startRoom, Vector2Int sourceRoom, int maxSteps, List<ImportantRoom> importantRooms = null)
        {
            List<Vector2Int> reachable = GetReachableRooms(grid, gridWidth, gridHeight, startRoom, maxSteps);
            if (reachable.Count == 0) return startRoom;

            Vector2Int bestRoom = reachable[0];
            float highestScore = float.MinValue;
            Vector2Int enemyRoom = sourceRoom;

            foreach (var room in reachable)
            {
                // based on distance from enemy
                float score = Vector2Int.Distance(room, enemyRoom) * 10f;
                
                // TODO: Add POI weighting here later
                if (importantRooms != null && IsPointOfInterest(importantRooms, room)) score += 50f;

                if (score > highestScore)
                {
                    highestScore = score;
                    bestRoom = room;
                }
            }
            return bestRoom;
        }

        public static List<Vector2Int> GetReachableRooms(GridCell[,] grid, int gridWidth, int gridHeight, Vector2Int startRoom, int maxSteps)
        {
            List<Vector2Int> reachable = new List<Vector2Int>();
            HashSet<Vector2Int> visited = new HashSet<Vector2Int>();
            Queue<Vector3Int> queue = new Queue<Vector3Int>();

            queue.Enqueue(new Vector3Int(startRoom.x, startRoom.y, 0));
            visited.Add(startRoom);

            while (queue.Count > 0)
            {
                Vector3Int current = queue.Dequeue();
                if (current.z == maxSteps)
                {
                    reachable.Add(new Vector2Int(current.x, current.y));
                    continue; 
                }

                foreach (var dir in GridSolver.directions)
                {
                    Vector2Int next = new Vector2Int(current.x + dir.x, current.y + dir.y);
                    if (next.x >= 0 && next.x < gridWidth && next.y >= 0 && next.y < gridHeight && !visited.Contains(next))
                    {
                        if (grid[next.x, next.y].tileType != TileType.Empty)
                        {
                            visited.Add(next);
                            queue.Enqueue(new Vector3Int(next.x, next.y, current.z + 1));
                        }
                    }
                }
            }
            return reachable;
        }

        public static bool IsPointOfInterest(List<ImportantRoom> importantRooms, Vector2Int roomPos)
        {
            // O(n), probably should improve this with dictionary
            foreach (ImportantRoom room in importantRooms)
            {
                if (room.position == roomPos) return true;
            }
            return false;
        }
    }
    
}
