using UnityEngine;

// NOTE: Change name to target's position at this point?
namespace EnemyBT.Actions
{
public class NavToLocation : ActionNode
{
    private EnemyBlackboard enemyBlackboard;
    
    public NavToLocation(EnemyBlackboard enemyBlackboard) : base() 
    {
        this.enemyBlackboard = enemyBlackboard;
        m_eTickType = TickType.BH_BOTH;
    }

    public sealed override void OnInitialize()
    {
        //enemyBlackboard.enemyFSM.EnableNavAgent();

    }

    sealed protected override Status Update() 
    {
        // because there is a fixed update, it should go and commit those actions
        return Status.BH_RUNNING;
    }

    sealed protected override Status FixedUpdate()
    {
        Debug.Log("Player Location Navigation");
        if (enemyBlackboard.enemyFSM.sourceRB.linearVelocity.sqrMagnitude > 0.1f)
        {
            GeneralActions.RotateTowardsDir(enemyBlackboard.enemyFSM.sourceRB, enemyBlackboard.enemyFSM.rotateSpeed);
        }
        Status status = enemyBlackboard.enemyFSM.SetNavTargetPosition(enemyBlackboard.enemyFSM.target.transform.position);
        // set target position must be run, right now it just runs its own
        // current target position, waiting for something to update it


        
        return status;
    }

    /*protected bool FindValidPosition(Vector3 location, out Vector3 finalLocation)
    {
        finalLocation = Vector3.zero;
        if (enemyBlackboard.enemyFSM.hasNavPath) return false;
        float radius = 2f;
        if (!NavMesh.SamplePosition(location, out NavMeshHit targetHit, radius, enemyBlackboard.enemyFSM.collisionSightMask))
        {
            return false;
        }

        NavMeshPath path = new NavMeshPath();
        if (!NavMesh.CalculatePath(
            enemyBlackboard.enemyFSM.transform.position,
            targetHit.position,
            enemyBlackboard.enemyFSM.collisionSightMask,
            path))
        {
            return false;
        }

        enemyBlackboard.enemyFSM.path = path;

        finalLocation = targetHit.position;
        return true;
    }*/
}
}
