using System;
using EnemyBT.BlackboardData;
using UnityEngine;

namespace EnemyBT.Actions
{
    public class DisablePredictionChaseCaching : ActionNode
    {
        private EnemyBlackboard eBoard;
        public DisablePredictionChaseCaching (EnemyBlackboard enemyBlackboard) : base() 
        {
            this.eBoard = enemyBlackboard;

            m_eTickType = TickType.BH_BOTH;
        }
        
        sealed protected override Status Update() 
        {
            return Status.BH_SUCCESS;
        }

        sealed protected override Status FixedUpdate()
        {
            if (eBoard.predictedChase.checkingActive) eBoard.predictedChase.Disable();
            return Status.BH_SUCCESS;
        }
        
    }
}