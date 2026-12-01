using UnityEngine;

/*namespace EnemyBT.Actions
{
public class NavToPredictedRoom : ActionNode
{
    private EnemyBlackboard enemyBlackboard;
    
    public NavToPredictedRoom(EnemyBlackboard enemyBlackboard) : base() 
    {
        this.enemyBlackboard = enemyBlackboard;
        m_eTickType = TickType.BH_BOTH;
    }

    public sealed override void OnInitialize()
    {
        enemyBlackboard.enemyFSM.EnableNavAgent();

    }
    
    sealed protected override Status Update() 
    {
        // because there is a fixed update, it should go and commit those actions
        return Status.BH_RUNNING;
    }

    sealed protected override Status FixedUpdate()
    {
        Debug.Log("Predicted Room Navigation");
        if (enemyBlackboard.enemyFSM.sourceRB.linearVelocity.sqrMagnitude > 0.1f)
        {
            GeneralActions.RotateTowardsDir(enemyBlackboard.enemyFSM.sourceRB, enemyBlackboard.enemyFSM.rotateSpeed);
        }
        Status status = enemyBlackboard.enemyFSM.SetNavTargetPosition(enemyBlackboard.GetPredictedRoomPosition());
        // set target position must be run, right now it just runs its own
        // current target position, waiting for something to update it


        // will always return success
        return status;
    }

    
}
}*/