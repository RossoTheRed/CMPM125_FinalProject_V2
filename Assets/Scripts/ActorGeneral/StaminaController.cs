using UnityEngine;
using System.Collections;

public class StaminaController : MonoBehaviour
{

    public enum StaminaState
    {
        Idle,
        Regen_Delay,
        Regen,
        Drain,
    }

    public enum MaxState
    {
        Idle,
        Degrade,
    }

    [Header("Max Stamina", order= 1)]

    [SerializeField] float baseMaxStamina = 100f;
    [SerializeField] float minMaxStamina = 5f;

    MaxState maxState = MaxState.Idle;

        [Tooltip("How often max stamina should degrade, in seconds")]
    [SerializeField] float defaultDegradationInterval = 150;

        [Tooltip("How much max stamina is reduced per cycle")]
    [SerializeField] float defaultDegradationAmount = 5;

        [Tooltip("Chance of reducing stamina per cycle")]
    [SerializeField] float defaultDegradationChance = 10;


    [Header("Stamina Regeneration", order= 1)]

    [Tooltip("How long it should wait before stamina regenerates, in seconds")]
    [SerializeField] float defaultRegenDelay = 5f;

        [Tooltip("How much stamina regenerates per cycle")]
    [SerializeField] float defaultRegenAmount = 1f;
    StaminaState staminaState = StaminaState.Idle;

    [Header("", order = 1)]
    [SerializeField] float staminaUsage;
    public float currMaxStamina {get; private set;}
    public float currStamina {get; private set;}

    void Awake()
    {
        RestoreMaximum(baseMaxStamina);
        Replenish(currMaxStamina);
    }

    void Update()
    {
        if (staminaState == StaminaState.Idle && CurrentStamina() < CurrentMaxStamina())
        {
            Regen_Start();
        }
    }
    public void ReduceMaximum(float amount)
    {
        currMaxStamina = Mathf.Clamp(currMaxStamina - amount, minMaxStamina, currMaxStamina - amount);
        currStamina = Mathf.Clamp(currStamina, 0, currMaxStamina);
        staminaUsage = 0;
    }

    public void RestoreMaximum(float amount)
    {
        currMaxStamina = Mathf.Clamp(currMaxStamina + amount, currMaxStamina + amount, baseMaxStamina);
    }

    public void ResetMaximum()
    {
        RestoreMaximum(baseMaxStamina);
    }

    /// <summary>
    ///     Regenerate [amount] stamina back to this character's current stamina
    /// </summary>
    public void Replenish(float amount)
    {
        currStamina = Mathf.Clamp(currStamina + amount, currStamina + amount, currMaxStamina);
    }

    /// <summary>
    ///     Remove [amount] stamina from this character's current stamina 
    /// </summary>
    public void Expend(float amount)
    {
        currStamina = Mathf.Clamp(currStamina - amount, 0, currStamina - amount);
        staminaUsage += amount;
    }





    public MaxState GetMaxState()
    {
        return(maxState);
    }

    void SetMaxState(MaxState newState)
    {
        // Debug.Log($"maxState: {maxState} -> {newState}");
        maxState = newState;
    }

    public StaminaState GetStaminaState()
    {
        return (staminaState);
    }

    void SetStaminaState(StaminaState newState)
    {
        // Debug.Log($"staminaState: {staminaState} -> {newState}");
        staminaState = newState;
    }

    public float BaseMaxStamina()
    {
        return (baseMaxStamina);
    }

    public float CurrentMaxStamina()
    {
        return (currMaxStamina);
    }

    public float CurrentStamina()
    {
        return (currStamina);
    }

    public bool HaveStamina(float amount)
    {
        return (CurrentStamina() >= amount);
    }

    float ChanceOfStaminaLoss()
    {
        return(defaultDegradationChance + staminaUsage);
    }




    class TimedStaminaParams
    {
        public float amount;
        public float time;
    }

    /// <summary>
    ///     Drain this character's stamina over time. Will keep looping until the player runs out or it is
    ///     stopped by calling Drain_Stop().
    ///     Expend [amount] stamina every [intervals] seconds
    /// </summary>
    public void Drain_Start(float amount, float intervals)
    {
        if (GetStaminaState() != StaminaState.Drain)
        {
            Regen_Stop();
            SetStaminaState(StaminaState.Drain);
            StartCoroutine("DrainStaminaOverTime", new TimedStaminaParams { amount = amount, time = intervals});
        }
    }

    public void Drain_Stop()
    {
        StopCoroutine("DrainStaminaOverTime");
        SetStaminaState(StaminaState.Idle);
    }

