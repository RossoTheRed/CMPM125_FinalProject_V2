using System;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;
using System.Diagnostics.Metrics;

public class MeterController : MonoBehaviour
{
    public interface IMeterReadable
    {
        float CurrentValue();
        float MaxValue();
    }

    public IMeterReadable meterData;

    public RectTransform meter;

    [SerializeField] float meterMaxSize = 300;

    void Start()
    {
        if (meterData == null)
        {
            Debug.LogWarning("meterData is not set! The script for whatever value you want to read should both impliment *and* assign meterData");
        }
    }

    // Update is called once per frame
    void Update()
    {
        UpdateMeter();
    }

    float GetMeterSize(float curr, float max)
    {
        float sizePercentage = curr/max;

        return(meterMaxSize * sizePercentage);
    }

    void UpdateMeter()
    {
        meter.SetLocalTop(GetMeterSize(meterData.CurrentValue(), meterData.MaxValue()), false);
    }
}
