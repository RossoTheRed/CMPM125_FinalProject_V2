using System.Collections;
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
    public Damage damage {get; private set;}
    public LayerMask targetMask {get; private set;}
    public LayerMask collisionSightMask {get; private set;}
    /*[SerializeField] protected UniversalEnemyBlackboard _universalEnemyBlackboard;
    public virtual UniversalEnemyBlackboard universalEnemyBlackboard => _universalEnemyBlackboard; */
    [SerializeField] protected EnemyBlackboard _enemyBlackboard;
    public virtual EnemyBlackboard enemyBlackboard => _enemyBlackboard;
    [Header("Saved Settings (Replaces base settings)", order = 2)]
    [SerializeField] private GameAISettings gameAISettings;

    [Header("Animation", order = 3)]
    [SerializeField] private Animator _animator;
    public virtual Animator animator => _animator;
    [SerializeField] private float walkAnimScale = 0.7f;
    [SerializeField] private float attackWindupDelay = 0.3f;
    [SerializeField] private Vector3 hitBoxHalfExtents = new Vector3(0.5f, 0.5f, 0.5f);
    [SerializeField] private float hitForwardOffset = 1.0f;

    private static readonly int WalkHash = Animator.StringToHash("walk");
    private static readonly int WalkSpeedHash = Animator.StringToHash("walkspeed");
    private static readonly int AttackHash = Animator.StringToHash("attack");

    private bool _isWalking;
    private bool _hasInitWalkState;

    private float WalkStartSpeed => Mathf.Max(0.15f, maxSpeed * 0.10f);
    private float WalkStopSpeed => Mathf.Max(0.05f, maxSpeed * 0.04f);

    // ATTACK ANIM
    private Coroutine _pendingAttackRoutine;
    public bool _isAttacking {get ; private set;}

    // Enemy Settings
    //[Header("Settings", order = 3)]
    public virtual int maxHealth => gameAISettings.maxHealth; 
    public virtual int maxDamage => gameAISettings.maxDamage; 
    public virtual float maxSpeed => gameAISettings.maxSpeed; 
    public virtual float maxAccel => gameAISettings.maxAccel; 
    public virtual int rotateSpeed => gameAISettings.rotateSpeed; 
    public virtual float stopDist => gameAISettings.stopDist;
    public virtual int sightDist => gameAISettings.sightDist; 
    public virtual float attackDist => gameAISettings.attackDist; 
    public virtual float maxNavDist => gameAISettings.maxNavDist; 
    public virtual float chaseDist => gameAISettings.chaseDist; 
    public virtual float durationOfChase => gameAISettings.durationOfChase; 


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
        damage = new Damage(maxDamage, Damage.Type.KINETIC);
        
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
        CancelAttack();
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

    // --- ACTIONS ---
    public void DoDamage(Hittable targetHP)
    {
        targetHP.Damage(damage);
        Debug.Log($"DAMAGE {targetHP.hp}");
    }

    private readonly Collider[] _hitBuffer = new Collider[16];

    public bool ValidAttackDamage(Transform hitOrigin)
    {
        if (hitOrigin == null) return false;

        int layerMask = 1 << LayerMask.NameToLayer("Player");
        Vector3 center = hitOrigin.position + hitOrigin.forward * hitForwardOffset;
        int hitCount = Physics.OverlapBoxNonAlloc(
            center,
            hitBoxHalfExtents,
            _hitBuffer,
            hitOrigin.rotation,
            layerMask
            //QueryTriggerInteraction.Ignore
        );

        //Debug.Log($"[HitCheck] origin={hitOrigin?.name}, mask={enemyBlackboard?.enemyDirectorFSM?.targetMask.value}, hits={hitCount}");
        for (int i = 0; i < hitCount; i++)
        {
            //Debug.Log($"[HitCheck] hit #{i}: {_hitBuffer[i].name} (root={_hitBuffer[i].transform.root.name})");
        }

        // can ignore this for now
        /*for (int i = 0; i < hitCount; i++)
        {
            Collider col = _hitBuffer[i];
            // Avoid hitting yourself or children of the monster root
            if (col.transform.root == transform.root) continue;
            return true;
        }*/
        return true;
    }

    private void OnDrawGizmos()
    {
        Transform hitOrigin = this.transform;
        if (hitOrigin == null) return;

        Gizmos.matrix = Matrix4x4.TRS(
            hitOrigin.position + hitOrigin.forward * hitForwardOffset,
            hitOrigin.rotation,
            Vector3.one
        );
        Gizmos.color = new Color(1f, 0.2f, 0.2f, 0.35f);
        Gizmos.DrawCube(Vector3.zero, hitBoxHalfExtents * 2f);
        Gizmos.color = Color.red;
        Gizmos.DrawWireCube(Vector3.zero, hitBoxHalfExtents * 2f);
    }

    public Status SetNavTargetPosition(Vector3 newTargetPos)
    {
        //Debug.Log($"Agent Update Pos: {navAgent.updatePosition} | Start Vel: {sourceRB.linearVelocity}");
        Vector3 newPos = Vector3.zero;
        // Checks if we should get a new target position
        navAgent.nextPosition = sourceRB.position;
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
            //Debug.Log("Set Nav Target Pos: Reached");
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
            //Debug.Log($"Linear Velocity Change: {velocityDiff.normalized * maxAccel}");  
            //Debug.Log(sourceRB);   
            //Debug.Log($"maxAccel: {maxAccel} | fixedDeltaTime: {Time.fixedDeltaTime} | step: {maxAccel * Time.fixedDeltaTime}");
            sourceRB.AddForce(velocityDiff.normalized * maxAccel, ForceMode.Force);
        }
        else
        {
            //Debug.Log("Set Nav Target Pos: No Direction");
            Vector3 targetVelocity = Vector3.zero;
            Vector3 velocityDiff = targetVelocity - sourceRB.linearVelocity;   
            sourceRB.AddForce(velocityDiff.normalized * maxAccel, ForceMode.Force);
            //sourceRB.linearVelocity = Vector3.MoveTowards(sourceRB.linearVelocity, Vector3.zero, maxAccel * Time.fixedDeltaTime);
        }
        //Debug.Log("Set Nav Target Pos: Moving");
        navAgent.nextPosition = sourceRB.position;

        // THis will make sure the nav agent is uptodate with the enemy position dont think we need to remake nav mesh
        /*if (NavMesh.SamplePosition(sourceRB.position, out NavMeshHit hit, 3f, NavMesh.AllAreas))
        {
            navAgent.Warp(hit.position);
            //navAgent.enabled = true;
        }*/
        //navAgent.Warp(sourceRB.position);
        //Debug.Log($"Desired: {desiredVelocity} | Current Vel: {sourceRB.linearVelocity} | Kinematic: {sourceRB.isKinematic} | Constraints: {sourceRB.constraints}");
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

    // --- ANIMATIONS ---
    public void UpdateLocomotionAnimation()
    {
        if (_animator == null || !_animator.isActiveAndEnabled || sourceRB == null) return;
        Vector3 horizontalVel = new Vector3(sourceRB.linearVelocity.x, 0f, sourceRB.linearVelocity.z);
        float speed = horizontalVel.magnitude;
        UpdateWalkAnimation(speed);
        //Debug.Log(speed);

        bool nextWalking = _isWalking;
        if (!_isWalking && speed >= WalkStartSpeed)
        {
            nextWalking = true;
        }
        else if (_isWalking && speed <= WalkStopSpeed)
        {
            nextWalking = false;
        }

        if (!_hasInitWalkState || nextWalking != _isWalking)
        {
            _isWalking = nextWalking;
            _hasInitWalkState = true;
            _animator.SetBool(WalkHash, _isWalking);
        }
    }
    public void UpdateWalkAnimation(float speed)
    {
        if (_animator == null || !_animator.isActiveAndEnabled) return;
        // Fixed slower stride (e.g. 0.7f), or scale with velocity around 0.7f:
        float ratio = Mathf.Clamp(speed / Mathf.Max(0.3f, maxSpeed), 0.5f, 1.0f) * walkAnimScale;
        _animator.SetFloat(WalkSpeedHash, _isWalking ? ratio : 0f);
    }

    public void TriggerAttackAnimation()
    {
        if (_animator == null || !_animator.isActiveAndEnabled) return;
        // adjust to match your 'attack' parameter type
        _animator.ResetTrigger(AttackHash);
        _animator.SetTrigger(AttackHash);
    }


    public void RequestAttack()
    {
        // Avoid overlapping windups if already mid-swing, or restart if desired
        if (_isAttacking || _pendingAttackRoutine != null) return;

        _pendingAttackRoutine = StartCoroutine(DelayedAttackRoutine());
        return;
    }

    public void CancelAttack()
    {
        if (_pendingAttackRoutine != null)
        {
            StopCoroutine(_pendingAttackRoutine);
            _pendingAttackRoutine = null;
        }

        _isAttacking = false;
    }

    private IEnumerator DelayedAttackRoutine()
    {
        _isAttacking = true;

        TriggerAttackAnimation();

        if (attackWindupDelay > 0f)
        {
            yield return new WaitForSeconds(attackWindupDelay);
        }

        _pendingAttackRoutine = null;

        // Guard in case the monster was disabled/destroyed/interrupted during the delay
        if (this == null || !isActiveAndEnabled)
        {
            _isAttacking = false;
            yield break;
        }

        bool validAttack = ValidAttackDamage(transform);
        
        if (validAttack) DoDamage(target.GetComponent<PlayerStateMachine>().hp);
        _isAttacking = false;

        
        
    }

}