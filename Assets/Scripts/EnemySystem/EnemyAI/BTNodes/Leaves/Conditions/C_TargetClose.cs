using System;
using NavigationSolver;
using UnityEngine;

namespace EnemyBT.Conditions 
{
    public class TargetClose : ConditionNode
    {
        private GameObject source;
        private GameObject target;
        private float distance;
        public TargetClose(GameObject source, GameObject target, float distance) : base() 
        {
            this.source = source;
            this.target = target;
            this.distance = distance;
            m_eTickType = TickType.BH_LOGIC;
        }

        sealed protected override Status Update()
        {
            bool condition = Vector3.Distance(source.transform.position, target.transform.position) <= distance;

            return condition ? Status.BH_SUCCESS : Status.BH_FAILURE;
        }

        /*private bool DeadEndCheck()
        {
            if (enemyBlackboard.gridData.CheckTileType(GridSolver.PositionToGrid(enemyBlackboard.enemyFSM.target.transform.position, GameManager.Instance.bottomLeftCornerGridPosition, enemyBlackboard.GetRoomSize())) == TileType.Room) 
            {
                
            }
        }*/
    }

}
