using UnityEngine;
using System.Text;
using UnityEngine.SceneManagement;

public class GameManager
{
    private static GameManager _instance;
    public static GameManager Instance {  get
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

    // ChangeGameState
    // Handles changing the game state, sends out signals when doing so through eventbus
    public void ChangeGameState(GameState stateChange)
    {
        //Debug.Log(stateChange);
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
        state = stateChange;
    }

    // ChangeScene
    // Handles switching between scenes (might need scene manager)
    public void ChangeScene(string name)
    {
        SceneManager.LoadScene(name);
    }

    public GameState state;
    public int currentSeed;

    // Note switch this initialization to be based on saved data
    //public OptionsData gameOptionsData = SaveSystem.GetOptions();
    public GameObject player;
    public Vector3 bottomLeftCornerGridPosition = new Vector3(-1, 0, -1);


    // place for any managers


    public GameManager()
    {
        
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


}