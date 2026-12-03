using EnemyBT.Tree;
using UnityEngine;

namespace EnemyStates {

    public class PatrolState : StateComponent<EnemyFSM>
    {
        private EnemyBaseBT behaviorTree;
        public PatrolState(EnemyBaseBT bt, EnemyFSM machine) : base(machine)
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
            behaviorTree.Tick();
        }
        public override void FixedUpdate(float dt)
        {
            Debug.Log("EnemyFSM: Patrol State");
            behaviorTree.FixedTick();
        }


    }


}