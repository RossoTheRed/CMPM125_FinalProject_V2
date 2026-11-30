using UnityEngine;
using EnemyBT.Conditions;
using EnemyBT.Actions;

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
            .Sequence() // should we chase
                .Action(new RandomDFS(eBoard, eBoard.GetMinDFSRandStep(), eBoard.GetMaxDFSRandStep()))
            .End()
        .End();

        return bt;
    }
}

}