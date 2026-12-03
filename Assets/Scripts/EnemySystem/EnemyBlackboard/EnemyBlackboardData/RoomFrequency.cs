using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace EnemyBT.BlackboardData
{
    public class RoomFrequency
    {
        private int[,] grid;
        private int gridWidth;
        private int gridHeight;
        private float roomSize;
        private LinkedList<Vector2Int> validNextRoomCache; // keep last 2 grid pos, checking to see if next or third is valid
        private LinkedList<List<Vector2Int>> cachedFreqRooms; // keeps track of the next vectors to remove from the grid
        // Who to track
        private GameObject targetObject;
        // Coroutine
        private IEnumerator roomCheckTimer;
        public bool isCheckingRoom {get; private set;}
        private float checkFrequency;
        private int refreshBufferSize; // determines size of array of buffer
        private int checksTilRefresh; // determines when to move on (or how many checks from check freq) before we delete an array
        private bool checkingActive = false;
        private const int exploitThreshold = 2; 

        
        public RoomFrequency(float checkFreq, int checksToRefresh, int refreshBufSize, GameObject target, int width, int height, float roomSize)
        {
            isCheckingRoom = false;
            checkFrequency = checkFreq;
            checksTilRefresh = checksToRefresh;
            refreshBufferSize = refreshBufSize;
            grid = new int[width, height]; 
            gridWidth = width;
            gridHeight = height;
            this.roomSize = roomSize;
            targetObject = target;
            validNextRoomCache = new LinkedList<Vector2Int>();
            cachedFreqRooms = new LinkedList<List<Vector2Int>>();

            for (int i = 0; i < refreshBufferSize; i++) // fill up buffer with empty values
            {
                cachedFreqRooms.AddLast(new List<Vector2Int>());
            }
            
        }

        // Sets up event to signal out (in the case there the player has moved to a distant room)
        public void Initialize()
        {
            if (checkingActive) return;
            checkingActive = true;
            StartRoomCheckTimer();
        }

        public void Terminate()
        {
            checkingActive = false;
            StopRoomCheckTimer();
        }

        // Checks if the player has actually moved to a new room or is switching back and forth
        private bool CheckValidRoom(Vector2Int currRoom)
        {
            //Debug.Log($"Valid Next Room Count == 0: {validNextRoomCache.Count == 0}");
            if (validNextRoomCache.Count == 0) return true;
            Vector2Int firstCached = validNextRoomCache.First.Value;

            bool rowCheck = currRoom.x <= firstCached.x + 1 && currRoom.x >= firstCached.x - 1;
            bool colCheck = currRoom.y <= firstCached.y + 1 && currRoom.y >= firstCached.y - 1;
            if (rowCheck && colCheck) // inside neighbor, not valid
            {
                return false;
            }
            return true;
        }
        
        // Updates cache for the grid
        private void UpdateGridFreq()
        {
            Vector2Int currRoom = NavigationSolver.GridSolver.PositionToGrid(targetObject.transform.position, GameManager.Instance.bottomLeftCornerGridPosition, roomSize);
            if (currRoom.x < 0 || currRoom.x >= gridWidth || currRoom.y < 0 || currRoom.y >= gridHeight)
            {
                // If the player is outside the grid, just update the cache without the grid
                UpdateCacheOnly(currRoom);
                return;
            }

            //Debug.Log($"Room Pos {currRoom.x} {currRoom.y}");
            if (validNextRoomCache.Count < exploitThreshold) // if lower than 2, the room currently at is valid
            {
                grid[currRoom.x, currRoom.y] += 1;
                validNextRoomCache.AddLast(currRoom);
                cachedFreqRooms.Last.Value.Add(currRoom); // curr cached room is last
            }
            else // larger or equal, need to check if new position is valid, and deal with cache
            {
                // if CheckValidRoom(currRoom)
                if (true)
                {
                    //Debug.Log("adding valid room freq");
                    cachedFreqRooms.Last.Value.Add(currRoom);
                    grid[currRoom.x, currRoom.y] += 1;
                    //Debug.Log($"Room Freq {grid[currRoom.x, currRoom.y]}");
                }
                validNextRoomCache.RemoveFirst();
                validNextRoomCache.AddLast(currRoom);
            }
        }
        private void UpdateCacheOnly(Vector2Int currRoom)
        {
            if (validNextRoomCache.Count >= 2) validNextRoomCache.RemoveFirst();
            validNextRoomCache.AddLast(currRoom);
        }

        // prints cached grid before deletion of oldest cache info
        private void PrintRoomFreqGrid()
        {
            
           // Debug.Log("Room Frequency Grid");

            for (int i = gridHeight-1; i >= 0; i--)
            {
                string grid_floor = "";
                for (int j = 0; j < gridWidth; j++)
                {
                    grid_floor += (int)grid[j,i] + " ";
                }
                //Debug.Log($"Grid Row {i}: {grid_floor}");
            }
        }

        // Updates to the lastest head cache (removing first), resetting values saved in the grid before removing
        private void UpdateToNextCache()
        {
            // Temporary
            //PrintRoomFreqGrid();

            List<Vector2Int> cacheToRemove = cachedFreqRooms.First.Value;
            foreach (Vector2Int gridPos in cacheToRemove)
            {
                if (gridPos.x >= 0 && gridPos.x < gridWidth && gridPos.y >= 0 && gridPos.y < gridHeight)
                {
                    grid[gridPos.x, gridPos.y] -= 1;
                    if (grid[gridPos.x, gridPos.y] < 0) grid[gridPos.x, gridPos.y] = 0; // safety check
                }
            }
            cachedFreqRooms.RemoveFirst();
            //Debug.Log($"cached romoved & size {cachedFreqRooms.Count}: {cacheToRemove}");
            cachedFreqRooms.AddLast(new List<Vector2Int>());
            //Debug.Log($"cached added & size {cachedFreqRooms.Count}: {cachedFreqRooms.Last.Value}");
            
        }


        // NOTE: I might move this to the player itself or something outside of this - chris

        // Starts the timer
        private void StartRoomCheckTimer()
        {
            if (isCheckingRoom) {
                return;
            }
            isCheckingRoom = true;
            roomCheckTimer = RoomCheckTimer();
            CoroutineManager.Instance.Run(roomCheckTimer);
        }

        private void StopRoomCheckTimer()
        {
            if (!isCheckingRoom || CoroutineManager.Instance == null) return;
            CoroutineManager.Instance.Stop(roomCheckTimer);
            roomCheckTimer = null;
            isCheckingRoom = false;
        }

        private IEnumerator RoomCheckTimer()
        {
            int currCount = 0;
            while (checkingActive)
            {
                yield return new WaitForSeconds(checkFrequency);

                if (GameManager.Instance.state == GameManager.GameState.PAUSE) continue;
                UpdateGridFreq();
                currCount += 1;
                if (currCount >= checksTilRefresh)
                {
                    //Debug.Log("RoomFrequency: Next Cache");
                    UpdateToNextCache();
                    currCount = 0;
                }
            }
        }


        public int GetRoomFrequency(Vector2Int room)
        {
            if (room.x < 0 || room.x >= gridWidth || room.y < 0 || room.y >= gridHeight) return 0;
            return grid[room.x, room.y];
        }

        // Checks if the given room has been viisted by the target already by target count unless that exceeds the size of cache
        public bool CheckTargetInRoomCache(Vector2Int room, int iCount)
        {
            int count = 0;
            int targetCount = Math.Min(validNextRoomCache.Count, iCount);
            foreach (Vector2Int gridPos in validNextRoomCache)
            {
                if (room == gridPos) count++;
                if (count >= targetCount) return true;
            }
            return false;
        }
    }
}

