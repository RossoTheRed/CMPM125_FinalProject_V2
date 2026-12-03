using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// template class
public abstract class BehaviorTree
{
    protected Behavior m_pRoot;
    //protected BehaviorTreeBuilder behaviorTreeBuilder;
    public BehaviorTree()
    {
        
    }

    //protected abstract BehaviorTreeBuilder BuildBehaviorTree();
        //BehaviorTreeBuilder bt = new BehaviorTreeBuilder()
        // put your methods here
        //.End();

        //behaviorTreeBuilder = bt;
        //m_pRoot = bt.Build();

    public Behavior GetRootNode()
    {
        return m_pRoot;
    }

    public void OnInitialize()
    {
        if (m_pRoot == null) return;
        
        m_pRoot.OnInitialize();
    }
    public void Tick()
    {
        //Debug.Log("Ticking");
        if (m_pRoot == null) return;
        if (m_pRoot.IsTerminated())
        {
            m_pRoot.Reset();
        }
        m_pRoot.Tick();
    }

    public void FixedTick()
    {
        //Debug.Log("FixedTicking");
        if (m_pRoot == null) return;
        if (m_pRoot.IsTerminated())
        {
            m_pRoot.Reset();
        }
        m_pRoot.FixedTick();
    }

}
