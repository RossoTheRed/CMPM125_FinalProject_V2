using UnityEngine;
using UnityEngine.UI;

public class HUDManager : MonoBehaviour
{
    [SerializeField] private Slider playerEnergySlider;
    [SerializeField] private Slider facilityEnergySlider;
    [SerializeField] private FacilityManager facilityManager;

    void Update()
    {
        playerEnergySlider.value = facilityManager.PlayerEnergy;
        facilityEnergySlider.value = facilityManager.FacilityEnergy;
    }
}
