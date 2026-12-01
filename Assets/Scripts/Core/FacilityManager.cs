using UnityEngine;
using UnityEngine.Playables;
using Unity.Mathematics;

public class FacilityManager : MonoBehaviour
{
    //Energy values are in percentages
    [Range(0f, 100f)]
    [SerializeField] private float currentFacilityEnergy;
    private static float initialFacilityEnergy = 0;

    public float FacilityEnergy => currentFacilityEnergy;

    [Range(0f, 100f)]
    [SerializeField] public float currentPlayerEnergy;
    private static float initialPlayerEnergy = 100;

    public float PlayerEnergy => currentPlayerEnergy;

    private void Start()
    {
        currentFacilityEnergy = initialFacilityEnergy;
        currentPlayerEnergy = initialPlayerEnergy;
    }

    //Helpers to change energy for player or facility
    public void addPlayerEnergy(float amount)
    {
        currentPlayerEnergy = Mathf.Clamp(currentPlayerEnergy + amount, 0, 100);
    }

    public void modifyPlayerEnergy(float amount)
    {
        currentPlayerEnergy = Mathf.Clamp(amount, 0, 100);
    }

    public void addFacilityEnergy(float amount)
    {
        currentFacilityEnergy = Mathf.Clamp(currentFacilityEnergy + amount, 0, 100);
    }

    public void modifyFacilityEnergy(float amount)
    {
        currentFacilityEnergy = Mathf.Clamp(currentFacilityEnergy, 0, 100);
    }

    private bool checkWinState()
    {
        if (currentFacilityEnergy >= 100)
        {
            return true;
        } else
        {
            return false;
        }
    }
}
