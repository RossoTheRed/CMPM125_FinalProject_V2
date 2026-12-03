using System;
using UnityEngine;
using UnityEngine.UI;

public class StaminaMeterController : MonoBehaviour
{
    [SerializeField] StaminaController staminaController;

    [Header("Main Stamina Meter")]
    [SerializeField] RectTransform mainTransform;
    [SerializeField] MeterController mainController;
    MainMeter main;

    [Header("Max Stamina Meter")]
    [SerializeField] RectTransform maxTransform;
    [SerializeField] MeterController maxController;
    MaxMeter max;

    void Start()
    {
        main = new MainMeter { stamina = staminaController };
        mainController.meterData = main;
        mainController.meter = mainTransform;

        max = new MaxMeter { stamina = staminaController };
        maxController.meterData = max;
        maxController.meter = maxTransform;
    }

    abstract class StaminaMeter : MeterController.IMeterReadable
    {
        protected bool isDirty = true;
        public StaminaController stamina;

        public abstract float CurrentValue();

        public abstract float MaxValue();
    }
    class MainMeter : StaminaMeter
    {
        public override float CurrentValue()
        {
            return(stamina.CurrentStamina());
        }

        public override float MaxValue()
        {
            return (stamina.CurrentMaxStamina());
        }
    }

    class MaxMeter : StaminaMeter
    {
        public override float CurrentValue()
        {
            return (stamina.CurrentMaxStamina());
        }

        public override float MaxValue()
        {
            return (stamina.BaseMaxStamina());
        }
    }
}
