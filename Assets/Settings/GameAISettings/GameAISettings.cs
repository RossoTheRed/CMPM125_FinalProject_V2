using UnityEngine;

[CreateAssetMenu(fileName = "GameAISettings", menuName = "Scriptable Objects/GameAISettings")]
public class GameAISettings : ScriptableObject
{
    // Prevents there from being multiple, may need to remove, but feel free to mess with where it saves at
    private const string DefaultPresetPath = "Presets/DefaultGameAISettings";
    private static GameAISettings _activePreset;

    public static GameAISettings Active
    {
        get
        {
            if (_activePreset == null)
            {
                _activePreset = Resources.Load<GameAISettings>(DefaultPresetPath);
                if (_activePreset == null)
                {
                    _activePreset = CreateInstance<GameAISettings>();
                }
            }
            return _activePreset;
        }
    }

    public static void SetActivePreset(GameAISettings preset)
    {
        if (preset != null)
        {
            _activePreset = preset;
        }
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void InitDefaultPreset()
    {
        var _ = Active;
    }
    /// <summary>
    /// Data below
    /// </summary>

    [Header("EnemyAI Settings", order = 1)]
    [SerializeField] private int _maxHealth = 10;
    public virtual int maxHealth => _maxHealth; 
    [SerializeField] private int _maxDamage = 25;
    public virtual int maxDamage => _maxDamage; 
    [SerializeField] private float _maxSpeed = 3;
    public virtual float maxSpeed => _maxSpeed; 
    [SerializeField] private float _maxAccel = 6;
    public virtual float maxAccel => _maxAccel; 
    [SerializeField] private int _rotateSpeed = 45;
    public virtual int rotateSpeed => _rotateSpeed; 
    [SerializeField] private float _stopDist = 0.1f;
    public virtual float stopDist => _stopDist;
    [SerializeField] private int _sightDist = 10;
    public virtual int sightDist => _sightDist; 
    [SerializeField] private float _maxNavDist = 2f;
    [SerializeField] private float _attackDist = 0.5f; // distance for confirmed attack (and not predicting)
    public virtual float attackDist => _chaseDist; 
    public virtual float maxNavDist => _maxNavDist; 
    [SerializeField] private float _chaseDist = 2f; // distance for confirmed chase (and not predicting)
    public virtual float chaseDist => _chaseDist; 
    [SerializeField] private float _durationOfChase = 6f; // time until enemy stops chasing if unseen
    public virtual float durationOfChase => _durationOfChase; 


    [Header("EnemyDirectorAI Settings", order = 2)]
    [SerializeField] private float _updateFreqTime = 5f;
    public float updateFreqTime => _updateFreqTime;
    [SerializeField] private float _durationOfAggression = 10f; // duration of aggression (resets when enemy seeing)
    public virtual float durationOfAggression => _durationOfAggression;
    [SerializeField] private float _durationOfCalm = 20f; // duration of calm (just goes straght to aggression if enemy seeing)
    public virtual float durationOfCalm => _durationOfCalm;  
    [SerializeField] private int _aggressionHintsMinStep = 6; // distance room wise from the target
    public int aggressionHintsMinStep => _aggressionHintsMinStep;
    [SerializeField] private int _aggressionHintsMaxStep = 12; // distance room wise from the target
    public int aggressionHintsMaxStep => _aggressionHintsMaxStep;


    [Header("Blackboard Settings", order = 3)]
    [SerializeField] private float _roomTraversalTime = 2f;
    public float roomTraversalTime => _roomTraversalTime;
    [SerializeField] private int _roomTravelReset = 2;
    public int roomTravelReset => _roomTravelReset;
    [SerializeField] private float _roomSpacing = 2f;
    public float roomSpacing => _roomSpacing;
    [SerializeField] private float _roomFreqCheckTime = 2f;
    public float roomFreqCheckTime => _roomFreqCheckTime;
    [SerializeField] private int _roomFreqChecksTilRefresh = 3;
    public int roomFreqChecksTilRefresh => _roomFreqChecksTilRefresh;
    [SerializeField] private int _roomFreqRefreshBufferSize = 5;
    public int roomFreqRefreshBufferSize => _roomFreqRefreshBufferSize;
    [SerializeField] private float _predChaseCheckTime = 2f;
    public float predChaseCheckTime => _predChaseCheckTime;
    [SerializeField] private int _predChaseCacheSize = 5;
    public int predChaseCacheSize => _predChaseCacheSize;
    [SerializeField] private int _minDFSRandStep = 3; // for predicted room / wander
    public int minDFSRandStep => _minDFSRandStep;
    [SerializeField] private int _maxDFSRandStep = 6; // for predicted room / wander
    public int maxDFSRandStep => _maxDFSRandStep;

    // Helper methods
    
}
