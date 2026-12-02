using System.Collections;
using System;
using UnityEngine;
using Unity.VisualScripting;

namespace EnemyBT.Actions
{
    public class WaitForCoroutine : ActionNode
    {
        private IEnumerator timerCoroutine;
        private bool isTimerDone;
        private bool isTimerRunning;
        private float time;
        private Func<bool> _condition;
        
        // This is great for waiting for a set period of time before transitioning to a state, acting like a lock, but with additional conditional check
        // lets say if time or if the enemy has switched to a chase state, set enemy director to this state
        public WaitForCoroutine(float time, Func<bool> condition = null) : base() 
        {
            this.time = time;
            _condition = condition;
            isTimerDone = false;
            isTimerRunning = false;
            m_eTickType = TickType.BH_BOTH;
        }

        public sealed override void OnInitialize()
        {
            // this could be bad, maybe put in update because it could be skipped somewhere if there is something "running" - chris
            if (!isTimerDone && !isTimerRunning)
            {
                StartCoroutineTimer();
            }
        }
        
        sealed protected override Status Update() 
        {
            if (isTimerDone || (_condition != null && _condition()))
            {
                StopCoroutineTimer();
                return Status.BH_SUCCESS;
            }            
            return Status.BH_FAILURE;
        }

        sealed protected override Status FixedUpdate()
        {
            return Update();
        }

        // --- COROUTINE MANAGEMENT ---
        // Starts the timer
        private void StartCoroutineTimer()
        {
            if (isTimerRunning) return;
            timerCoroutine = WaitingTimer();
            isTimerRunning = true;
            CoroutineManager.Instance.Run(timerCoroutine);
        }

        private void StopCoroutineTimer()
        {
            if (timerCoroutine != null)
            {
                isTimerRunning = false;
                CoroutineManager.Instance.Stop(timerCoroutine);
                timerCoroutine = null;
            }
        }


        private IEnumerator WaitingTimer()
        {
            isTimerDone = false;
            float currTime = 0;
            while (currTime < time)
            {
                if (GameManager.Instance.state == GameManager.GameState.PAUSE)
                {
                    yield return null;
                }

                currTime += Time.deltaTime;

                if (_condition != null && _condition())
                {
                    isTimerDone = true;
                    yield break;
                }
                yield return null;
            }

            isTimerDone = true;
        }
    }

    
}