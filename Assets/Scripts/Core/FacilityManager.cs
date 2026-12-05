using UnityEngine;
using System;
using System.Linq;
using System.Collections.Generic;
using UnityEngine.UI;

using Random = UnityEngine.Random;
using System.Collections;
using Unity.Mathematics;

public class FacilityManager : MonoBehaviour
{
    //private static FacilityManager _instance;

    //public static FacilityManager Instance { get { return _instance; } }
    private System.Random facilityRandom;


    [Header("Facility Power", order = 1)]
    //Power values are in percentages
    [Range(0f, 100f)]
    [SerializeField] private float currentPower;
    public float FacilityEnergy => currentPower;
    [Range(0, 100f)]
    [SerializeField] private float initialPower = 0;
    public const float maxPower = 100;

    [Range(0, 100f)]
    [SerializeField] private float dailyPowerGain;
    [Range(0, 100f)]
    [SerializeField] private float dailyPowerLoss;
    [Range(0, 100f)]
    [SerializeField] private float powerThreshold = 30f;

    public  List<PowerGenerator> allGenerators;
    public  List<PowerGenerator> functionalGenerators;
    public  List<PowerGenerator> brokenGenerators;

    [Header("Generator Generation", order = 1)]
    [SerializeField] GameObject generatorPrefab;
    [SerializeField] int maxGenerators = 6;

    [Header("Days", order = 1)]
    [Min(1)]
    [SerializeField] int currentDay = 1;
    [Min(0)]
    [SerializeField] int daysOfPositivePower = 0;
    [Min(2)]
    public int winningDay = 5;
    [SerializeField] private Image fadeImage;
    [SerializeField] private float fadeDuration = 1f;
    private bool isSleeping = false;
    [SerializeField] private StaminaController playerStamina;
    [SerializeField] private EnemyBlackboard enemyBlackboard;

    [Header("")]
    [Range(-1, 1)]
    public int winState = 0;
    public bool loadingFromSave = false;

    private void Awake()
    {
        /*if (_instance != null && _instance != this)
        {
            Destroy(gameObject);
        }
        else
        {
            _instance = this;
        }*/
        GameManager.Instance.currentFacilityManager = this;
    }
    public void OnDisable()
    {
        GameManager.Instance.currentFacilityManager = null;
    }

    private void Start()
    {
        string currSeed = null;
        if (GameManager.Instance.loadedSlot != SaveSystem.SaveSlotNumber.Auto && SaveSystem.LoadData(GameManager.Instance.loadedSlot).seed != null)
        {
            currSeed = SaveSystem.LoadData(GameManager.Instance.loadedSlot).seed; 
        }
        else if (GameManager.Instance.currentSeed != null)
        {
            currSeed = GameManager.Instance.currentSeed;
        }
        else
        {
            currSeed = GameManager.GenerateRandomString();
        }
        facilityRandom = new System.Random(GameManager.StringToRandomInt(currSeed));

        if (loadingFromSave == false)
        {
            currentPower = initialPower;
            GenerateGenerators();
        }

        EventBus.Instance.DoSafeToSave();
    }

    //Helpers to change energy for facility

    public void GenerateGenerators()
    {
        GameObject[] rooms = GameObject.FindGameObjectsWithTag("RoomMiddle");

        List<GameObject> generators = new List<GameObject>(rooms.Length);
        // int[] rotations = {0, 90, 180, 270};

        foreach (GameObject room in rooms)
        {
            GameObject generator = GameObject.Instantiate(generatorPrefab, room.transform);
            PowerGenerator powGen = generator.GetComponentInChildren<PowerGenerator>();
            powGen.SetManager(this);
            // generator.transform.Rotate(new Vector3(0, rotations[Random.Range(0,4)], 0));
            generators.Add(generator);
            RegisterGenerator(powGen);

        }

        while (generators.Count() > maxGenerators)
        {
            int index = (int)RandomRange(generators.Count());
            GameObject sacrifice = generators[index];
            generators.RemoveAt(index);
            UnregisterGenerator(sacrifice.GetComponentInChildren<PowerGenerator>());
            GameObject.Destroy(sacrifice);
        }
    }

    public void GenerateSavedGenerators(List<float[]> genPos, List<bool> genStatus)
    {
        // int[] rotations = {0, 90, 180, 270};
        foreach (PowerGenerator gen in allGenerators)
        {
            UnregisterGenerator(gen.GetComponent<PowerGenerator>());
            gen.Destroy();
        }
        // functionalGenerators.Clear();
        // brokenGenerators.Clear();
        // allGenerators.Clear();
        for (int i = 0; i < genPos.Count; i++)
        {
            GameObject generator = GameObject.Instantiate(generatorPrefab);
            Vector3 genPosVector = new Vector3(genPos[i][0], genPos[i][1], genPos[i][2]);
            generator.transform.position = genPosVector;
            generator.transform.eulerAngles = new Vector3(0, 90, 0);
            PowerGenerator powGen = generator.GetComponentInChildren<PowerGenerator>();
            powGen.SetManager(this);
            allGenerators.Add(powGen);

            if (genStatus[i])
            {
                powGen.EnableGen();
                functionalGenerators.Add(powGen);
            }
            else
            {
                powGen.DisableGen();
                brokenGenerators.Add(powGen);
            }
        }
    }

