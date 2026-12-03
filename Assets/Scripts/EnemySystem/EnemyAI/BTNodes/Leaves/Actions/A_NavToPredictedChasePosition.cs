using EnemyBT.BlackboardData;
using UnityEngine;
using NavigationSolver;

namespace EnemyBT.Actions
{
    public class NavToPredictedChasePosition : ActionNode
    {
        private EnemyBlackboard enemyBlackboard;
        
        public NavToPredictedChasePosition(EnemyBlackboard enemyBlackboard) : base() 
        {
            this.enemyBlackboard = enemyBlackboard;
            m_eTickType = TickType.BH_BOTH;
        }

        public sealed override void OnInitialize()
        {
            enemyBlackboard.enemyFSM.EnableNavAgent();

        }
        
        sealed protected override Status Update() 
        {
            // let it figure out where it needs to go?
            return Status.BH_RUNNING;
        }

        sealed protected override Status FixedUpdate()
        {
            //Debug.Log("Predicted Chase Navigation");
            if (enemyBlackboard.enemyFSM.sourceRB.linearVelocity.sqrMagnitude > 0.1f)
            {
                GeneralActions.RotateTowardsDir(enemyBlackboard.enemyFSM.sourceRB, enemyBlackboard.enemyFSM.rotateSpeed);
            }
            Vector3 predictedLocation;
            bool doHide = enemyBlackboard.predictedChase.PredictedTargetChasePosition(out predictedLocation);
            Status status = Status.BH_INVALID;
            if (doHide) status = enemyBlackboard.enemyFSM.SetNavTargetPosition(enemyBlackboard.enemyFSM.target.transform.position);
            else status = enemyBlackboard.enemyFSM.SetNavTargetPosition(predictedLocation);
            //enemyBlackboard.enemyFSM.SetNavTargetPosition
            // set target position must be run, right now it just runs its own
            // current target position, waiting for something to update it


            // will always return success
            return status;
        }
    }

}
