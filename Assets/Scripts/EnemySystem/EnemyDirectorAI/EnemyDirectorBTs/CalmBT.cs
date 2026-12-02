using UnityEngine;
using EnemyBT.Conditions;
using EnemyBT.Actions;
using EnemyBT.BlackboardData;

namespace EnemyBT.Tree
{
    

public class CalmBT : EnemyBaseBT
{
    public CalmBT(EnemyBlackboard enemyBlackboard) : base(enemyBlackboard) {}

    protected override BehaviorTreeBuilder BuildBehaviorTree(EnemyBlackboard eBoard)
    {
        //Debug.Log(eBoard.gridData.gridSpacing);
        Debug.Log("Built");
        BehaviorTreeBuilder bt = new BehaviorTreeBuilder()
        .Selector()
            .Sequence() // coroutine/condition, should we move to aggression state
                .Action(new WaitForCoroutine(eBoard.enemyDirectorFSM.durationOfCalm, ()=>eBoard.lastKnownPosition.isLocationKnown))
                .Action(new TransitionToState(eBoard.enemyDirectorFSM, EnemyDirectorFSM.StateId.Aggressive))
            .End()
            .Sequence() // should we chase
                .Action(new RandomDFS(eBoard, eBoard.GetMinDFSRandStep(), eBoard.GetMaxDFSRandStep()))
            .End()
        .End();

        return bt;
    }
}

}