using UnityEngine;
using EnemyBT.BlackboardData;
using UnityEngine.AI;
using Unity.AI.Navigation;
using NavigationSolver;


public class EnemyBlackboard : MonoBehaviour
{
    // Core components
    private LayoutGenerator layoutGenerator;
    private NavMeshSurface navMeshSurface;
    public EnemyFSM enemyFSM {get ; private set;}
    public EnemyDirectorFSM enemyDirectorFSM {get ; private set;}
    public bool isBlackboardActive {get; private set;} = false;
    public bool isBlackboardEnabled {get; private set; } = false;
    // Data Classes
    public PredictedRoom predictedRoom {get ; private set; }
    public LastKnownPosition lastKnownPosition {get ; private set; }
    public RoomFrequency roomFrequency { get; private set; }
    public PredictedChase predictedChase { get; private set; }
    public GridData gridData {get ; private set;}
    public int gridWidth {get; private set;} = 0;
    public int gridHeight {get; private set;} = 0;
    [SerializeField] GameAISettings gameAISettings;
    // Settings
    private float roomTraversalTime => gameAISettings.roomTraversalTime;
    private int roomTravelReset => gameAISettings.roomTravelReset;
    private float roomSpacing => gameAISettings.roomSpacing;
    private float roomFreqCheckTime => gameAISettings.roomFreqCheckTime;
    private int roomFreqChecksTilRefresh => gameAISettings.roomFreqChecksTilRefresh;
    private int roomFreqRefreshBufferSize => gameAISettings.roomFreqRefreshBufferSize;
    private float predChaseCheckTime => gameAISettings.predChaseCheckTime;
    private int predChaseCacheSize => gameAISettings.predChaseCacheSize;
    private int minDFSRandStep => gameAISettings.minDFSRandStep;
    private int maxDFSRandStep => gameAISettings.maxDFSRandStep;
    // General Info
    public bool _isValidPrediction => predictedRoom != null && predictedRoom.isValidPrediction;
    public bool _isLocationKnown => lastKnownPosition != null && lastKnownPosition.isLocationKnown;

    /// <summary>
    /// General Setup Process
    /// </summary>
    private void OnEnable()
    {
        isBlackboardEnabled = true;
        enemyFSM = null;
        enemyDirectorFSM = null;
        layoutGenerator = null;
        navMeshSurface = null;
        gridData = null;
        roomFrequency = null;
        predictedChase = null;

        predictedRoom = new PredictedRoom();
        //_isValidPrediction = () => predictedRoom != null && predictedRoom.isValidPrediction;

        lastKnownPosition = new LastKnownPosition(roomTraversalTime, roomTravelReset);
        //_isLocationKnown = () => lastKnownPosition != null && lastKnownPosition.isLocationKnown;

        EventBus.Instance.Register(Initialize, EventBus.EventName.ProceduralDone);
    }

    private void OnDisable()
    {
        isBlackboardEnabled = false;
        if (EventBus.Instance != null)
        {
            EventBus.Instance.Deregister(Initialize, EventBus.EventName.ProceduralDone);
        }

        isBlackboardActive = false;
        enemyFSM = null;
        enemyDirectorFSM = null;
        layoutGenerator = null;
        navMeshSurface = null;
    }


    // Anything involving a coroutine, that waits on map generation, is also here
    public void Initialize()
    {
        layoutGenerator = UnityEngine.Object.FindAnyObjectByType<LayoutGenerator>();
        navMeshSurface = UnityEngine.Object.FindAnyObjectByType<NavMeshSurface>();
        Debug.Log(layoutGenerator);
        Debug.Log(navMeshSurface);

        gridWidth = layoutGenerator.GridWidth;
        gridHeight = layoutGenerator.GridHeight;
        SetGrid(layoutGenerator.Grid, GetRoomSize());

        // Handle room freq cache setup
        roomFrequency = new RoomFrequency(roomFreqCheckTime, roomFreqChecksTilRefresh, roomFreqRefreshBufferSize, enemyFSM.target, gridWidth, gridHeight, roomSpacing); 
        roomFrequency.Initialize();

        // Handle predict chase cache setup (don't initialize/start please)
        predictedChase = new PredictedChase(gridData.gridArray, gridWidth, gridHeight, this, predChaseCheckTime, predChaseCacheSize, enemyFSM.gameObject, enemyFSM.target, roomSpacing);
        
        // Set the enemy randomly somewhere
        //Vector3 newPos = GridSolver.GridToPosition(new Vector2Int(Random.Range(0, gridWidth), Random.Range(0, gridHeight)), GameManager.Instance.bottomLeftCornerGridPosition, GetRoomSize());
        //newPos.y+=1f;
        //enemyFSM.gameObject.transform.position = newPos;
        Vector3 newPos = Vector3.zero;
        newPos = GridSolver.GridToPosition(layoutGenerator.importantRooms[0].position, GameManager.Instance.bottomLeftCornerGridPosition, GetRoomSize());
        
        int countTries = 10;
        while (countTries >0) {
        navMeshSurface.BuildNavMesh();
        SetRandomEnemyPosition();
        countTries-=1;
        if (enemyFSM.navAgent.isOnNavMesh) countTries = 0;
        }

        EventBus.Instance.Deregister(Initialize, EventBus.EventName.ProceduralDone);
    }

