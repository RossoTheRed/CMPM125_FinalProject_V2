using UnityEngine;
using System;
using EnemyBT.BlackboardData;

namespace EnemyBT.Conditions 
{
    public class WaitForConditionUnlessReset : ConditionNode
    {
        private float maxTime;
        private Func<bool> _resetCondition;
        private float currentTime;
        private float offsetInterval; // interval incase BT isn't run every frame, maybe every 5 seconds, etc
        private bool isTimerRunning;
        private bool hasTimerFinished;

        public WaitForConditionUnlessReset(float timeToDrop, Func<bool> resetCondition, float offsetInterval = 1f) : base() 
        {
            maxTime = timeToDrop;
            _resetCondition = resetCondition;
            this.offsetInterval = offsetInterval;
            isTimerRunning = false;
            hasTimerFinished = true;
            m_eTickType = TickType.BH_BOTH;
        }

        sealed public override void OnInitialize()
        {
            if (hasTimerFinished)
            {
                hasTimerFinished = false;
                currentTime = 0f;
                isTimerRunning = true;
            }
        }

        sealed protected override void OnTerminate(Status status)
        {
            base.OnTerminate(status);
            if (hasTimerFinished)
            {
                isTimerRunning = false;
                currentTime = 0f;
            }
            
        }

        sealed protected override Status Update() 
        {
            return Status.BH_RUNNING;
            
        }
        sealed protected override Status FixedUpdate()
        {
            if (!isTimerRunning)
            {
                OnInitialize();
            }

            if (_resetCondition != null && _resetCondition())
            {
                //Debug.Log("reset timer for waiting");
                currentTime = 0f;
                return Status.BH_RUNNING; 
            }
            Debug.Log($"still aggressive searching: {currentTime}");
            currentTime += Time.fixedDeltaTime + offsetInterval;

            if (currentTime >= maxTime)
            {
                hasTimerFinished = true;
                isTimerRunning = false;
                currentTime = 0f;
                //Debug.Log("timer done! yipeeeeeeeeeee");
                return Status.BH_SUCCESS;
            }

            return Status.BH_RUNNING;
        }
    }
}