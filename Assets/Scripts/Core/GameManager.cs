using System;
using UnityEngine;
using System.Text;
using UnityEngine.SceneManagement;

public class GameManager
{
    private static GameManager _instance;
    public static GameManager Instance
    {
        get
        {
            if (_instance == null)
                _instance = new GameManager();
            return _instance;
        }
    }

    public enum GameState
    {
        MAINMENU,
        INGAME,
        PAUSE,
        GAMEOVER
    }

    public GameState currentState {get; private set; } = GameState.MAINMENU;
    public SaveSystem.SaveSlotNumber loadedSlot { get; private set; }

    static string MAIN_GAMEPLAY_SCENE = "LayoutTesting"; // Update later
    static string MAIN_MENU_SCENE = "MainMenu";

    private float pastPlaytime = 0;

    // ChangeGameState
    // Handles changing the game state, sends out signals when doing so through eventbus
    public void ChangeGameState(GameState stateChange)
    {
        // Debug.Log($"Changing state to {stateChange}");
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

    public GameState state;
    public string currentSeed;

    // Note switch this initialization to be based on saved data
    //public OptionsData gameOptionsData = SaveSystem.GetOptions();
    public GameObject player;
    public Vector3 bottomLeftCornerGridPosition = new Vector3(-1, 0, -1);


    // place for any managers
    public LayoutGenerator currentLayoutGenerator; 
    public FacilityManager currentFacilityManager;

    // Quick save, only for new game
    public SaveSystem.SaveSlotNumber quickSave;

    public GameManager()
    {
        
    }
    public void NewGame(SaveSystem.SaveSlotNumber selectedSlot)
    {
        Debug.Log("Starting new game...");
        currentSeed = GenerateRandomString();
        ChangeScene(MAIN_GAMEPLAY_SCENE);
        NewSaveFile(selectedSlot);
        Instance.loadedSlot = selectedSlot;
        //UIManager.Instance.SpecialPause();
        quickSave = selectedSlot;
        EventBus.Instance.Register(QuickSaveGame, EventBus.EventName.ProceduralDone);
    }
    public void QuickSaveGame()
    {
        SaveGame(quickSave);
        Debug.Log("quick save");
        quickSave = SaveSystem.SaveSlotNumber.Auto;
        EventBus.Instance.Deregister(QuickSaveGame, EventBus.EventName.ProceduralDone);
    }

    public void QuitGame()
    {
        //SaveGame(loadedSlot); // Auto save (probably should not save when leaving - chris)
        PauseGame(false);
        ChangeGameState(GameState.MAINMENU);
        ChangeScene(MAIN_MENU_SCENE);
        ChangeMouseMode(CursorLockMode.None);
    }

    public void StartNextDay()
    {
        SaveGame(loadedSlot); // Auto save (probably should not save when leaving - chris)
        GameSaveData data = SaveSystem.LoadData(loadedSlot);
        data.day+=1;
    }

    public static string GenerateRandomString()
    {
        string randomString = "";
        string sampleString = "234567890bcdfghjklmnpqrstvwxzBCDFGHJKLMNPQRSTVWXZ";
        for (int i = 0; i < 6; i++)
        {
            randomString += sampleString[UnityEngine.Random.Range(0, sampleString.Length)];
        }
        return randomString;
    }

    public static int StringToRandomInt(string input)
    {
        byte[] bytes = Encoding.UTF8.GetBytes(input);
        long total = 0;
        foreach (byte b in bytes) total = (total * 256 + b) % int.MaxValue;
        return (int)total;
    }

    /// <summary>
    /// Saves the game on the given slot. If no slot is provided, it defaults to the current slot.
    /// </summary>
    /// <param name="slotNum"></param>
    public void SaveGame(SaveSystem.SaveSlotNumber slotNum)
    {
        Debug.Log($"Saving the game to slot {slotNum}");
        GameObject player = Instance.GetPlayer();
        // GetFacility();

        GameSaveData data = new GameSaveData {
            position = SaveSystem.GetSerializeableVector(player.transform.position),
            rotation = SaveSystem.GetSerializeableVector(player.transform.localEulerAngles),
            hp = player.GetComponent<PlayerStateMachine>().hp.hp,
            currentMaxStamina = player.GetComponent<StaminaController>().CurrentMaxStamina(),
            currentPowerLevel = currentFacilityManager.GetPower(),
            powerGeneratorTransforms = currentFacilityManager.GetGeneratorTransforms(),
            powerGeneratorFunctional = currentFacilityManager.GetGeneratorStatuses(),
            day = currentFacilityManager.GetDay(),
            seed = currentSeed,
            playtime = Instance.pastPlaytime + (int) Time.timeSinceLevelLoad,
            date = System.DateTime.Now.ToString("d"),
        };

        SaveSystem.SaveData(data, $"SaveData_{slotNum}");
    }

    public void SaveGame()
    {
        SaveGame(loadedSlot);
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
        currentSeed = data.seed;

        PlayerController.PlayerDataParams playerData = new PlayerController.PlayerDataParams {
          position = new Vector3(data.position[0], data.position[1], data.position[2]),
          rotation = new Vector3(data.rotation[0], data.rotation[1], data.rotation[2]),
          maxStamina = data.currentMaxStamina,
        };
        PlayerController.QueueLoadFromSave(playerData);

        if (currentFacilityManager != null) 
        {
            currentFacilityManager.loadingFromSave = true;
            currentFacilityManager.GenerateSavedGenerators(data.powerGeneratorTransforms, data.powerGeneratorFunctional);
            currentFacilityManager.SetSavedManagerData(data.day, data.daysOfPositivePower, data.currentPowerLevel);
        }
        else
        {
            EventBus.Instance.Register(SaveEnergyGen, EventBus.EventName.SafeToSave);
        }

        Instance.pastPlaytime = data.playtime;

        Debug.Log($"Loaded {fileName}");
        Instance.loadedSlot = slotNum;
        //UIManager.Instance.SpecialPause();
    }

    private void SaveEnergyGen()
    {
        GameSaveData data = SaveSystem.LoadData(loadedSlot);
        currentFacilityManager.GenerateSavedGenerators(data.powerGeneratorTransforms, data.powerGeneratorFunctional);
        currentFacilityManager.SetSavedManagerData(data.day, data.daysOfPositivePower, data.currentPowerLevel);
        EventBus.Instance.Deregister(SaveEnergyGen, EventBus.EventName.SafeToSave);
    }

    public void PauseGame(bool mode)
    {
        if (mode == true)
        {
            ChangeGameState(GameState.PAUSE);
            Time.timeScale = 0;
        } else
        {
            ChangeGameState(GameState.INGAME);
            Time.timeScale = 1;
        }

        // Time.timeScale = (mode == true) ? 0 : 1;
    }

    public void WinGame()
    {
        ChangeGameState(GameState.GAMEOVER);
        ChangeMouseMode(CursorLockMode.None);
        SaveGame(loadedSlot);
        SceneManager.LoadScene("WinScene");
    }

    public enum LoseType
    {
        PowerLoss,
        PlayerDeath,
    }

    public void LoseGame(LoseType type)
    {
        ChangeGameState(GameState.GAMEOVER);
        ChangeMouseMode(CursorLockMode.None);

        switch(type)
        {
            case (LoseType.PowerLoss):
                SceneManager.LoadScene("PowerLossScene");
                break;

            case (LoseType.PlayerDeath):
                SceneManager.LoadScene("DeathScene");
                break;
        }
    }

    public static void QuitApp()
    {
        Debug.Log("Quiting the game!");
        Application.Quit();
    }

    public static void ChangeMouseMode(CursorLockMode mode)
    {
        Cursor.lockState = mode;
    }

    GameObject GetPlayer() 
    {
        return(GameObject.FindGameObjectWithTag("Player"));
    }

    FacilityManager GetFacility()
    {
        GameObject facility = GameObject.Find("FacilityManager");
        return (facility.GetComponent<FacilityManager>());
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