using System.Collections.Generic;
using UnityEngine;
using NavigationSolver;

namespace EnemyBT.BlackboardData
{
    public class GridData
    {
        public GridCell[,] gridArray {get; private set;}
        public float gridSpacing {get ; private set; }
        public GridData(GridCell[,] grid, float spacing)
        {
            gridArray = grid;
            
            gridSpacing = spacing;
        }


        // Finds how many neighbors exist
        public int NeighborsExist(Vector2Int gridPos, int gridWidth, int gridHeight)
        {
            Vector2Int checkPos;
            int count = 0;
            for (int i = 0; i < 4; i++)
            {
                checkPos = GridSolver.directions[i];
                checkPos += gridPos;
                if (GridSolver.CheckBounds(checkPos, gridWidth, gridHeight))
                {
                    if (gridArray[checkPos.x, checkPos.y].tileType != TileType.Empty)
                    {
                        count++;
                    }
                }
            }
            return count;
        }

        // finds the one neighbor if it exists, and returns the value along with indicator that it exists
        public bool FindOneNeighborIfExists(Vector2Int gridPos, int gridWidth, int gridHeight, out Vector2Int foundPosition)
        {
            foundPosition = new Vector2Int(-1, -1);
            Vector2Int checkPos;
            int count = 0;
            for (int i = 0; i < 4; i++)
            {
                checkPos = GridSolver.directions[i];
                checkPos += gridPos;
                if (GridSolver.CheckBounds(checkPos, gridWidth, gridHeight))
                {
                    if (gridArray[checkPos.x, checkPos.y].tileType != TileType.Empty)
                    {
                        foundPosition = checkPos;
                        count++;
                    }
                }
            }
            if (count == 1)
            {
                return true;
            }
            else
            {
                foundPosition = new Vector2Int(-1, -1);
                return false;
            }
        }


        // checks what type the hallway is
        public TileType CheckTileType(Vector2Int pos)
        {
            return gridArray[pos.x, pos.y].tileType;
        }
    }
}