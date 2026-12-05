using UnityEngine;

public class FacilityConsole : MonoBehaviour
{
    FacilityManager manager;
    UIManager ui;
    HUDManager hud;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        manager = GameManager.Instance.currentFacilityManager;
        ui = UIManager.Instance;
        hud = HUDManager.Instance;
    }

    public void OpenConsole()
    {

        ui.SwitchMenu("Console");
        ui.SpecialPause();
        hud.UpdateMapInfo();
    }

    public void CloseConsole()
    {
        ui.SwitchMenu("HUD");
        ui.SpecialPause();
    }
}