    IEnumerator DrainStaminaOverTime(TimedStaminaParams param)
    {
        if (HaveStamina(param.amount))
        {
            yield return new WaitForSeconds(param.time);
            Expend(param.amount);
            StartCoroutine("DrainStaminaOverTime", param);
        } else
        {
            // Debug.Log("Not enough stamina to drain. Coroutine cancelled");
            Drain_Stop();
        }
    }

    /// <summary>
    ///     Degrade this characters maximum stamina over time. Will loop until current maximum has reached minimum levels
    ///     or it is stopped by calling DegradeMaximum_Stop().
    ///     Reduce current max stamina by [amount] every [intervals] seconds
    /// </summary>
    public void DegradeMaximum_Start(float amount, float intervals)
    {
        if (GetMaxState() != MaxState.Degrade)
        {
            SetMaxState(MaxState.Degrade);
            StartCoroutine("DegradeOverTime",new TimedStaminaParams { amount = amount, time = intervals});
        }
    }

    /// <summary>
    ///     Degrade this characters maximum stamina over time. Will loop until current maximum has reached minimum levels
    ///     or it is stopped by calling DegradeMaximum_Stop().
    ///     Uses the character's default [amount] and [interval] values
    /// </summary>
    public void DegradeMaximum_Start()
    {
        DegradeMaximum_Start(defaultDegradationAmount, defaultDegradationInterval);
    }

    public void DegradeMaximum_Stop()
    {
        StopCoroutine("DegradeOverTime");
        SetMaxState(MaxState.Idle);
    }

    IEnumerator DegradeOverTime(TimedStaminaParams param)
    {
        if (currMaxStamina > minMaxStamina)
        {
            yield return new WaitForSeconds(param.time);
            if (Random.Range(0,100) <= ChanceOfStaminaLoss()) ReduceMaximum(param.amount);
            StartCoroutine("DegradeOverTime", param);
        } else
        {
            // Debug.Log("Stamina cap has reached minimum levels. Coroutine cancelled");
            DegradeMaximum_Stop();
        }
    }

    /// <summary>
    ///     Regenerate current stamina over time. Will loop until current stamina is maxed out or 
    ///     Regen_Stop() is called.
    ///     Regenerate [amount] current stamina every [intervals] seconds
    /// </summary>
    public void Regen_Start(float amount, float delay)
    {
        if (GetStaminaState() != StaminaState.Regen && GetStaminaState() != StaminaState.Regen_Delay)
        {
            Drain_Stop();
            SetStaminaState(StaminaState.Regen_Delay);
            StartCoroutine("CountRegenDelay", new TimedStaminaParams{ amount = amount, time = delay });
        }
    }

    /// <summary>
    ///     Regenerate current stamina over time. Will loop until current stamina is maxed out or 
    ///     Regen_Stop() is called.
    ///     Uses the character's default [amount ] and [interval] values
    /// </summary>
    public void Regen_Start()
    {
        Regen_Start(defaultRegenAmount, defaultRegenDelay);
    }

    public void Regen_Stop()
    {
        StopCoroutine("CountRegenDelay");
        StopCoroutine("RegenOverTime");
        SetStaminaState(StaminaState.Idle);
    }

    IEnumerator CountRegenDelay(TimedStaminaParams param)
    {
        yield return new WaitForSeconds(param.time);
        if (CurrentStamina() < CurrentMaxStamina())
        {
            SetStaminaState(StaminaState.Regen);
            StartCoroutine("RegenOverTime", param.amount);
        }
        else
        {
            // Debug.Log("Stamina has reached maximum levels. Coroutine cancelled");
            Regen_Stop();
        }
    }

    IEnumerator RegenOverTime(float amount)
    {
        if (CurrentStamina() < CurrentMaxStamina())
        {
            yield return new WaitForSeconds(0.1f);
            Replenish(amount);
            StartCoroutine("RegenOverTime", amount);
        } else
        {
            // Debug.Log("Stamina has reached maximum levels. Coroutine cancelled");
            Regen_Stop();
        }
    }

    enum LerpMode
    {
        Add = 1,
        Subtract = -1,
    }

    class LerpData
    {
        public float value;
        public LerpMode mode;
    }

    IEnumerator LerpMaximum(LerpData data)
    {
        float amount = CurrentStamina()/data.value;
        while (CurrentMaxStamina() != data.value)
        {
            currMaxStamina += amount * (int) data.mode;
            yield return new WaitForSeconds(0.1f);
        }
    }

    public void Sleep()
    {
        DegradeMaximum_Stop();
        RestoreMaximum(baseMaxStamina);
        Replenish(currMaxStamina);
        DegradeMaximum_Start();
    }
}