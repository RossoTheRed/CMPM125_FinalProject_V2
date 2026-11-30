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
        private LinkedList<Vector2Int> validNextRoomCache; // keep last 2 grid pos, checking to see if next or third is valid
        private LinkedList<List<Vector2Int>> cachedFreqRooms; // keeps track of the next vectors to remove from the grid
        // Who to track
        private EnemyFSM enemyFSM;
        // Coroutine
        private IEnumerator roomCheckTimer;
        public bool isCheckingRoom {get; private set;}
        private float checkFrequency;
        private int refreshBufferSize; // determines size of array of buffer
        private int checksTilRefresh; // determines when to move on (or how many checks from check freq) before we delete an array
        private bool checkingActive = false;
        private const int exploitThreshold = 2; 

        
        public RoomFrequency(float checkFreq, int checksToRefresh, int refreshBufSize, EnemyFSM enemy, int width, int height)
        {
            isCheckingRoom = false;
            checkFrequency = checkFreq;
            checksTilRefresh = checksToRefresh;
            refreshBufferSize = refreshBufSize;
            grid = new int[width, height]; 
            gridWidth = width;
            gridHeight = height;
            enemyFSM = enemy;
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
            if (validNextRoomCache.Count == 0) return true;
            Vector2Int firstCached = validNextRoomCache.First.Value;

            bool rowCheck = currRoom.x <= firstCached.x + 1 && currRoom.x >= firstCached.x - 1;
            bool colCheck = currRoom.y <= firstCached.y + 1 && currRoom.y >= firstCached.y - 1;
            if (!rowCheck || !colCheck) // outside of repeated grid, so its valid
            {
                return true;
            }
            return false;
        }
        
        // Updates cache for the grid
        private void UpdateGridFreq()
        {
            Vector2Int currRoom = enemyFSM.GetCurrentRoom();
            if (currRoom.x < 0 || currRoom.x >= gridWidth || currRoom.y < 0 || currRoom.y >= gridHeight)
            {
                // If the player is outside the grid, just update the cache without the grid
                UpdateCacheOnly(currRoom);
                return;
            }


            if (validNextRoomCache.Count < exploitThreshold) // if lower than 2, the room currently at is valid
            {
                grid[currRoom.x, currRoom.y] += 1;
                validNextRoomCache.AddLast(currRoom);
                cachedFreqRooms.Last.Value.Add(currRoom); // curr cached room is last
            }
            else // larger or equal, need to check if new position is valid, and deal with cache
            {
                if (CheckValidRoom(currRoom))
                {
                    cachedFreqRooms.Last.Value.Add(currRoom);
                    grid[currRoom.x, currRoom.y] += 1;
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

        // Updates to the lastest head cache (removing first), resetting values saved in the grid before removing
        private void UpdateToNextCache()
        {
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
            cachedFreqRooms.AddLast(new List<Vector2Int>());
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
    }
}

