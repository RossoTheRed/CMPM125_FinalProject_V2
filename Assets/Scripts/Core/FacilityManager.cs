using UnityEngine;
using UnityEngine.Playables;
using Unity.Mathematics;
using System;
using System.Linq;
using System.Collections.Generic;

public class FacilityManager : MonoBehaviour
{
    private static FacilityManager _instance;

    public static FacilityManager Instance { get { return _instance; } }


    [Header("Facility Power", order = 1)]
    //Power values are in percentages
    [Range(0f, 100f)]
    [SerializeField] private float currentPower;
    public float FacilityEnergy => currentPower;
    [Range(0, 100f)]
    [SerializeField] private float initialPower = 0;
    private const float maxPower = 100;

    [Range(0, 100f)]
    [SerializeField] private float dailyPowerGain;
    [Range(0, 100f)]
    [SerializeField] private float dailyPowerLoss;
    [Range(0, 100f)]
    [SerializeField] private float powerThreshold = 30f;

    [SerializeField] List<PowerGenerator> allGenerators;
    [SerializeField] List<PowerGenerator> functionalGenerators;
    [SerializeField] List<PowerGenerator> brokenGenerators;

    [Header("Days", order = 1)]
    [Min(1)]
    [SerializeField] int currentDay = 1;
    [Min(0)]
    [SerializeField] int daysOfPositivePower = 0;
    [Min(2)]
    [SerializeField] int winningDay = 5;

    [Header("")]
    [Range(-1, 1)]
    public int win = 0;

    private void Awake()
    {
        if (_instance != null && _instance != this)
        {
            Destroy(gameObject);
        }
        else
        {
            _instance = this;
            DontDestroyOnLoad(this);
        }
    }

    private void Start()
    {
        currentPower = initialPower;
    }

    //Helpers to change energy for facility

    public bool AddFacilityPower(float amount)
    {
        if (currentPower >= maxPower) { return(false); }
        currentPower = Mathf.Clamp(currentPower + amount, 0, maxPower);
        return(true);
    }

    public bool RemoveFacilityPower(float amount)
    {
        if (HasPower(amount) == false) { return(false); }
        currentPower = Mathf.Clamp(currentPower - amount, 0, maxPower);
        return(true);
    }

    public bool HasPower(float amount)
    {
        return(currentPower >= amount);
    }

    public float GetPower()
    {
        float powerPercentage = (currentPower / maxPower) * 100; // Should just be currentPower if maxPower is still 100
        return((float) Math.Round(powerPercentage, 2));
    }

    public bool CheckWinState()
    {
        if (daysOfPositivePower >= winningDay)
        {
            win = 1;
            return(true);
        } else
        {
            return(false);
        }
    }

    public bool CheckLoseState()
    {
        if (currentPower <= 0)
        {
            win = -1;
            return(true);
        } else
        {
            return(false);
        }
    }

    public bool RegisterGenerator(PowerGenerator generator)
    {
        if (allGenerators.Contains(generator) == false)
        {
            allGenerators.Add(generator);

            if (generator.IsFunctional())
            {
                functionalGenerators.Add(generator);
            } else
            {
                brokenGenerators.Add(generator);
            }

            return(true);
        } else
        {
            return(false);
        }
    }

    public void RepairGenerator(PowerGenerator generator)
    {
        if (functionalGenerators.Contains(generator) == false)
        {
            functionalGenerators.Add(generator);
            brokenGenerators.Remove(generator);

            CalculateDailyPower();
        }
    }

    public void DestroyGenerator(PowerGenerator generator)
    {
        if (brokenGenerators.Contains(generator) == false)
        {
            brokenGenerators.Add(generator);
            functionalGenerators.Remove(generator);

            CalculateDailyPower();
        }
    }

    public void CalculateDailyPower()
    {
        dailyPowerGain = 0;

        foreach (PowerGenerator generator in functionalGenerators)
        {
            dailyPowerGain += generator.Generate();
        }
    }


    public void PassDay()
    {  
        RemoveFacilityPower(dailyPowerLoss);
        CalculateDailyPower();
        AddFacilityPower(dailyPowerGain);

        currentDay++;
        if (dailyPowerGain > powerThreshold) daysOfPositivePower++; 
        else if (daysOfPositivePower > 0) daysOfPositivePower = 0;

        CheckWinState();
    }

    public int GetDay()
    {
        return(currentDay);
    }
}