    public void SetSavedManagerData(int day, int daysOfPos, float powerLevel)
    {
        currentDay = day;
        daysOfPositivePower = daysOfPos;
        currentPower = powerLevel;
    }

    public bool AddFacilityPower(float amount)
    {
        if (currentPower >= maxPower) { return(false); }
        currentPower = Mathf.Clamp(currentPower + amount, 0, maxPower);
        return(true);
    }

    public bool RemoveFacilityPower(float amount)
    {
        // if (HasPower(amount) == false) { return(false); }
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

    public float GetPowerGain()
    {
        float powerPercentage = (dailyPowerGain / maxPower) * 100;
        return ((float)Math.Round(powerPercentage, 2));
    }

    public float GetPowerLoss()
    {
        float powerPercentage = (dailyPowerLoss / maxPower) * 100;
        return ((float)Math.Round(powerPercentage, 2));
    }

    public bool CheckWinState()
    {
        if (daysOfPositivePower >= winningDay)
        {
            winState = 1;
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
            winState = -1;
            return(true);
        } else
        {
            return(false);
        }
    }

    void CheckState() 
    {
        if (CheckWinState() == true) 
        {
            GameManager.Instance.WinGame();
        } else if (CheckLoseState() == true)
        {
            GameManager.Instance.LoseGame(GameManager.LoseType.PowerLoss);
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

    public bool UnregisterGenerator(PowerGenerator generator)
    {
        if (allGenerators.Contains(generator))
        {
            allGenerators.Remove(generator);
            
            if (functionalGenerators.Contains(generator))
            {
                functionalGenerators.Remove(generator);
            }

            if (brokenGenerators.Contains(generator))
            {
                brokenGenerators.Remove(generator);
            }

            return (true);
        }
        else
        {
            return (false);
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

    public void DoDailyPowerCycle() 
    {
        RemoveFacilityPower(dailyPowerLoss);

        CalculateDailyPower();
        AddFacilityPower(dailyPowerGain);
    }


    public void PassDay()
    {
        if (!isSleeping)
        {
            StartCoroutine(SleepRoutine());
        }
    }

    private IEnumerator SleepRoutine()
    {
        isSleeping = true;

        yield return StartCoroutine(Fade(0f, 1f));

        DoDailyPowerCycle();
        playerStamina.ResetStamina();

        currentDay++;
        if (dailyPowerGain > powerThreshold) daysOfPositivePower++;
        else if (daysOfPositivePower > 0) daysOfPositivePower = 0;

        CheckState();

        HUDManager.Instance.UpdateMapInfo();

        enemyBlackboard.SetRandomEnemyPosition();

        GameManager.Instance.SaveGame();

        yield return new WaitForSecondsRealtime(1f);
        yield return StartCoroutine(Fade(1f, 0f));
        isSleeping = false;
    }

    private IEnumerator Fade(float startAlpha, float endAlpha)
    {
        float elapsed = 0f;

        Color color = fadeImage.color;
        color.a = startAlpha;
        fadeImage.color = color;

        fadeImage.raycastTarget = true;

        while (elapsed < fadeDuration)
        {
            elapsed += Time.unscaledDeltaTime;

            color.a = Mathf.Lerp(startAlpha, endAlpha, elapsed / fadeDuration);
            fadeImage.color = color;

            yield return null;
        }

        color.a = endAlpha;
        fadeImage.color = color;

        fadeImage.raycastTarget = endAlpha > 0f;
    }



    public int GetDay()
    {
        return(currentDay);
    }

    public List<float[]> GetGeneratorTransforms()
    {
        List<float[]> genTransforms = new List<float[]>();
        foreach (PowerGenerator gen in allGenerators)
        {
            genTransforms.Add(SaveSystem.GetSerializeableVector(gen.transform.position));
        }
        return genTransforms;
    }
    public List<bool> GetGeneratorStatuses()
    {
        List<bool> genPositions = new List<bool>();
        foreach (PowerGenerator gen in allGenerators)
        {
            genPositions.Add(gen.IsFunctional());
        }
        return genPositions;
    }

    public string GetStableDay()
    {
        return($"{daysOfPositivePower}/{winningDay}");
    }

    private double RandomRange(int max, int min = 0) // min inclusive, max exclusive
    {
        double result = facilityRandom.NextDouble() * (max - min) + min;
        return result;
    }
}
