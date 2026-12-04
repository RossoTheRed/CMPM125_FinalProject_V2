using EnemyBT.BlackboardData;
using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System;
using NavigationSolver;


namespace EnemyBT.BlackboardData
{
    public class PredictedChase
    {
        private RoomFrequency roomFrequency;
        private LastKnownPosition lastKnownPosition;
        private EnemyBlackboard eBoard;
        private GridCell[,] gridArray;
        private int gridWidth;
        private int gridHeight;
        public enum TrackedHabit
        {
            HABIT_ESCAPE,
            HABIT_STAY,
            HABIT_JUKE
        }
        private struct HabitCounter
        {
            public int escapeCount;
            public int stayCount;
            public int jukeCount;
            public HabitCounter(int eCount, int sCount, int jCount)
            {
                escapeCount = eCount;
                stayCount = sCount;
                jukeCount = jCount;
            }
        }
        private HabitCounter targetHabitCounter;
        private LinkedList<TrackedHabit> cachedTargetHabits;
        //private Vector2Int cachedTargetGridPosition;
        private IEnumerator predictedChaseTimer;
        private float checkFrequency;
        public bool checkingActive {get ; private set;}   
        private bool isPredictingHabit;     

        // Source and Target References
        private Rigidbody targetRB;
        private Rigidbody sourceRB;
        private float roomSize;
        private const int minStayRoomCount = 1;
        private int cachedTargetSize;

        public PredictedChase(GridCell[,] grid, int width, int height, EnemyBlackboard enemyBlackboard, float checkFreq, int cachedTargetSize, GameObject sourceObj, GameObject targetObj, float roomSize = 2f)
        {
            gridArray = grid;
            gridWidth = width;
            gridHeight = height;
            eBoard = enemyBlackboard;
            roomFrequency = eBoard.roomFrequency;
            this.cachedTargetSize = cachedTargetSize;
            cachedTargetHabits = new LinkedList<TrackedHabit>();
            for (int i = 0; i < cachedTargetSize; i++)
            {
                cachedTargetHabits.AddFirst(TrackedHabit.HABIT_STAY); // fill up cache
            }

            lastKnownPosition = eBoard.lastKnownPosition;
            checkFrequency = checkFreq;
            this.roomSize = roomSize;
            checkingActive = false;
            targetHabitCounter = new HabitCounter(0, cachedTargetSize, 0);

            targetRB = targetObj.GetComponent<Rigidbody>();
            sourceRB = sourceObj.GetComponent<Rigidbody>();
        }


        public void UpdateHabitCache()
        {
            Vector3 toTarget = sourceRB.position - targetRB.position;
            float currentDistance = toTarget.magnitude;
            if (currentDistance < 0.0001f) return;

            Vector3 direction = toTarget / currentDistance;
            Vector3 targetVelocity = new Vector3(targetRB.linearVelocity.x, 0, targetRB.linearVelocity.z);
            // If moving to source, it is positive
            float targetDirectionVelocity = Vector3.Dot(targetVelocity, direction);

            if (targetVelocity.sqrMagnitude < 0.01f)
            {
                // target is standing still (Case 2)
                targetHabitCounter.stayCount++;
                UpdateHabitBufferCache(TrackedHabit.HABIT_STAY);
                return;
            }


            Vector3 targetDirection = Vector3.Normalize(targetVelocity);

            Vector2Int targetGridPos = GridSolver.PositionToGrid(targetRB.position, GameManager.Instance.bottomLeftCornerGridPosition, roomSize);
            Vector2Int sourceGridPos = GridSolver.PositionToGrid(sourceRB.position, GameManager.Instance.bottomLeftCornerGridPosition, roomSize);
            bool inPreviousRoom = roomFrequency.CheckTargetInRoomCache(targetGridPos, int.MaxValue);
            bool inSomePreviousRoom = roomFrequency.CheckTargetInRoomCache(targetGridPos, minStayRoomCount);
            
            float predictedDistanceTraveled = roomSize * lastKnownPosition.roomsTraversed;
            
            // yes i was doing proofs for this, i was going crazy - chris
            // --- CASE 1: ESCAPE (Moving Away) ---
            if (targetDirectionVelocity < 0 && !inPreviousRoom)
            {
                Vector3 predDistPos = targetRB.position + targetDirection * predictedDistanceTraveled;

                
                // target isnt just running in a tight circle, dont predict
                if (currentDistance < Vector3.Distance(targetRB.position, predDistPos))
                {
                    // Increment the cache for the predicted room
                    UpdateHabitBufferCache(TrackedHabit.HABIT_ESCAPE);
                    targetHabitCounter.escapeCount++;
                }
            }
            // --- CASE 3: JUKE (Moving Towards Enemy, in a previous room) ---
            else if (targetDirectionVelocity > 0 && inSomePreviousRoom)
            {
                // player is running back towards us through a room theyve been in
                UpdateHabitBufferCache(TrackedHabit.HABIT_JUKE); // They are here right now
                targetHabitCounter.jukeCount++;
            }
            // --- CASE 2: STAY PUT ---
            else if (inSomePreviousRoom)
            {
                UpdateHabitBufferCache(TrackedHabit.HABIT_STAY);
                targetHabitCounter.stayCount++;
            }
            // The else is all cases failed, don't do anything to the cache
            //cachedTargetGridPosition = targetGridPos;
        }
        private void UpdateHabitBufferCache(TrackedHabit newHabit)
        {
            TrackedHabit habit = cachedTargetHabits.First.Value;
            switch(habit)
            {
                case(TrackedHabit.HABIT_ESCAPE):
                    targetHabitCounter.escapeCount--;
                    break;
                case(TrackedHabit.HABIT_JUKE):
                    targetHabitCounter.jukeCount--;
                    break;
                case(TrackedHabit.HABIT_STAY):
                    targetHabitCounter.stayCount--;
                    break;
                default: // should not end in this case
                    return;
            }

            cachedTargetHabits.RemoveFirst();
            cachedTargetHabits.AddFirst(newHabit);
        }


