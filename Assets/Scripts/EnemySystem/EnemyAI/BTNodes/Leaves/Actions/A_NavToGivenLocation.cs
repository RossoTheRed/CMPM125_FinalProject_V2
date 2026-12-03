using UnityEngine;
using System;

namespace EnemyBT.Actions
{
    public class NavToGivenLocation : ActionNode
    {
        private EnemyFSM enemyFSM;
        private Func<Vector3> _positionAction;
        
        public NavToGivenLocation(EnemyFSM enemy, Func<Vector3> action = null) : base() 
        {
            this.enemyFSM = enemy;
            _positionAction = action;
            m_eTickType = TickType.BH_BOTH;
        }

        public sealed override void OnInitialize()
        {
            enemyFSM.EnableNavAgent();

        }

        sealed protected override Status Update() 
        {
            return Status.BH_RUNNING;
        }

        sealed protected override Status FixedUpdate()
        {
            //Debug.Log("Given Location Navigation");
            if (enemyFSM.sourceRB.linearVelocity.sqrMagnitude > 0.1f)
            {
                GeneralActions.RotateTowardsDir(enemyFSM.sourceRB, enemyFSM.rotateSpeed);
            }
            Status status = enemyFSM.SetNavTargetPosition(_positionAction());
            // set target position must be run, right now it just runs its own
            // current target position, waiting for something to update it


            
            return status;
        }

        
    }
}
