using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class UIManager : MonoBehaviour
{
    // either make this a list or enum maybe? either way acts as like a state
    [SerializeField] private Dictionary<string, GameObject> localMenus;
    public InputAction pauseButton;
    public string currentMenu = "None";
    public string defaultMenu = "None";
    private static UIManager _instance;

    public static UIManager Instance { get { return _instance; } }

    private void Awake()
    {
        // if (_instance != null && _instance != this)
        // {
        //     // handoff before destruction
        //     _instance.RecieveMenus(localMenus, defaultMenu);
            
        //     Destroy(gameObject);
        //     Debug.LogWarning("Multiple UI managers, no!");
        // }
        // else
        // {
        //     _instance = this;
        //     DontDestroyOnLoad(this);
        // }
        // // Dont destroy is not on the outside incase you destroy the gameobject

        _instance = this;
        pauseButton = InputSystem.actions.FindAction("Pause", true);
    }

    void Start()
    {
        if (localMenus.ContainsKey(defaultMenu) == true)
        {
            SwitchMenu(defaultMenu);
        }
    }

    void Update()
    {
        if (pauseButton.WasPressedThisFrame() && currentMenu != "Map" && currentMenu != "Console")
        {
            Pause();
        }
    }

    private void RecieveMenus(Dictionary<string, GameObject> menus, string defaultMenu)
    {
        localMenus.Clear();
        localMenus = menus;
        this.defaultMenu = defaultMenu;
    }

    public string GetCurrentMenu()
    {
        return currentMenu;
    }

    

    public void EnableMenu(string name)
    {
        if (!localMenus.TryGetValue(name, out GameObject menu)) return;
        if (!menu.TryGetComponent(out Canvas canvas)) return;
        menu.SetActive(true);
        canvas.enabled = true;
    }

    public void DisableMenu(string name)
    {
        if (!localMenus.TryGetValue(name, out GameObject menu)) return;
        if (!menu.TryGetComponent(out Canvas canvas)) return;
        canvas.enabled = false;
        menu.SetActive(false);
    }

    public void SwitchMenu(string to)
    {
        // Checks if it exists
        if (!localMenus.ContainsKey(to))
        {
            Debug.Log($"{to} doesn't exist");
            return;
        }

        DisableMenu(currentMenu);
        EnableMenu(to);
        currentMenu = to;
    }

    public void StartNextDay()
    {
        // reloads the menu somewhat
    }

    public void Pause()
    {
        bool isPaused = GameManager.Instance.GetCurrentState() == GameManager.GameState.INGAME;
        Debug.Log($"{((isPaused) ? "P" : "Unp")}ausing");
        GameManager.Instance.PauseGame(isPaused);
        if (isPaused)
        {
            SwitchMenu("Pause");
            GameManager.ChangeMouseMode(CursorLockMode.None);
        } else
        {
            SwitchMenu("HUD");
            GameManager.ChangeMouseMode(CursorLockMode.Locked);
        }
    }

    // It's just Pause(), but it doesn't switch the menu
    public void SpecialPause()
    {
        bool isPaused = GameManager.Instance.GetCurrentState() == GameManager.GameState.INGAME;
        Debug.Log($"{((isPaused) ? "P" : "Unp")}ausing");
        GameManager.Instance.PauseGame(isPaused);
        if (isPaused)
        {
            GameManager.ChangeMouseMode(CursorLockMode.None);
        }
        else
        {
            GameManager.ChangeMouseMode(CursorLockMode.Locked);
        }
    }

    void OnApplicationFocus(bool focus)
    {
        if (focus == true)
        {
            if (GameManager.Instance.GetCurrentState() == GameManager.GameState.INGAME)
            {
                GameManager.ChangeMouseMode(CursorLockMode.Locked);
            }
        }
        else
        {
            if (GameManager.Instance.GetCurrentState() == GameManager.GameState.INGAME)
            {
                GameManager.ChangeMouseMode(CursorLockMode.None);
            }
        }
    }
}