    public void SetEnemyFSM(EnemyFSM _FSM)
    {
        if (enemyFSM) return;
        enemyFSM = _FSM;
        if (enemyDirectorFSM) {
            Debug.Log("Enemy Blackboard Complete");
            isBlackboardActive = true;
        }
    }

    public void SetEnemyDirector(EnemyDirectorFSM _FSM)
    {
        if (enemyDirectorFSM) return;
        enemyDirectorFSM = _FSM;
        if (enemyFSM) {
            Debug.Log("Enemy Blackboard Complete");
            isBlackboardActive = true;
        }
    }
    
    private void SetGrid(GridCell[,] grid, float roomSize = 0f)
    {
        float resolvedRoomSize = roomSize > 0f ? roomSize : roomSpacing;
        gridData = new GridData(grid, resolvedRoomSize);

        if (navMeshSurface != null)
            navMeshSurface.BuildNavMesh();

        if (enemyFSM != null && enemyFSM.TryGetComponent<NavMeshAgent>(out var agent))
        {
            agent.Warp(enemyFSM.transform.position);
            agent.enabled = true;
        }
    }

    /// <summary>
    /// Data Send
    /// </summary>
    public void SetLastKnownPosition(Vector3 foundPosition, Vector2Int foundGridPosition, Vector3 velocity)
    {
        lastKnownPosition.SendKnownData(foundPosition, foundGridPosition, velocity);
    }
    public void SetPredictedRoom(Vector3 position, Vector2Int gridPosition)
    {
        predictedRoom.isValidPrediction = true;
        predictedRoom.predictedRoomPosition = position;
        predictedRoom.predictedRoomGridPosition = gridPosition;

    }
    public void InvalidatePredictedRoom()
    {
        predictedRoom.isValidPrediction = false;
        predictedRoom.predictedRoomPosition = Vector3.zero;
        predictedRoom.predictedRoomGridPosition = Vector2Int.zero;

    }

    /// <summary>
    /// Data Request
    /// </summary>
    public Vector3 GetLastKnownPosition()
    {
        return lastKnownPosition.lastRoomPosition;
    }
    public Vector2Int GetLastKnownGridLocation()
    {
        return lastKnownPosition.lastRoomGridPosition;
    }
    
    public Vector3 GetPredictedRoomPosition()
    {
        return predictedRoom.predictedRoomPosition;
    }
    public Vector2Int GetPredictedRoomGridPosition()
    {
        return predictedRoom.predictedRoomGridPosition;
    }
    public float GetRoomSize()
    {
        return roomSpacing;
    }
    public int GetMinDFSRandStep()
    {
        return minDFSRandStep;
    }
    public int GetMaxDFSRandStep()
    {
        return maxDFSRandStep;
    }
    

    /// 
    public void SetRandomEnemyPosition()
    {
        Vector3 newPos = Vector3.zero;
        newPos = GridSolver.GridToPosition(layoutGenerator.importantRooms[Random.Range(0, layoutGenerator.importantRooms.Count)].position, GameManager.Instance.bottomLeftCornerGridPosition, GetRoomSize());
        if (NavMesh.SamplePosition(newPos, out NavMeshHit hit, 3f, NavMesh.AllAreas))
        {
            //enemyFSM.navAgent.enabled = true;
            enemyFSM.navAgent.Warp(hit.position);
            enemyFSM.navAgent.SetDestination(newPos);
            enemyFSM.navAgent.enabled = true;
            enemyFSM.gameObject.transform.position = hit.position;
            enemyFSM.gameObject.transform.SetPositionAndRotation(hit.position, enemyFSM.gameObject.transform.rotation);
        }
        else
        {
            enemyFSM.gameObject.transform.position = newPos;
            enemyFSM.gameObject.transform.SetPositionAndRotation(newPos, enemyFSM.gameObject.transform.rotation);
        }
    }
}
