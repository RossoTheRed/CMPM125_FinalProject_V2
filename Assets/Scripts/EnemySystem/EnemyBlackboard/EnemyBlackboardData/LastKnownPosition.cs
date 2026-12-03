using System.Collections;
using UnityEngine;

namespace EnemyBT.BlackboardData
{
    public class LastKnownPosition
    {
        public Vector3 lastRoomPosition {get; private set;}

        public Vector2Int lastRoomGridPosition {get; private set;}
        public Vector3 lastKnownLinearVelocity {get; private set;}
        public float lastSeenTime { get; private set; } // ADD THIS
        public int roomsTraversed {get ; private set; } = 0;
        private float timeToTraverseRoom; // time to traverse room for player
        private int maxRoomReset; // reset at this many rooms traversed in time
        // Coroutine
        private IEnumerator knownTimer;
        public bool isLocationKnown {get; private set;}

        
        public LastKnownPosition(float timeTraversal, int maxRoom)
        {
            isLocationKnown = false;
            lastRoomPosition = Vector3.zero;
            lastRoomGridPosition = Vector2Int.zero;
            timeToTraverseRoom = timeTraversal;
            maxRoomReset = maxRoom;
        }

        // Sets the known position and kicks off the timer (need coroutine manager)
        public void SendKnownData(Vector3 position, Vector2Int gridPosition, Vector3 velocity)
        {
            //Debug.Log("Sent Known Pos");
            lastRoomPosition = position;
            lastRoomGridPosition = gridPosition;
            lastKnownLinearVelocity = velocity;
            lastSeenTime = Time.time;
            StartKnownTimer();
        }

        // Starts the timer, and resets it if started again (could be expensive)
        private void StartKnownTimer()
        {
            if (isLocationKnown) {
                StopKnownTimer();
            }
            //Debug.Log("Known Loc Timer Starting");
            isLocationKnown = true;
            knownTimer = KnownLocationTimer();
            CoroutineManager.Instance.Run(knownTimer);
        }

        private void StopKnownTimer()
        {
            if (!isLocationKnown || CoroutineManager.Instance == null) return;
            CoroutineManager.Instance.Stop(knownTimer);
            knownTimer = null;
            isLocationKnown = false;
            //Debug.Log("known no more");
        }

        private IEnumerator KnownLocationTimer()
        {
            roomsTraversed = 0;
            while (roomsTraversed < maxRoomReset)
            {
                yield return new WaitForSeconds(timeToTraverseRoom);
                roomsTraversed++;
            }
            roomsTraversed = 0;
            StopKnownTimer();
        }
    }
}
