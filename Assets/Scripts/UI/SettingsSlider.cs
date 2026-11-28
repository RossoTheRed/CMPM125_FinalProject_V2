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
        float currSetting = float.Parse(SettingsManager.Instance.GetSetting(settingKey));
        if (slider.value != currSetting)
        {
            slider.value = currSetting;
        }
    }
}
