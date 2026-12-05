using UnityEngine;


// This exists so the buttons can get the current instance of the managers, since they might get destroyed
public class MenuButton : MonoBehaviour
{
    private bool isSleeping = false;

    public void ChangeMenu(string menuKey)
    {
        Debug.Log($"Switching to {menuKey}!");
        UIManager.Instance.SwitchMenu(menuKey);
    }

    public void QuitGame()
    {
        GameManager.Instance.QuitGame();
    }
    public void QuitApp()
    {
        GameManager.QuitApp();
    }

    public void ChangeControlBind() {}

    public void Sleep()
    {
        GameManager.Instance.currentFacilityManager.PassDay();
        GameObject.FindGameObjectWithTag("Player").GetComponent<StaminaController>().Sleep();
    }

    public void CloseConsole()
    {
        UIManager.Instance.SwitchMenu("HUD");
        UIManager.Instance.SpecialPause();
    }

    public void StartNextDay()
    {
        UIManager.Instance.StartNextDay();
    }

    public void Unpause()
    {
        UIManager.Instance.Pause();
    }
}

