using System;
using UnityEngine;

namespace EnemyBT.Actions
{
public class TransitionToState : ActionNode
{
    private EnemyBlackboard enemyBlackboard;
    private StateMachine stateMachine;
    private Enum stateEnum;
    public TransitionToState(StateMachine stateMachine, Enum state) : base() 
    {
        //this.enemyBlackboard = enemyBlackboard;
        this.stateMachine = stateMachine;
        this.stateEnum = state;

        m_eTickType = TickType.BH_LOGIC;
    }
    
    sealed protected override Status Update() 
    {
        stateMachine.TransitionState(stateEnum);
        //Debug.Log($"Transitioning to State {stateEnum}");
        return Status.BH_SUCCESS;
    }

    sealed protected override Status FixedUpdate()
    {
        return Status.BH_SUCCESS;
    }
    
}
}