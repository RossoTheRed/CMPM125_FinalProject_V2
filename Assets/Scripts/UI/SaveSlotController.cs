using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.Events;

public class SaveSlotController : MonoBehaviour
{
    [SerializeField] SaveSystem.SaveSlotNumber slotNumber;

    [SerializeField] TMP_Text label;
    [SerializeField] TMP_Text description;
    [SerializeField] Button loadButton;
    [SerializeField] TMP_Text loadLabel;
    [SerializeField] Button deleteButton;
    [SerializeField] TMP_Text deleteLabel;

    void OnEnable()
    {
        UpdateButton();
    }

    void Test()
    {
        
    }

    public void UpdateButton()
    {

        label.text = $"Slot {slotNumber}";
        if (SaveSystem.CheckSlotEmpty(SaveSystem.MakeFileName(slotNumber)))
        {
            description.text = "No data";
            ToggleButtons(false);
        } else
        {
            GameSaveData saveData = SaveSystem.LoadData(slotNumber);
            // label.text = $"Day {saveData.day}";
            System.TimeSpan playtime = System.TimeSpan.FromSeconds(saveData.playtime);
            description.text = $"Day: {saveData.day}\nDate: {saveData.date}\nPlaytime: {playtime.ToString(@"h\:mm\:ss")}";
            ToggleButtons(true);
        }
    }

    void ToggleButtons(bool mode)
    {
        deleteLabel.color = new Color(deleteLabel.color.r, deleteLabel.color.g, deleteLabel.color.b, (mode == true) ? 1f : 0.25f);
        deleteButton.interactable = mode;

        loadButton.onClick.RemoveAllListeners();
        if (mode == true)
        {
            loadButton.onClick.AddListener(this.LoadGame);
            loadLabel.text = "Load Game";
        } else
        {
            loadButton.onClick.AddListener(this.NewGame);
            loadLabel.text = "New Game";
        }

    }

    public void LoadGame()
    {
        GameManager.Instance.LoadGame(slotNumber);
    }

    public void NewGame()
    {
        GameManager.Instance.NewGame(slotNumber);
    }

    public void DeleteSaveData()
    {
        SaveSystem.DeleteData(SaveSystem.MakeFileName(slotNumber));
        UpdateButton();
    }
}
