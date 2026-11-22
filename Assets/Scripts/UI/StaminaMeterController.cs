using System;
using UnityEngine;
using UnityEngine.UI;

public class StaminaMeterController : MonoBehaviour
{
    [SerializeField] StaminaController staminaController;
    [SerializeField] RectTransform mainMeter; 
    [SerializeField] RectTransform maxMeter;

    [SerializeField] float meterMaxSize = 300;

    // Update is called once per frame
    void Update()
    {
        mainMeter.SetLocalTop(GetMeterSize(staminaController.CurrentStamina(), staminaController.BaseMaxStamina()), false);
        maxMeter.SetLocalTop(GetMeterSize(staminaController.CurrentMaxStamina(), staminaController.BaseMaxStamina()), false);
    }

    float GetMeterSize(float curr, float max)
    {
        float sizePercentage = curr/max;

        return(meterMaxSize * sizePercentage);
    }
}
