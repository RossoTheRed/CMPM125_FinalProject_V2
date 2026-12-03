using System.Collections.Generic;
using System.IO;
using EnemyBT.Actions;
using EnemyBT.Tree;
using EnemyStates;
using NavigationSolver;
using UnityEngine;
using UnityEngine.AI;

public class EnemyFSM : StateMachine
{
    [Header("References", order = 1)]
    [SerializeField] protected GameObject _target;
    public virtual GameObject target => _target; 
    [SerializeField] protected NavMeshAgent _navAgent;
    public virtual NavMeshAgent navAgent => _navAgent;  
    public bool hasNavPath {get; private set;} = false;
    public NavMeshPath path {get; private set;} = null;
    public Rigidbody sourceRB {get; private set;}
    public Hittable hp {get ; private set;}
    public LayerMask targetMask {get; private set;}
    public LayerMask collisionSightMask {get; private set;}
    /*[SerializeField] protected UniversalEnemyBlackboard _universalEnemyBlackboard;
    public virtual UniversalEnemyBlackboard universalEnemyBlackboard => _universalEnemyBlackboard; */
    [SerializeField] protected EnemyBlackboard _enemyBlackboard;
    public virtual EnemyBlackboard enemyBlackboard => _enemyBlackboard;

    // Enemy Settings
    [Header("Settings", order = 2)]
    [SerializeField] protected int _maxHealth = 10;
    public virtual int maxHealth => _maxHealth; 

    [SerializeField] protected float _maxSpeed = 10;
    public virtual float maxSpeed => _maxSpeed; 
    [SerializeField] protected float _maxAccel = 10;
    public virtual float maxAccel => _maxAccel; 
    [SerializeField] protected int _rotateSpeed = 1;
    public virtual int rotateSpeed => _rotateSpeed; 
    [SerializeField] protected float _stopDist = 0.1f;
    public virtual float stopDist => _stopDist;
    [SerializeField] protected int _sightDist = 10;
    public virtual int sightDist => _sightDist; 
    [SerializeField] protected float _maxNavDist = 2f;
    public virtual float maxNavDist => _maxNavDist; 
    [SerializeField] protected float _chaseDist = 2f; // distance for confirmed chase (and not predicting)
    public virtual float chaseDist => _chaseDist; 
    [SerializeField] protected float _durationOfChase = 5f; // time until enemy stops chasing if unseen
    public virtual float durationOfChase => _durationOfChase; 


    // Enemy Tracking Variables
    private Vector3 navTargetPosition;
    private float maxRepathDist = 0.25f;
    private bool hasSetDestination;
    
    

    // Required for state machine initialization
    public enum StateId { Disabled, Patrol, Chase }
    public bool alive {get ; private set;} = true;

    // Awake
    // Sets up the states with proper connections to possible states
     protected virtual void Awake()
    {
        //EnemyBlackboard enemyBlackboard = universalEnemyBlackboard.enemyBlackboard;
        // prevents rush condition
        enemyBlackboard.SetEnemyFSM(this);

        Init(
            (StateId.Disabled, new DisabledState(null, this)),
            (StateId.Patrol, new PatrolState(new PatrolBT(enemyBlackboard), this)),
            (StateId.Chase, new ChaseState(new ChaseBT(enemyBlackboard), this))
        );
        TransitionState(StateId.Patrol); // initial state

        sourceRB = GetComponent<Rigidbody>();
        hp = new Hittable(maxHealth, Hittable.Team.ENEMY, this.gameObject);
        targetMask = LayerMask.NameToLayer("Player");
        collisionSightMask = -1;

        hp.OnDeath += OnDeath;

        // set variables for nav agent
        navAgent.angularSpeed = rotateSpeed;
        navAgent.speed = maxSpeed;
        navAgent.acceleration = maxAccel;
        navAgent.stoppingDistance = stopDist;
        navAgent.updatePosition = false;
        navAgent.updateRotation = false;
    }


    protected virtual void OnEnable()
    {
        if (hp != null) 
        {
            hp.SetCurrentHP(maxHealth); 
            hp.OnDeath += OnDeath;
        }
        alive = true;
    }

    protected virtual void OnDisable()
    {
        if (hp != null)
        {
            hp.OnDeath -= OnDeath;
        }
    }

    protected virtual void OnDeath()
    {
        if (!alive) return;
        alive = false;
    }

    protected void ResetValidPath()
    {
        if (path.status == NavMeshPathStatus.PathComplete && hasNavPath != false)
        {
            hasNavPath = false;
        }
    }

