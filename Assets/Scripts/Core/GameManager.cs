using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    private static GameManager _instance;
    public static GameManager Instance {  get { return _instance; } }

    public enum GameState
    {
        MAINMENU,
        INGAME,
        PAUSE,
        GAMEOVER
    }

    [SerializeField] GameState currentState;
    [SerializeField] SaveSystem.SaveSlotNumber loadedSlot;// { get; private set; }

    // [SerializeField] GameObject player;
    // [SerializeField] FacilityController facilityController;

    string MAIN_GAMEPLAY_SCENE = "MovementTest"; // Update later
    string MAIN_MENU_SCENE = "MainMenu";

    private float pastPlaytime = 0;

    void Awake()
    {
        if (_instance != null && _instance != this)
        {
            Destroy(gameObject);
            Debug.LogWarning("Multiple Game managers, no!");
        }
        else
        {
            _instance = this;
            DontDestroyOnLoad(this);
        }
    }

    void Start()
    {
        
    }

    void Update()
    {
        // if (Time.timeSinceLevelLoad <= 60) Debug.Log((int) Time.timeSinceLevelLoad);
        // Debug.Log(this.pastPlaytime);
    }

    

    // ChangeGameState
    // Handles changing the game state, sends out signals when doing so through eventbus
    public void ChangeGameState(GameState stateChange)
    {
        Debug.Log($"Changing state to {stateChange}");
        switch (stateChange)
        {
            case GameState.MAINMENU:
                EventBus.Instance.DoMainMenu();
                break;
            case GameState.INGAME:
                EventBus.Instance.DoGameStart();
                break;
            case GameState.PAUSE:
                EventBus.Instance.DoGamePause();
                break;
            case GameState.GAMEOVER:
                EventBus.Instance.DoGameOver();
                break;
            default:
                Debug.LogError("Invalid GameState Transition");
                break;
        }
        currentState = stateChange;
    }

    // ChangeScene
    // Handles switching between scenes (might need scene manager)
    public void ChangeScene(string name)
    {
        SceneManager.LoadScene(name);
    }

    public void NewGame(SaveSystem.SaveSlotNumber selectedSlot)
    {
        Debug.Log("Starting new game...");
        ChangeGameState(GameState.INGAME);
        ChangeScene(MAIN_GAMEPLAY_SCENE);
        NewSaveFile(selectedSlot);
        loadedSlot = selectedSlot;
        UIManager.Instance.ChangeMouseMode(CursorLockMode.Locked);
    }

    public void QuitGame()
    {
        SaveGame(loadedSlot);
        ChangeGameState(GameState.MAINMENU);
        ChangeScene(MAIN_MENU_SCENE);
        UIManager.Instance.ChangeMouseMode(CursorLockMode.None);
    }

    public void SaveGame(SaveSystem.SaveSlotNumber slotNum)
    {
        Debug.Log($"Saving the game to slot {slotNum}");
        GameObject player = GetPlayer();
        // GetFacility();

        Debug.Log($"{this.pastPlaytime} | {Time.timeSinceLevelLoad}");

        GameSaveData data = new GameSaveData {
            position = SaveSystem.GetSerializeableVector(player.transform.position),
            rotation = SaveSystem.GetSerializeableVector(player.transform.localEulerAngles),
            currentMaxStamina = player.GetComponent<StaminaController>().CurrentMaxStamina(),
            // currentPowerLevel = facilityController.CurrentPowerLevel(),
            // day = facilityController.CurrentDay(),
            playtime = this.pastPlaytime + (int) Time.timeSinceLevelLoad,
            date = System.DateTime.Now.ToString("d"),
        };

        SaveSystem.SaveData(data, $"SaveData_{slotNum}");
    }

    public void NewSaveFile(SaveSystem.SaveSlotNumber slotNum)
    {
        GameSaveData data = new GameSaveData
        {
            position = SaveSystem.GetSerializeableVector(Vector3.zero),
            rotation = SaveSystem.GetSerializeableVector(Vector3.zero),
            currentMaxStamina = 1,
            // currentPowerLevel = facilityController.CurrentPowerLevel(),
            // day = facilityController.CurrentDay(),
            playtime = 0,
            date = System.DateTime.Today.ToString("d"),
        };

        SaveSystem.SaveData(data, $"SaveData_{slotNum}");
    }

    public void LoadGame(SaveSystem.SaveSlotNumber slotNum)
    {
        string fileName = $"SaveData_{slotNum}";
        GameSaveData data = SaveSystem.LoadData(fileName);
        if (data == null)
        {
            Debug.LogError($"Couldn't load \"{fileName}\"");
            return;
        }

        ChangeScene(MAIN_GAMEPLAY_SCENE);
        Debug.Log($"Loading {fileName}...");


        PlayerController.PlayerDataParams playerData = new PlayerController.PlayerDataParams {
          position = new Vector3(data.position[0], data.position[1], data.position[2]),
          rotation = new Vector3(data.rotation[0], data.rotation[1], data.rotation[2]),
          maxStamina = data.currentMaxStamina,
        };
        PlayerController.QueueLoadFromSave(playerData);

        // facilityController = GetFacility();
        // facilityController.SetPowerLevel(data.currentPowerLevel); // For when this or an equivalent exists
        // facilityController.SetDay(data.day); // For when this or an equivalent exists

        this.pastPlaytime = data.playtime;

        Debug.Log($"Loaded {fileName}");
        loadedSlot = slotNum;
        ChangeGameState(GameState.INGAME);
        UIManager.Instance.ChangeMouseMode(CursorLockMode.Locked);
    }

    public static void PauseGame(bool mode)
    {
        if (mode == true)
        {
            Instance.ChangeGameState(GameState.PAUSE);
            Time.timeScale = 0;
        } else
        {
            Instance.ChangeGameState(GameState.INGAME);
            Time.timeScale = 1;
        }

        // Time.timeScale = (mode == true) ? 0 : 1;
    }

    public void QuitApp()
    {
        Debug.Log("Quiting the game!");
        Application.Quit();
    }

    GameObject GetPlayer() 
    {
        return(GameObject.FindGameObjectWithTag("Player"));
    }

    FacilityController GetFacility()
    {
        GameObject facility = GameObject.Find("FacilityController");
        return (facility.GetComponent<FacilityController>());
    }

    public GameState GetCurrentState()
    {
        return (currentState);
    }

    public float CurrentPlayTimeRaw()
    {
        return(pastPlaytime);
    }

    public string CurrentPlayTimeFormatted()
    {
        System.TimeSpan timeSpan = System.TimeSpan.FromSeconds(pastPlaytime);
        return (timeSpan.ToString("00:00:00"));
    }
}