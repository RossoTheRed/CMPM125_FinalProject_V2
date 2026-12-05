using UnityEngine;

public class PowerGenerator : MonoBehaviour
{
    FacilityManager manager;
    [SerializeField] bool isFunctional = false;
    [SerializeField] Canvas mapMarker;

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
        mapMarker.enabled = false;
        manager.RepairGenerator(this);
    }

    public void Destroy()
    {
        isFunctional = false;
        mapMarker.enabled = true;
        manager.DestroyGenerator(this);
    }

    public void EnableGen()
    {
        isFunctional = true;
        mapMarker.enabled = false;
    }

    public void DisableGen()
    {
        isFunctional = false;
        mapMarker.enabled = true;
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