        // --- ACTUAL METHODS TO CALL FROM OUTSIDE ---
        public TrackedHabit FindMostFreqHabit()
        {
            // check if escape is max
            if (targetHabitCounter.escapeCount > targetHabitCounter.jukeCount && targetHabitCounter.escapeCount > targetHabitCounter.stayCount)
            {
                return TrackedHabit.HABIT_ESCAPE;
            }
            else if (targetHabitCounter.jukeCount > targetHabitCounter.stayCount) // check if juke is max
            {
                return TrackedHabit.HABIT_JUKE;
            }
            else // check if stay is larger, which at this point is true
            {
                return TrackedHabit.HABIT_STAY;
            }
        }

        // Returns the current targetted position or where they could be
        // Bool returns if false, means the target is coming, hide
        public bool PredictedTargetChasePosition(out Vector3 targetChasePosition)
        {
            // dont calculate this everytime, only when asked
            targetChasePosition = Vector3.zero;
            bool isTargetJuking = false;
            TrackedHabit mostFreqHabit = FindMostFreqHabit();
            Vector2Int sourceGridPos = GridSolver.PositionToGrid(sourceRB.position, GameManager.Instance.bottomLeftCornerGridPosition, roomSize);
            // Uses last known position instead of the factual known position, limits the intellgience of AI
            Vector2Int lastKnownTargetGridPos = lastKnownPosition.lastRoomGridPosition;
            if (!lastKnownPosition.isLocationKnown)
            {
                targetChasePosition = eBoard.GetPredictedRoomPosition();

                return false;
            }
            Vector2Int predictedRoom;
            //Debug.Log($"Most Freq Habit: {mostFreqHabit}");
            switch(mostFreqHabit)
            {
                case(TrackedHabit.HABIT_ESCAPE): 
                    predictedRoom = SearchSolver.PredictRoomWithBFS(gridArray, gridWidth, gridHeight, lastKnownTargetGridPos, sourceGridPos, lastKnownPosition.roomsTraversed);
                    break;
                case(TrackedHabit.HABIT_JUKE):
                    isTargetJuking = true;
                    predictedRoom = lastKnownTargetGridPos; // if time possible, hide
                    break;
                case(TrackedHabit.HABIT_STAY):
                    predictedRoom = lastKnownTargetGridPos;
                    break;
                default:
                    return false;
            }
            targetChasePosition = GridSolver.GridToPosition(predictedRoom, GameManager.Instance.bottomLeftCornerGridPosition, roomSize);
            return !isTargetJuking;
        }

        public void Enable()
        {
            if (checkingActive) return;
            checkingActive = true;
            StartPredictedChaseTimer();
        }

        public void Disable()
        {
            if (!checkingActive) return;
            checkingActive = false;
            StopPredictedChaseTimer();
        }

        // --- COROUTINE MANAGEMENT ---
        // Starts the timer
        private void StartPredictedChaseTimer()
        {
            if (isPredictingHabit) {
                return;
            }
            isPredictingHabit = true;
            predictedChaseTimer = PredictedChaseTimer();
            CoroutineManager.Instance.Run(predictedChaseTimer);
        }

        private void StopPredictedChaseTimer()
        {
            if (!isPredictingHabit || CoroutineManager.Instance == null) return;
            CoroutineManager.Instance.Stop(predictedChaseTimer);
            predictedChaseTimer = null;
            isPredictingHabit = false;
        }

        private IEnumerator PredictedChaseTimer()
        {
            while (checkingActive)
            {
                yield return new WaitForSeconds(checkFrequency);
                //Debug.Log("Updating Habit Cache");
                if (GameManager.Instance.state == GameManager.GameState.PAUSE) continue;
                UpdateHabitCache(); // always update cache, since we are not storing entire lists of previous (that would take longer going through them all)
            }
        }

    }
}