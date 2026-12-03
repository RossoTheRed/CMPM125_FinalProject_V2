using UnityEngine;
using EnemyBT.Conditions;
using EnemyBT.Actions;

namespace EnemyBT.Tree
{
    
public class PatrolBT : EnemyBaseBT
{

    public PatrolBT(EnemyBlackboard enemyBlackboard) : base(enemyBlackboard) {}
    protected override BehaviorTreeBuilder BuildBehaviorTree(EnemyBlackboard eBoard)
    {
        Debug.Log("Built");
        BehaviorTreeBuilder bt = new BehaviorTreeBuilder()
        .Selector()
            //.Sequence() // just makes sure that the chase buffer is off
                //.Action(new DisablePredictionChaseCaching(eBoard))
            //.End()
            .Parallel(Parallel.Policy.REQUIREONE, Parallel.Policy.REQUIREALL) // will make sure to run through all its children
                .Sequence() // should we transition to chase
                    .Condition(new LineOfSight(eBoard))
                    .Action(new SendKnownLocation(eBoard.lastKnownPosition, eBoard.enemyFSM.target, eBoard.GetRoomSize()))
                    .Action(new EnablePredictionChaseCaching(eBoard))
                    .Action(new PlayStinger())
                    .Action(new TransitionToState(eBoard.enemyFSM, EnemyFSM.StateId.Chase))
                .End()
                .Selector() // Splits up the action of halting and transitions to the rest of what happens inside
                    .Sequence() // pure wander random pathfind if the enemy director has a heart attack
                        .Condition(new ConditionNode(()=> !eBoard._isValidPrediction)) // not valid prediction
                        .Action(new RandomDFS(eBoard, ()=>eBoard.enemyFSM.transform.position, eBoard.GetMinDFSRandStep(), eBoard.GetMaxDFSRandStep()))
                        .Action(new NavToPredictedRoom(eBoard))
                    .End()
                    /*.Sequence() // in predicted room
                        .Condition(new PredictedRoomExist(eBoard))
                        .Condition(new InPredictedRoom(eBoard))
                        .Action(new NavToPredictedRoom(eBoard))
                        // maybe some unique trap or interaction? he does a handstand - chris
                    .End()*/
                    .Sequence() // not in predicted room
                        .Condition(new PredictedRoomExist(eBoard))
                        // this is where we might also handle traps while moving, where we slow down (only if we can implement traps) - chris
                        .Action(new NavToPredictedRoom(eBoard))
                    .End()
                .End()
            .End()
            .Sequence() // handles if we are not in the predicted room
                .Action(new HaltAcceleration(eBoard))
            .End()
        .End();

        return bt;
    }
}

}