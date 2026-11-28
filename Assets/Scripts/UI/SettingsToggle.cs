using UnityEngine;
using UnityEngine.UI;

public class SettingsToggle : MonoBehaviour
{
    Toggle toggle;
    [SerializeField] string settingKey;

    void Start()
    {
        toggle = this.GetComponent<Toggle>();
        MatchCurrentSetting();
    }

    public void ChangePlayerSetting()
    {
        SettingsManager.Instance.ChangeSetting(settingKey, (toggle.isOn) ? "1" : "0");
    }

    void MatchCurrentSetting()
    {
        bool currSetting = (SettingsManager.Instance.GetSetting(settingKey) == "1") ? true : false;
        if (toggle.isOn != currSetting)
        {
            toggle.isOn = currSetting;
        }
    }
}
