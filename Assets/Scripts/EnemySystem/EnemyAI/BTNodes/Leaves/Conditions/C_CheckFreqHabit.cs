using System;
using UnityEngine;
using EnemyBT.BlackboardData;

namespace EnemyBT.Conditions 
{
public class CheckFreqHabit : ConditionNode
{
    private EnemyBlackboard enemyBlackboard;
    private PredictedChase.TrackedHabit _habit;
    public CheckFreqHabit(EnemyBlackboard enemyBlackboard, PredictedChase.TrackedHabit habit) : base() 
    {
        this.enemyBlackboard = enemyBlackboard;
        _habit = habit;
        m_eTickType = TickType.BH_LOGIC;
    }

    sealed protected override Status Update()
    {
        PredictedChase.TrackedHabit freqHabit = enemyBlackboard.predictedChase.FindMostFreqHabit();
        
        return freqHabit == _habit ? Status.BH_SUCCESS : Status.BH_FAILURE;
    }
}

}
