using UnityEditor.PackageManager.Requests;
using UnityEngine;

namespace EnemyBT.Actions
{
    public class AttackTarget : ActionNode
    {
        private EnemyBlackboard enemyBlackboard;
        
        public AttackTarget(EnemyBlackboard enemyBlackboard) : base() 
        {
            this.enemyBlackboard = enemyBlackboard;
            m_eTickType = TickType.BH_BOTH;
        }

        public sealed override void OnInitialize()
        {
            
        }

        sealed protected override Status Update() 
        {
            // this is more physics based, but we dont want to hold up the script
            return Status.BH_SUCCESS;
        }

        sealed protected override Status FixedUpdate()
        {
            
            if (!enemyBlackboard.enemyFSM._isAttacking) 
            {
                enemyBlackboard.enemyFSM.RequestAttack();
            }

            return Status.BH_SUCCESS;
        }

        

        
    }
}
