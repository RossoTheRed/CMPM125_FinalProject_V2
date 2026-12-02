using UnityEngine;
using System;
using EnemyBT.BlackboardData; // Need this to access LastKnownPosition

namespace EnemyBT.Conditions 
{
    public class WaitForConditionUnlessReset : ConditionNode
    {
        private float maxTime;
        private Func<bool> _resetCondition;
        private float currentTime;
        private bool isTimerRunning;

        public WaitForConditionUnlessReset(float timeToDrop, Func<bool> resetCondition) : base() 
        {
            maxTime = timeToDrop;
            _resetCondition = resetCondition;
            isTimerRunning = false;
            
            m_eTickType = TickType.BH_LOGIC;
        }

        sealed public override void OnInitialize()
        {
            if (!isTimerRunning)
            {
                currentTime = 0f;
                isTimerRunning = true;
            }
            
        }

        sealed protected override Status Update() 
        {
            if (_resetCondition != null && _resetCondition())
            {
                currentTime = 0f;
                return Status.BH_FAILURE; 
            }

            currentTime += Time.deltaTime;

            if (currentTime >= maxTime)
            {
                isTimerRunning = false;
                return Status.BH_SUCCESS;
            }

            return Status.BH_FAILURE;
        }
    }
}