//using System.Diagnostics;
using UnityEngine;

public class ActiveParallel : Parallel
{
    public ActiveParallel(Policy success, Policy failure) : base(success, failure)
    {

    }

    sealed protected override Status Update()
    {
        //Debug.Log("Update Parallel");
        int iSuccessCount = 0, iFailureCount = 0;
        foreach (var child in m_Children)
        {
            //Debug.Log($"Parallel: {child}");
            // if condition failed/seq failed reset it so it can check again
            //child.GetStatus() != Status.BH_RUNNING
            if (child.IsTerminated() && child.GetTickType() != TickType.BH_PHYSICS)
            {
                child.Reset();
            }

            if (!child.IsTerminated()) child.Tick();
            if (child.GetStatus() == Status.BH_SUCCESS)
            {
                ++iSuccessCount;
                if (m_eSuccessPolicy == Policy.REQUIREONE) return Status.BH_SUCCESS;
            }

            if (child.GetStatus() == Status.BH_FAILURE)
            {
                ++iFailureCount;
                if (m_eFailurePolicy == Policy.REQUIREONE) return Status.BH_FAILURE;
            }
            //Debug.Log($"Parallel Stat: {child.GetStatus()}");
        }
        if (m_eFailurePolicy == Policy.REQUIREALL && iFailureCount == m_Children.Count) return Status.BH_FAILURE;
        if (m_eSuccessPolicy == Policy.REQUIREALL && iSuccessCount == m_Children.Count) return Status.BH_SUCCESS;
        return Status.BH_RUNNING;
    }

    sealed protected override Status FixedUpdate()
    {
        //if (GetStatus() != Status.BH_RUNNING) return GetStatus();
        //Debug.Log($"Parallel Fixed");
        int iSuccessCount = 0, iFailureCount = 0;

        foreach(var child in m_Children)
        {
            //Debug.Log($"Parallel: {child}");
            // fix tick if its running or invalid (has just reset) 
            // dont fixx tick if already succeeded or failed
            if (child.GetStatus() == Status.BH_RUNNING || 
            (child.GetStatus() == Status.BH_SUCCESS && child.GetTickType() == TickType.BH_BOTH) ||
            child.GetStatus() == Status.BH_INVALID)
            {
                child.FixedTick();
            }
            //Debug.Log($"Parallel Stat: {child.GetStatus()}");
            if (child.GetStatus() == Status.BH_SUCCESS)
            {
                ++iSuccessCount;
                if (m_eSuccessPolicy == Policy.REQUIREONE) return Status.BH_SUCCESS;
            }
            else if (child.GetStatus() == Status.BH_FAILURE)
            {
                ++iFailureCount;
                if (m_eFailurePolicy == Policy.REQUIREONE) return Status.BH_FAILURE;
            }
        }

        if (m_eFailurePolicy == Policy.REQUIREALL && iFailureCount == m_Children.Count) return Status.BH_FAILURE;
        if (m_eSuccessPolicy == Policy.REQUIREALL && iSuccessCount == m_Children.Count) return Status.BH_SUCCESS;
        
        return Status.BH_RUNNING;
    }
}
