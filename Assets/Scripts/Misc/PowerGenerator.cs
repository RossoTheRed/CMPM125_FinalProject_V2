using UnityEngine;

public class PowerGenerator : MonoBehaviour
{
    FacilityManager manager;
    [SerializeField] bool isFunctional = false;

    [Tooltip("How much power this generator generates per day")]
    [Range(1f, 100f)]
    [SerializeField] float strength;

    void Start()
    {
        manager = FacilityManager.Instance;
        manager.RegisterGenerator(this);
    }

    public void Repair()
    {
        isFunctional = true;
        manager.RepairGenerator(this);
    }

    public void Destroy()
    {
        isFunctional = false;
        manager.DestroyGenerator(this);
    }

    public float Generate()
    {
        return(strength);
    }

    public bool IsFunctional()
    {
        return(isFunctional);
    }
}
