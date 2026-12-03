using EnemyBT.Tree;
using UnityEngine;

namespace EnemyStates {

    public class ChaseState : StateComponent<EnemyFSM>
    {
        private EnemyBaseBT behaviorTree;
        public ChaseState(EnemyBaseBT bt, EnemyFSM machine) : base(machine)
        {
            behaviorTree = bt;
            behaviorTree.OnInitialize();
        }

        public override void Enter(StateComponent previousState)
        {
            if (behaviorTree != null && behaviorTree.GetRootNode() != null)
            {
                behaviorTree.GetRootNode().Reset();
            }
            behaviorTree.OnInitialize();
        }
        public override void Exit(StateComponent nextState) 
        {
            if (behaviorTree != null && behaviorTree.GetRootNode() != null)
            {
                behaviorTree.GetRootNode().Reset();
            }
        }
        public override void Update(float dt)
        {
            if (behaviorTree.GetRootNode().IsTerminated())
                {
                    behaviorTree.OnInitialize();
                }
            behaviorTree.Tick();
        }
        public override void FixedUpdate(float dt)
        {
            Debug.Log("EnemyFSM: Chase State");
            behaviorTree.FixedTick();
        }


    }


}