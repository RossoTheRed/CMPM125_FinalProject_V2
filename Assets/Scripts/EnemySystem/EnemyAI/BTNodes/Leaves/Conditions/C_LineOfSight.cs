using System;
using UnityEngine;

namespace EnemyBT.Conditions 
{
public class LineOfSight : ConditionNode
{
    private EnemyBlackboard enemyBlackboard;
    private Status lastCondition;
    public LineOfSight(EnemyBlackboard enemyBlackboard) : base() 
    {
        this.enemyBlackboard = enemyBlackboard;
        m_eTickType = TickType.BH_BOTH;
        lastCondition = Status.BH_FAILURE;
    }

    public override void Reset()
    {
        base.Reset();
        lastCondition = Status.BH_FAILURE;
    }
    sealed protected override Status Update()
    {
        return lastCondition;
    }

    protected sealed override Status FixedUpdate()
    {
        bool condition = GeneralConditions.HasLineOfSight(
            enemyBlackboard.enemyFSM.transform,
            enemyBlackboard.enemyFSM.target.transform,
            enemyBlackboard.enemyFSM.sightDist,
            enemyBlackboard.enemyFSM.targetMask,
            enemyBlackboard.enemyFSM.collisionSightMask
        );
        Debug.Log($"Line of Sight: {lastCondition}");
        lastCondition = condition ? Status.BH_SUCCESS : Status.BH_FAILURE;
        return lastCondition;
        //Debug.Log("Checking");
        //bool condition = GeneralConditions.HasLineOfSight(enemyBlackboard.enemyFSM.transform, enemyBlackboard.enemyFSM.target.transform, enemyBlackboard.enemyFSM.sightDist, enemyBlackboard.enemyFSM.targetMask, enemyBlackboard.enemyFSM.collisionSightMask);
        //return condition ? Status.BH_SUCCESS : Status.BH_FAILURE;
    }
}

}
