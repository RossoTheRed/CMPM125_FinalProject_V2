using UnityEngine;
using EnemyBT.BlackboardData;
using UnityEngine.AI;
using Unity.AI.Navigation;
using Unity.VisualScripting;

[CreateAssetMenu(fileName = "EnemyBlackboard", menuName = "Scriptable Objects/EnemyBlackboard")]
//[System.Serializable]
public class EnemyBlackboard : ScriptableObject
{
    // Core components
    private LayoutGenerator layoutGenerator;
    private NavMeshSurface navMeshSurface;
    public EnemyFSM enemyFSM {get ; private set;}
    public EnemyDirectorFSM enemyDirectorFSM {get ; private set;}
    public bool isBlackboardActive {get; private set;} = false;
    // Data Classes
    public PredictedRoom predictedRoom {get ; private set; }
    public LastKnownPosition lastKnownPosition {get ; private set; }
    public RoomFrequency roomFrequency { get; private set; }
    public PredictedChase predictedChase { get; private set; }
    public GridData gridData {get ; private set;}
    public int gridWidth {get; private set;} = 0;
    public int gridHeight {get; private set;} = 0;
    // Settings
    [SerializeField] private float roomTraversalTime = 2f;
    [SerializeField] private int roomTravelReset = 2;
    [SerializeField] private float roomSpacing = 0f;
    [SerializeField] private float roomFreqCheckTime = 2f;
    [SerializeField] private int roomFreqChecksTilRefresh = 3;
    [SerializeField] private int roomFreqRefreshBufferSize = 5;
    [SerializeField] private float predChaseCheckTime = 2f;
    [SerializeField] private int predChaseCacheSize = 5;
    [SerializeField] private int minDFSRandStep = 3;
    [SerializeField] private int maxDFSRandStep = 5;
    // General Info
    public bool _isValidPrediction => predictedRoom.isValidPrediction;
    public bool _isLocationKnown => lastKnownPosition.isLocationKnown;


    /// <summary>
    /// General Setup Process
    /// </summary>
    // Old code, uncomment if this is made into a non-scriptable object again
    public EnemyBlackboard()
    {
        predictedRoom = new PredictedRoom();
        lastKnownPosition = new LastKnownPosition(roomTraversalTime, roomTravelReset);
        Debug.Log(EventBus.Instance.GetHashCode());

        EventBus.Instance.Register(Initialize, EventBus.EventName.ProceduralDone);
    }

    /*public void OnEnable()
    {
        predictedRoom = new PredictedRoom();
        lastKnownPosition = new LastKnownPosition(roomTraversalTime, roomTravelReset);
        Debug.Log(EventBus.Instance.GetHashCode());

        layoutGenerator = Object.FindAnyObjectByType<LayoutGenerator>();
        navMeshSurface = Object.FindAnyObjectByType<NavMeshSurface>();

        EventBus.Instance.Register(Initialize, EventBus.EventName.ProceduralDone);
    }*/


    // Anything involving a coroutine, that waits on map generation, is also here
    public void Initialize()
    {
        layoutGenerator = Object.FindAnyObjectByType<LayoutGenerator>();
        navMeshSurface = Object.FindAnyObjectByType<NavMeshSurface>();
        Debug.Log(layoutGenerator);
        Debug.Log(navMeshSurface);

        gridWidth = layoutGenerator.GridWidth;
        gridHeight = layoutGenerator.GridHeight;
        SetGrid(layoutGenerator.Grid, GetRoomSize());

        // Handle room freq cache setup
        roomFrequency = new RoomFrequency(roomFreqCheckTime, roomFreqChecksTilRefresh, roomFreqRefreshBufferSize, enemyFSM.target, gridWidth, gridHeight, roomSpacing); 
        roomFrequency.Initialize();

        // Handle predict chase cache setup (don't initialize/start please)
        predictedChase = new PredictedChase(gridData.gridArray, gridWidth, gridHeight, roomFrequency, lastKnownPosition, predChaseCheckTime, predChaseCacheSize, enemyFSM.gameObject, enemyFSM.target, roomSpacing);
        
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
        float roomSpace = roomSize;
        if (roomSpace == 0f) roomSpace = roomSpacing;
        gridData = new GridData(grid, roomSpace);
        this.roomSpacing = roomSize;

        navMeshSurface.BuildNavMesh();
        enemyFSM.GetComponent<NavMeshAgent>().Warp(enemyFSM.transform.position);
        enemyFSM.GetComponent<NavMeshAgent>().enabled = true;
        Debug.Log("Setup Grid Complete");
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
    
}
