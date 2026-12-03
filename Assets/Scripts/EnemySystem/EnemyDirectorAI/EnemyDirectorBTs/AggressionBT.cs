using UnityEngine;
using EnemyBT.Conditions;
using EnemyBT.Actions;

namespace EnemyBT.Tree
{
    

    public class AggressionBT : EnemyBaseBT
    {
        public AggressionBT(EnemyBlackboard enemyBlackboard) : base(enemyBlackboard) {}

        protected override BehaviorTreeBuilder BuildBehaviorTree(EnemyBlackboard eBoard)
        {
            //Debug.Log(eBoard.gridData.gridSpacing);
            Debug.Log("Built");
            BehaviorTreeBuilder bt = new BehaviorTreeBuilder()
            .ActiveParallel(Parallel.Policy.REQUIREONE, Parallel.Policy.REQUIREALL)
                .Sequence() // handle state transitions
                    //.Condition(new ConditionNode(()=>!eBoard._isLocationKnown))
                    .Condition(new WaitForConditionUnlessReset(eBoard.enemyDirectorFSM.durationOfAggression, ()=>eBoard._isLocationKnown, eBoard.enemyDirectorFSM.updateFreqTime))
                    //.Action(new WaitForCoroutine(eBoard.enemyDirectorFSM.durationOfAggression, ()=>eBoard.lastKnownPosition.isLocationKnown))
                    .Action(new TransitionToState(eBoard.enemyDirectorFSM, EnemyDirectorFSM.StateId.Calm))
                .End()
                .Sequence() // find random guided room
                    // condition right here to check if player not close to guided room, although probably not needed and can be assumed after P1, and P2
                    .Selector() // find out what kind of room we need
                        // if we get list of special rooms, then we can have another thing here, right now its going ot default to only one sequence
                        .Sequence()
                            .Action(new RandomDFS(eBoard, ()=>eBoard.enemyFSM.target.transform.position, eBoard.enemyDirectorFSM.aggressionHintsMinStep, eBoard.enemyDirectorFSM.aggressionHintsMaxStep))
                        .End()
                    .End()
                .End()
            .End();

            return bt;
        }
    }

}