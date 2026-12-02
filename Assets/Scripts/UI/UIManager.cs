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
        if (pauseButton.WasPressedThisFrame())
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

    public void Pause()
    {
        bool isPaused = GameManager.Instance.GetCurrentState() == GameManager.GameState.INGAME;
        Debug.Log($"{((isPaused) ? "P" : "Unp")}ausing");
        GameManager.Instance.PauseGame(isPaused);
        if (isPaused)
        {
            SwitchMenu("Pause");
            ChangeMouseMode(CursorLockMode.None);
            ToggleCameraFollow(false);
        } else
        {
            SwitchMenu("HUD");
            ChangeMouseMode(CursorLockMode.Locked);
            ToggleCameraFollow(true);
        }
    }

    public void ToggleCameraFollow(bool follow)
    {
        Camera.main.GetComponent<CameraController>().followMouse = follow;
    }

    public void ChangeMouseMode(CursorLockMode mode)
    {
        Cursor.lockState = mode;
    }

    void OnApplicationFocus(bool focus)
    {
        if (focus == true && GameManager.Instance.GetCurrentState() == GameManager.GameState.INGAME)
        {
            ChangeMouseMode(CursorLockMode.Locked);
            ToggleCameraFollow(true);
        }
        else
        {
            ChangeMouseMode(CursorLockMode.None);
            ToggleCameraFollow(false);
        }
    }
}
