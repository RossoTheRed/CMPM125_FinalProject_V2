using UnityEngine;


// This exists so the buttons can get the current instance of the managers, since they might get destroyed
public class MenuButton : MonoBehaviour
{
    void Start()
    {

    }

    public void ChangeMenu(string menuKey)
    {
        Debug.Log($"Switching to {menuKey}!");
        UIManager.Instance.SwitchMenu(menuKey);
    }

    public void QuitGame()
    {
        GameManager.Instance.QuitApp();
    }

    public void Unpause()
    {
        GameManager.Instance.ChangeGameState(GameManager.GameState.INGAME);
    }

    public void ChangeControlBind() {}
}
