//using System.Diagnostics;
using UnityEngine;

public class Parallel : Composite
{
    public enum Policy
    {
        REQUIREONE,
        REQUIREALL
    };
    protected Policy m_eSuccessPolicy;
    protected Policy m_eFailurePolicy;
    public Parallel (Policy success, Policy failure)
    {
        m_eSuccessPolicy = success;
        m_eFailurePolicy = failure;
        m_eTickType = TickType.BH_BOTH;
    }

    sealed public override void OnInitialize()
    {
        //Debug.Log("Init Parallel");
        base.OnInitialize(); // not sure if this is after or before
        foreach (var child in m_Children)
        {
            if (child.GetStatus() == Status.BH_SUCCESS || child.GetStatus() == Status.BH_FAILURE || child.GetStatus() == Status.BH_INVALID)
            {
                //Debug.Log($"Reset Parallel: {child}");
                child.Reset(); // warning, if you need cached values, this will reset them, might figure out a way around this if possible?
            }
        }
        //base.OnInitialize();
    }

    protected override Status Update()
    {
        //Debug.Log("Update Parallel");
        int iSuccessCount = 0, iFailureCount = 0;
        foreach (var child in m_Children)
        {
            //Debug.Log($"Parallel: {child}");
            // if condition failed/seq failed reset it so it can check again

            if (!child.IsTerminated()) child.Tick();
            //Debug.Log($"Parallel Stat: {child.GetStatus()}");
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
        }
        if (m_eFailurePolicy == Policy.REQUIREALL && iFailureCount == m_Children.Count) return Status.BH_FAILURE;
        if (m_eSuccessPolicy == Policy.REQUIREALL && iSuccessCount == m_Children.Count) return Status.BH_SUCCESS;
        return Status.BH_RUNNING;
    }

    protected override Status FixedUpdate()
    {
        if (GetStatus() != Status.BH_RUNNING) return GetStatus();

        int iSuccessCount = 0, iFailureCount = 0;

        foreach(var child in m_Children)
        {
            //Debug.Log($"Parallel: {child}");
            if (child.GetStatus() == Status.BH_RUNNING  || child.GetTickType() == TickType.BH_BOTH)
            {
                child.FixedTick();
            }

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

    sealed protected override void OnTerminate(Status status)
    {
        foreach (var child in m_Children)
        {
            if (child.IsRunning()) child.Abort();
        }
    }
}
