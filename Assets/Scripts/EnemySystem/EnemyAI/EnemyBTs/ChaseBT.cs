using UnityEngine;
using EnemyBT.Conditions;
using EnemyBT.Actions;
using EnemyBT.BlackboardData;

namespace EnemyBT.Tree
{
    
public class ChaseBT : EnemyBaseBT
{

    public ChaseBT(EnemyBlackboard enemyBlackboard) : base(enemyBlackboard) {}
    protected override BehaviorTreeBuilder BuildBehaviorTree(EnemyBlackboard eBoard)
    {
        Debug.Log("Built");
        BehaviorTreeBuilder bt = new BehaviorTreeBuilder()
        .Selector()
            .ActiveParallel(Parallel.Policy.REQUIREONE, Parallel.Policy.REQUIREALL) // will make sure to run through all its children
                .Sequence() // acts like a thread resetting the last known position if we see the target (I dont put it later, since there is a chance of running)
                    .Condition(new LineOfSight(eBoard))
                    .ForceFailure(new SendKnownLocation(eBoard.lastKnownPosition, eBoard.enemyFSM.target, eBoard.GetRoomSize()))
                .End()
                .Sequence() // should we transition to calm (if line of sight, stop timer)
                    .Condition(new WaitForConditionUnlessReset(eBoard.enemyFSM.durationOfChase, ()=>eBoard._isLocationKnown, 0f))
                    .Action(new DisablePredictionChaseCaching(eBoard))
                    .Action(new TransitionToState(eBoard.enemyFSM, EnemyFSM.StateId.Patrol))
                .End()
                .Selector() // Splits up the action of halting and transitions to the rest of what happens inside
                    .Sequence() // if enemy close enough just go straight to them and attack
                        .Condition(new LineOfSight(eBoard))
                        .Condition(new TargetClose(eBoard.enemyFSM.gameObject, eBoard.enemyFSM.target, eBoard.enemyFSM.chaseDist))
                        .Action(new NavToTargetLocation(eBoard)) // once reach position, check if you are close enough to attack
                        .Condition(new TargetClose(eBoard.enemyFSM.gameObject, eBoard.enemyFSM.target, eBoard.enemyFSM.attackDist))
                        .Action(new AttackTarget(eBoard))

                    .End()
                    //.Sequence() // process for later which is if we should just go to the predicted room (i have stuff planned)
                    
                    //.End()
                    .Selector() // Break off from director and predict chase (actions with running)
                        .Sequence() // hide if player is juking
                            .Condition(new CheckFreqHabit(eBoard, PredictedChase.TrackedHabit.HABIT_JUKE))
                            // as of right now the enemy will just stay chase the player
                            .Action(new NavToPredictedChasePosition(eBoard))
                        .End()
                        .Sequence() // go to future room if escaping
                            .Condition(new CheckFreqHabit(eBoard, PredictedChase.TrackedHabit.HABIT_ESCAPE))
                            .Action(new NavToPredictedChasePosition(eBoard))
                        .End()
                        .Sequence() // chase player if staying
                            .Condition(new CheckFreqHabit(eBoard, PredictedChase.TrackedHabit.HABIT_STAY))
                            .Action(new NavToPredictedChasePosition(eBoard))
                        .End()
                    .End()
                .End()
            .End()
            .Sequence() // handles if we are not in the predicted room, and enemy should stop moving
                .Action(new HaltAcceleration(eBoard))
            .End()
        .End();

        return bt;
    }
}

}