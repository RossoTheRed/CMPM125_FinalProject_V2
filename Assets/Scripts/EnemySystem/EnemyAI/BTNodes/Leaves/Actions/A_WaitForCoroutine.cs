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
            isTimerDone = false;
            if (!isTimerRunning)
            {
                StartCoroutineTimer();
            }
        }

        sealed protected override void OnTerminate(Status status)
        {
            base.OnTerminate(status);
            StopCoroutineTimer();
        }

        sealed protected override Status Update()
        {
            if (_condition != null && _condition())
            {
                isTimerDone = true;
                StopCoroutineTimer();
                return Status.BH_SUCCESS;
            }

            if (isTimerDone)
            {
                StopCoroutineTimer();
                return Status.BH_SUCCESS;
            }

            return isTimerRunning ? Status.BH_RUNNING : Status.BH_FAILURE;
        }

        sealed protected override Status FixedUpdate()
        {
            return Update();
        }

        private void StartCoroutineTimer()
        {
            if (isTimerRunning || CoroutineManager.Instance == null) return;
            isTimerDone = false;
            isTimerRunning = true;
            timerCoroutine = WaitingTimer();
            CoroutineManager.Instance.Run(timerCoroutine);
        }

        private void StopCoroutineTimer()
        {
            if (timerCoroutine != null && CoroutineManager.Instance != null)
            {
                CoroutineManager.Instance.Stop(timerCoroutine);
            }
            timerCoroutine = null;
            isTimerRunning = false;
        }

        private IEnumerator WaitingTimer()
        {
            isTimerDone = false;
            float currTime = 0f;

            while (currTime < time)
            {
                if (GameManager.Instance != null && GameManager.Instance.state == GameManager.GameState.PAUSE)
                {
                    yield return null;
                    continue;
                }

                if (_condition != null && _condition())
                {
                    isTimerDone = true;
                    isTimerRunning = false;
                    yield break;
                }

                currTime += Time.deltaTime;
                yield return null;
            }

            isTimerDone = true;
            isTimerRunning = false;
        }
    }
}