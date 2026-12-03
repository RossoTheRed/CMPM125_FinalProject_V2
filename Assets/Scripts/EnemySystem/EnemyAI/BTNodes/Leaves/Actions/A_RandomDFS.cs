using System;
using System.Collections.Generic;
using UnityEngine;

namespace EnemyBT.Actions
{
public class RandomDFS : ActionNode
{
    private EnemyBlackboard enemyBlackboard;
    private int minStep;
    private int maxStep;
    private Vector2Int lastLargestPos;
    private int lastLargestDepth;
    private Func<Vector3> givenLocation;
    
    public RandomDFS(EnemyBlackboard enemyBlackboard, Func<Vector3> givenLocation, int minStep, int maxStep) : base() 
    {
        this.enemyBlackboard = enemyBlackboard;
        this.givenLocation = givenLocation;
        m_eTickType = TickType.BH_BOTH;

        this.minStep = minStep;
        this.maxStep = maxStep;
    }
    
    sealed protected override Status Update() 
    {
        // because there is a fixed update, it should go and commit those actions
        return Status.BH_SUCCESS;
    }

    sealed protected override Status FixedUpdate()
    {
        Vector2Int newGridPos = RandomDFSProcess();
        float roomSize = enemyBlackboard.GetRoomSize();
        Vector3 origin = GameManager.Instance.bottomLeftCornerGridPosition;

        
        float centerX = origin.x + (newGridPos.x * roomSize) + (roomSize / 2f);
        float centerZ = origin.z + (newGridPos.y * roomSize) + (roomSize / 2f);
        float centerY = origin.y; 
        Vector3 newPos = new Vector3(centerX, centerY, centerZ);
        enemyBlackboard.SetPredictedRoom(newPos, newGridPos);
        //Debug.Log($"RandomDFS New Pos: {newPos} & {newGridPos}");
        Status status = Status.BH_SUCCESS;
        if (newPos == Vector3.zero) status = Status.BH_FAILURE;
        //Debug.Log($"Nav Status: {status}");
        return status;
    }

    private Vector2Int RandomDFSProcess()
    {


        int randomStep = UnityEngine.Random.Range(minStep, maxStep);
        int width = enemyBlackboard.gridWidth;
        int height = enemyBlackboard.gridHeight;
        if (width == 0 || height == 0) return Vector2Int.zero;
        HashSet<Vector2Int> visited = new HashSet<Vector2Int>();
        Vector2Int currGridPos = NavigationSolver.GridSolver.PositionToGrid(givenLocation(), GameManager.Instance.bottomLeftCornerGridPosition, enemyBlackboard.GetRoomSize());
        // Reset variables
        lastLargestDepth = 0;
        lastLargestPos = currGridPos;

        //Debug.Log($"Current Room Grid Pos: {currGridPos}");
        /*List<Vector2Int> directions = new List<Vector2Int>
        {
            new Vector2Int(1, 0),
            new Vector2Int(0, 1),
            new Vector2Int(-1, 0),
            new Vector2Int(0, -1),
        };*/
        //List<int> randomPool;
        
        //Stack<Vector3Int> stackDFS = new Stack<Vector3Int>();
        // Queue stores x and y pos, and then the depth level
        //stackDFS.Push(new Vector3Int(currGridPos.x, currGridPos.y, 0));
        //Vector3Int stackPos = Vector3Int.zero;
        visited.Add(currGridPos);
        RunDFS(currGridPos, 0, randomStep, visited, width, height);
        return lastLargestPos;

        /*while (stackDFS.Count > 0)
        {
            stackPos = stackDFS.Pop();
            //Debug.Log($"stackPos: {stackPos}");
            if (stackPos.z >= randomStep) break;
            randomPool = SetupPooledDirections();
            bool queued = false;
            while (randomPool.Count > 0)
            {
                int randomIndex = Random.Range(0, randomPool.Count);
                int randomPoolValue = randomPool[randomIndex];
                Vector2Int newPos;
                newPos = directions[randomPoolValue];
                newPos.x += stackPos.x;
                newPos.y += stackPos.y;
                if (newPos.x >= 0 && newPos.x < width && newPos.y >= 0 && newPos.y < height && !visited.Contains(newPos)) 
                {
                    if (enemyBlackboard.gridData.gridArray[newPos.x, newPos.y].tileType != TileType.Empty) 
                    {
                        stackDFS.Push(new Vector3Int(newPos.x, newPos.y, stackPos.z + 1));
                        visited.Add(newPos);
                        queued = true;
                    }
                }
                randomPool.RemoveAt(randomIndex);
            }
            if (!queued && stackPos.z >= minStep) // if the DFS reaches dead end, go here, unless it is less than the min step
            {
                break;
            }

        }*/
        
        //return new Vector2Int(stackPos.x, stackPos.y);
    }

    private void RunDFS(Vector2Int currentPos, int depth, int maxDepth, HashSet<Vector2Int> visited, int width, int height)
    {
        if (depth > lastLargestDepth)
        {
            lastLargestDepth = depth;
            lastLargestPos = currentPos;
        }

        if (depth >= maxDepth) return;

        List<Vector2Int> directions = new List<Vector2Int>
        {
            new Vector2Int(1, 0), new Vector2Int(0, 1),
            new Vector2Int(-1, 0), new Vector2Int(0, -1),
        };
        List<int> randomPool = SetupPooledDirections();

        bool validDirection = false;
        while (randomPool.Count > 0)
        {
            int randomIndex = UnityEngine.Random.Range(0, randomPool.Count);
            int randomPoolValue = randomPool[randomIndex];
            Vector2Int newPos;
            newPos = directions[randomPoolValue];
            newPos.x += currentPos.x;
            newPos.y += currentPos.y;
            if (newPos.x >= 0 && newPos.x < width && newPos.y >= 0 && newPos.y < height && !visited.Contains(newPos)) 
            {
                if (enemyBlackboard.gridData.gridArray[newPos.x, newPos.y].tileType != TileType.Empty) 
                {
                    validDirection = true;
                    visited.Add(newPos);
                    RunDFS(newPos, depth + 1, maxDepth, visited, width, height);
                    if (lastLargestDepth >= maxDepth) return; // found valid position, even if its a minimum
                }
            }
            randomPool.RemoveAt(randomIndex);
        }

        // giving benefit of doubt, let it find if there are any valid positions nearby
        // if there are any, we don't need to check as those nodes already did their check
        // if there are none, we can consider this depth good enough, and return it back
        if (depth >= minStep && !validDirection)
        {
            lastLargestDepth = maxDepth; // auto fill it, to tell if its okay to accept this weaker less indepth position
            lastLargestPos = currentPos;
            return;
        }
        // no valid directions, no anywhere really, just return
        return;
    }

    private List<int> SetupPooledDirections()
    {
        return new List<int>
        {
            0, 1, 2, 3
        };
    }

    
}
}
