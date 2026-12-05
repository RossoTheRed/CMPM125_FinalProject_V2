using EnemyBT.Tree;
using UnityEngine;

namespace EnemyStates {

public class ChaseState : StateComponent<EnemyFSM>
{
    private EnemyBaseBT behaviorTree;
    public ChaseState(EnemyBaseBT bt, EnemyFSM machine) : base(machine)
    {
        behaviorTree = bt;
        behaviorTree.OnInitialize();
    }

    public override void Enter(StateComponent previousState)
    {
        behaviorTree.OnInitialize();
    }
    public override void Exit(StateComponent nextState) {}
    public override void Update(float dt)
    {
        if (behaviorTree.GetRootNode().IsTerminated())
            {
                behaviorTree.OnInitialize();
            }
        behaviorTree.Tick();
    }
    public override void FixedUpdate(float dt)
    {
        if (GameManager.Instance.state == GameManager.GameState.PAUSE) ChangeState(EnemyFSM.StateId.Disabled);
        //Debug.Log("EnemyFSM: Chase State");
        if (stateMachine.sourceRB.linearVelocity.magnitude>0.1f)
            AudioManager.Instance.PlayTrackedEnemySFX(AudioManager.Instance.GetAudioLibrary().sfxClips["CreatureWalk"], 0.75f);
        stateMachine.UpdateLocomotionAnimation();
        stateMachine.navAgent.velocity = stateMachine.sourceRB.linearVelocity;
        behaviorTree.FixedTick();
    }


}


}