    /*public Vector2Int GetCurrentRoom()
    {
        EnemyBlackboard enemyBlackboard = universalEnemyBlackboard.enemyBlackboard;
        Vector2 position = new Vector2(transform.position.x, transform.position.z);
        Vector2Int gridPos = new Vector2Int((int)(position.x / enemyBlackboard.GetRoomSize()), (int) (position.y / enemyBlackboard.GetRoomSize()));
        
        return gridPos;
    }*/

    public Vector2Int GetCurrentRoom()
    {
        //EnemyBlackboard enemyBlackboard = universalEnemyBlackboard.enemyBlackboard;
        float roomSize = enemyBlackboard.GetRoomSize();
        
        // Assuming your grid origin is stored as a Vector2 or Vector3 (X and Z)
        Vector3 origin = GameManager.Instance.bottomLeftCornerGridPosition;
        
        return GridSolver.PositionToGrid(transform.position, origin, roomSize);
    }

    public Status SetNavTargetPosition(Vector3 newTargetPos)
    {
        Debug.Log($"Agent Update Pos: {navAgent.updatePosition} | Start Vel: {sourceRB.linearVelocity}");
        Vector3 newPos = Vector3.zero;
        // Checks if we should get a new target position
        if (!hasSetDestination)
        {
            if (GeneralActions.FindValidPosition(enemyBlackboard, newTargetPos, out newPos, out NavMeshPath navPath))
            {
                navAgent.SetDestination(newPos);
                this.path = navPath;
                hasSetDestination = true;
                navTargetPosition = newPos;
            }
            else 
            {
                return Status.BH_FAILURE;
            }
        }
        else
        {
            if (Vector3.Distance(navTargetPosition, newTargetPos) > maxRepathDist)
            {
                if (GeneralActions.FindValidPosition(enemyBlackboard, newTargetPos, out newPos, out NavMeshPath navPath))
                {
                    navAgent.SetDestination(newPos);
                    this.path = navPath;
                    hasSetDestination = true;
                    navTargetPosition = newPos;
                }
                else return Status.BH_FAILURE;
            }
        }

        navAgent.nextPosition = sourceRB.position;

        // check if we are there yet, incase we want to remove current target position
        if (!navAgent.pathPending && navAgent.remainingDistance <= navAgent.stoppingDistance)
        {
            Debug.Log("Set Nav Target Pos: Reached");
            DisableNavAgent();
            return Status.BH_SUCCESS;
        }

        // if everything passes, we need to go to the location
        //sourceRB.WakeUp();
        Vector3 desiredVelocity = navAgent.desiredVelocity;

        if (desiredVelocity.sqrMagnitude > 0.01f)
        {
            // might move this to acceleration - chris
            Vector3 targetVelocity = desiredVelocity;
            Vector3 velocityDiff = targetVelocity - sourceRB.linearVelocity;
            Debug.Log($"Linear Velocity Change: {velocityDiff.normalized * maxAccel}");  
            Debug.Log(sourceRB);   
            Debug.Log($"maxAccel: {maxAccel} | fixedDeltaTime: {Time.fixedDeltaTime} | step: {maxAccel * Time.fixedDeltaTime}");
            sourceRB.AddForce(velocityDiff.normalized * maxAccel, ForceMode.Force);
        }
        else
        {
            Debug.Log("Set Nav Target Pos: No Direction");
            Vector3 targetVelocity = Vector3.zero;
            Vector3 velocityDiff = targetVelocity - sourceRB.linearVelocity;   
            sourceRB.AddForce(velocityDiff.normalized * maxAccel, ForceMode.Force);
            //sourceRB.linearVelocity = Vector3.MoveTowards(sourceRB.linearVelocity, Vector3.zero, maxAccel * Time.fixedDeltaTime);
        }
        Debug.Log("Set Nav Target Pos: Moving");
        navAgent.nextPosition = sourceRB.position;
        Debug.Log($"Desired: {desiredVelocity} | Current Vel: {sourceRB.linearVelocity} | Kinematic: {sourceRB.isKinematic} | Constraints: {sourceRB.constraints}");
        // This could be potential for bug, since right now its succcess
        return Status.BH_SUCCESS; 
        

    }

    public Vector3 GetNavTargetPosition()
    {
        return navTargetPosition;
    }
    public void EnableNavAgent()
    {
        //navAgent.updatePosition = true;
    }

    public void DisableNavAgent()
    {
        hasSetDestination = false;
        //navAgent.updatePosition = false;
    }
}