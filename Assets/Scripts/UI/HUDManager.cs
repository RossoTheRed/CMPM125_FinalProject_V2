using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;

public class HUDManager : MonoBehaviour
{
    [Header("Sliders")]
    [SerializeField] private Slider playerEnergySlider;
    [SerializeField] private Slider facilityEnergySlider;
    [SerializeField] private FacilityManager facilityManager;

    [Header("Visuals")]
    [SerializeField] Transform monsterLocation;
    [SerializeField] Transform playerLocation;
    [SerializeField] private Volume postProcessVolume;
    private LensDistortion lensDistortion;

    private static float lensDistortionIntensity = -0.25f;
    [SerializeField] private float lensDistortionTarget;
    [SerializeField] private float lensDistortionSpeed = 2f;
    [SerializeField] private float lensDistortionDistance;
    private float currentDistortion;

    void Start()
    {
        if (postProcessVolume.profile.TryGet(out lensDistortion))
        {
            lensDistortion.intensity.overrideState = true;
        }
        else
        {
            Debug.LogWarning("Lens Distortion override not found on Volume Profile.");
        }
    }

    void Update()
    {
        playerEnergySlider.value = facilityManager.PlayerEnergy;
        facilityEnergySlider.value = facilityManager.FacilityEnergy;

        LensDistortionUpdate();
    }

    public void SetDistortion(float targetIntensity)
    {
        if (lensDistortion != null)
        {
            currentDistortion = Mathf.Lerp(currentDistortion, targetIntensity, Time.deltaTime * lensDistortionSpeed);

            lensDistortion.intensity.value = currentDistortion;
        }
    }

    private void LensDistortionUpdate()
    {
        float distance = Vector3.Distance(playerLocation.position, monsterLocation.position);

        if (distance < lensDistortionDistance)
        {
            SetDistortion(lensDistortionTarget);
        }
        else
        {
            SetDistortion(lensDistortionIntensity);
        }
    }
}
