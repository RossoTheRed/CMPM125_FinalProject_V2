using UnityEngine;
using EnemyBT.BlackboardData;
using NavigationSolver;

namespace EnemyBT.Actions
{
    public class SendKnownLocation : ActionNode
    {
        private LastKnownPosition lastKnownCache;
        private Rigidbody targetRB;
        private float roomSize;
        
        public SendKnownLocation(LastKnownPosition lastKnown, GameObject target, float roomSize) : base() 
        {
            this.roomSize = roomSize;
            lastKnownCache = lastKnown;
            targetRB = target.GetComponent<Rigidbody>();
            m_eTickType = TickType.BH_BOTH;
        }

        public sealed override void OnInitialize()
        {

        }

        sealed protected override Status Update() 
        {
            Vector3 pos = targetRB.transform.position;
            Vector2Int gridPos = GridSolver.PositionToGrid(pos, GameManager.Instance.bottomLeftCornerGridPosition, roomSize);
            lastKnownCache.SendKnownData(pos, gridPos, targetRB.linearVelocity);
            return Status.BH_SUCCESS;
        }

        sealed protected override Status FixedUpdate()
        {
            Vector3 pos = targetRB.transform.position;
            Vector2Int gridPos = GridSolver.PositionToGrid(pos, GameManager.Instance.bottomLeftCornerGridPosition, roomSize);
            lastKnownCache.SendKnownData(pos, gridPos, targetRB.linearVelocity);
            
            return Status.BH_SUCCESS;
        }

        
    }
}
