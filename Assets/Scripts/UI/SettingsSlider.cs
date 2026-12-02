using UnityEngine;
using UnityEngine.UI;

public class SettingsSlider : MonoBehaviour
{
    Slider slider;
    [SerializeField] string settingKey;

    void Start()
    {
        slider = this.GetComponent<Slider>();
        MatchCurrentSetting();
    }

    public void ChangePlayerSetting()
    {
        SettingsManager.Instance.ChangeSetting(settingKey, slider.value.ToString());
    }

    void MatchCurrentSetting()
    {
        Debug.Log($"{settingKey}: {PlayerPrefs.GetFloat(settingKey)}");
        float currSetting = PlayerPrefs.GetFloat(settingKey);
        if (slider.value != currSetting)
        {
            slider.value = currSetting;
        }
    }
}
