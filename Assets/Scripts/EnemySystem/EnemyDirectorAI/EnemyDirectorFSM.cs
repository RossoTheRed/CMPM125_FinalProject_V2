using UnityEngine;
using EnemyBT;
using EnemyBT.Tree;
using EnemyDirectorStates;
using System;
using Unity.AI.Navigation;
using UnityEngine.AI;

public class EnemyDirectorFSM : StateMachine
{
   [Header("References", order = 1)]
    [SerializeField] protected GameObject _target;
    public virtual GameObject target => _target;
    public LayerMask targetMask {get; private set;}
    public LayerMask collisionSightMask {get; private set;}
    /*[SerializeField] protected UniversalEnemyBlackboard _universalEnemyBlackboard;
    public virtual UniversalEnemyBlackboard universalEnemyBlackboard => _universalEnemyBlackboard;  */
    [SerializeField] protected EnemyBlackboard _enemyBlackboard;
    public virtual EnemyBlackboard enemyBlackboard => _enemyBlackboard;
    [SerializeField] protected NavMeshSurface _navMeshSurface;
    private NavMeshSurface navMeshSurface => _navMeshSurface;

    // Enemy Settings
    [Header("Settings", order = 2)]

    [SerializeField] protected float _updateFreqTime = 5f;
    public float updateFreqTime => _updateFreqTime;
    [SerializeField] protected float _durationOfAggression = 10f; // duration of aggression (resets when enemy seeing)
    public virtual float durationOfAggression => _durationOfAggression;
    [SerializeField] protected float _durationOfCalm = 10f; // duration of calm (just goes straght to aggression if enemy seeing)
    public virtual float durationOfCalm => _durationOfCalm;  
    [SerializeField] protected int _aggressionHintsMinStep = 4; // distance room wise from the target
    public int aggressionHintsMinStep => _aggressionHintsMinStep;
    [SerializeField] protected int _aggressionHintsMaxStep = 6; // distance room wise from the target
    public int aggressionHintsMaxStep => _aggressionHintsMaxStep;

    
    

    // Required for state machine initialization
    public enum StateId { Disabled, Calm, Aggressive }
    public bool alive {get ; private set;} = true;
    //private Action SetupGridAction;

    // Awake
    // Sets up the states with proper connections to possible states
     protected virtual void Awake()
    {
        Debug.Log("enemy director is awake");
        //EnemyBlackboard enemyBlackboard = universalEnemyBlackboard.enemyBlackboard;  
        enemyBlackboard.SetEnemyDirector(this);

        Init(
            (StateId.Disabled, new DisabledDirState(null, this)),
            (StateId.Calm, new CalmState(new CalmBT(enemyBlackboard), this)),
            (StateId.Aggressive, new AggressionState(new AggressionBT(enemyBlackboard), this))
        );
        TransitionState(StateId.Calm); // initial state

        targetMask = LayerMask.NameToLayer("Player");
        collisionSightMask = -1;

        
    }


    protected virtual void OnEnable()
    {
        alive = true;
    }

    protected virtual void OnDisable()
    {
        
    }

    protected virtual void OnDeath()
    {
        if (!alive) return;
        alive = false;
    }

    // When procedural gen is finished, finishes the setup for the blackboard
    /*public void CallInitOnBlackboard()
    {
        Debug.Log("Setting Grid");
        universalEnemyBlackboard.enemyBlackboard.SetGrid(layoutGenerator.Grid, universalEnemyBlackboard.enemyBlackboard.GetRoomSize());
        //navMeshSurface.collectObjects(navMeshSurface.children)
        navMeshSurface.BuildNavMesh();
        universalEnemyBlackboard.enemyBlackboard.enemyFSM.GetComponent<NavMeshAgent>().Warp(universalEnemyBlackboard.enemyBlackboard.enemyFSM.transform.position);
        
        universalEnemyBlackboard.enemyBlackboard.enemyFSM.GetComponent<NavMeshAgent>().enabled = true;
        //navMeshSurface.BuildNavMesh();

        universalEnemyBlackboard.enemyBlackboard.Initialize();
        

        EventBus.Instance.Deregister(CallInitOnBlackboard, EventBus.EventName.ProceduralDone);
    
    }*/
}
