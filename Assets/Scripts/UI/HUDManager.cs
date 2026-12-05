using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;
using TMPro;
using System.Collections;
using System.Collections.Generic;

using Image = UnityEngine.UI.Image;
using Slider = UnityEngine.UI.Slider;

public class HUDManager : MonoBehaviour
{
    [Header("Managers")]
    [SerializeField] private FacilityManager facilityManager;
    [SerializeField] private PlayerStateMachine playerManager;
    private StaminaController playerStamina;
    private PlayerInteraction playerInteraction;
    private PlayerInputChecker playerInput;

    [Header("Facility Info")]
    [SerializeField] private Slider facilityEnergySlider;
    [SerializeField] private Slider facilityEnergyLossSlider;
    [SerializeField] private Slider facilityEnergyGainSlider;
    [SerializeField] private TMP_Text currentPowerText;
    [SerializeField] private TMP_Text powerGainText;
    // Really lazy solution, but we don't have the luxury of time :(
    [SerializeField] private Slider mapFacilityEnergySlider;
    [SerializeField] private Slider mapFacilityEnergyLossSlider;
    [SerializeField] private Slider mapFacilityEnergyGainSlider;
    [SerializeField] private TMP_Text mapCurrentPowerText;
    [SerializeField] private TMP_Text mapPowerGainText;

    [SerializeField] private TMP_Text dayLabel;
    [SerializeField] private TMP_Text stableDayLabel;

    [SerializeField] private TMP_Text repairLabel1;
    [SerializeField] private TMP_Text repairLabel2;

    [SerializeField] private TMP_Text missionLabel;

    [Header("Stamina")]
    [SerializeField] private Slider playerCurrentEnergySlider;
    [SerializeField] private Slider playerMaxEnergySlider;

    [Header("Crosshair")]
    [SerializeField] private Image crosshair;
    [SerializeField] private GameObject interactPrompt;
    [SerializeField] private TMP_Text promptText;
    [SerializeField] private Slider interactProgress;

    enum CrosshairState
    {
        Idle,
        Interact
    }
    CrosshairState crosshairState = CrosshairState.Idle;
    [SerializeField] Dictionary<CrosshairState, Sprite> crosshairSprites;

    [Header("Visuals")]
    [SerializeField] Transform monsterLocation;
    [SerializeField] Transform playerLocation;
    [SerializeField] private Volume postProcessVolume;
    private LensDistortion lensDistortion;

    private static float lensDistortionIntensity = -0.025f;
    [SerializeField] private float lensDistortionTarget;
    [SerializeField] private float lensDistortionSpeed = 2f;
    [SerializeField] private float lensDistortionDistance;
    private float currentDistortion;

    private static HUDManager _instance;

    public static HUDManager Instance { get { return _instance; } }

    private void Awake()
    {
        if (_instance != null && _instance != this)
        {
            // handoff before destruction

            Destroy(gameObject);
            Debug.LogWarning("Multiple HUD managers, no!");
        }
        else
        {
            _instance = this;
        }

        _instance = this;
    }

    void Start()
    {
        if (postProcessVolume != null && postProcessVolume.profile != null)
        {
            if (postProcessVolume.profile.TryGet(out lensDistortion))
            {
                lensDistortion.intensity.overrideState = true;
                currentDistortion = lensDistortion.intensity.value;
            }
            else
            {
                Debug.LogWarning("Lens Distortion override not found on Volume Profile.");
            }
        }
        else
        {
            Debug.LogWarning("Post Process Volume or Profile is missing.");
        }

        playerInteraction = playerManager.GetComponent<PlayerInteraction>();
        playerStamina = playerManager.GetComponent<StaminaController>();
        playerInput = playerManager.GetComponent<PlayerInputChecker>();

        InitializeMeters();
        CrosshairIdleState();
        UpdateMapInfo();
    }

    void Update()
    {
        LensDistortionUpdate();

        UpdateMeters();
        CheckCrosshairState();
        
        // if (playerInput.mapKey.WasPressedThisFrame())
        // {
        //     if (UIManager.Instance.GetCurrentMenu() == "HUD")
        //     {
        //         UpdateMapInfo();
        //         UIManager.Instance.SwitchMenu("Map");
        //         Time.timeScale = 0;
        //         GameManager.Instance.ChangeGameState(GameManager.GameState.PAUSE);
        //     } else if (UIManager.Instance.GetCurrentMenu() == "Map")
        //     {
        //         UIManager.Instance.SwitchMenu("HUD");
        //         Time.timeScale = 1;
        //         GameManager.Instance.ChangeGameState(GameManager.GameState.INGAME);
        //     }
        // }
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

    void  InitializeMeters()
    {
        playerMaxEnergySlider.maxValue = playerStamina.BaseMaxStamina();
        playerCurrentEnergySlider.maxValue = playerStamina.CurrentMaxStamina();
    }

    void UpdateMeters()
    {
        facilityEnergySlider.value = facilityManager.FacilityEnergy;
        playerCurrentEnergySlider.value = playerStamina.CurrentStamina();
        playerCurrentEnergySlider.maxValue = playerStamina.CurrentMaxStamina();
        playerMaxEnergySlider.value = playerStamina.CurrentMaxStamina();
    }



    void CheckCrosshairState()
    {
        if (playerInteraction.HaveSelection() == true && crosshairState != CrosshairState.Interact)
        {
            CrosshairInteractState();
        } else if (playerInteraction.HaveSelection() == false && crosshairState != CrosshairState.Idle)
        {
            CrosshairIdleState();
        }
    }

    void CrosshairInteractState()
    {
        crosshairState = CrosshairState.Interact;
        InteractableObject.InteractionData data = playerInteraction.GetData();

        interactPrompt.SetActive(true);
        promptText.text = GetLabel(data);

        if (data.type == InteractableObject.InteractionMode.Hold)
        {
            interactProgress.gameObject.SetActive(true);
            interactProgress.maxValue = data.duration;
            StartCoroutine("UpdateProgress", data.controller);
        } else
        {
            interactProgress.gameObject.SetActive(false);
        }
        ChangeCrosshairImage(crosshairSprites[CrosshairState.Interact]);
    }

    void CrosshairIdleState()
    {
        crosshairState = CrosshairState.Idle;
        StopCoroutine("UpdateProgress");
        interactPrompt.SetActive(false);
        interactProgress.gameObject.SetActive(false);
        ChangeCrosshairImage(crosshairSprites[CrosshairState.Idle]);
    }

    IEnumerator UpdateProgress(InteractableObject controller)
    {
        interactProgress.value = controller.GetProgress();
        promptText.text = GetLabel(controller.GetObjectData());

        // The InteractableObject only updates its progress every 0.1 seconds 
        // so this will only update the visual twice in that time so it will
        // be up to date without getting called too much
        yield return new WaitForSeconds(0.05f);
        StartCoroutine("UpdateProgress", controller);
    }

    string GetLabel(InteractableObject.InteractionData data)
    {
        string labelText = "";
        if (data.remainingUses > 0)
        {
            labelText += $"{data.verb} ";
        }

        labelText += data.name;

        if (data.remainingUses > 0)
        {
            if (data.duration > 0)
            {
                labelText += $" [{data.duration} seconds]";
            }

            labelText += " (E)";
        }

        return (labelText);
    }

    void ChangeCrosshairImage(Sprite newImage)
    {
        crosshair.sprite = newImage;
    }

    public void UpdateMapInfo()
    {
        facilityEnergySlider.maxValue = FacilityManager.maxPower;
        facilityEnergyGainSlider.maxValue = FacilityManager.maxPower;
        facilityEnergyLossSlider.maxValue = FacilityManager.maxPower;

        facilityEnergySlider.value = facilityManager.GetPower();
        facilityEnergyGainSlider.value = facilityManager.GetPowerGain();
        facilityEnergyLossSlider.value = facilityManager.GetPowerLoss();

        currentPowerText.text = $"Facility Power: {facilityManager.GetPower()}%";
        powerGainText.text = $"Power Generation: {facilityManager.GetPowerGain() - facilityManager.GetPowerLoss()}%";

        dayLabel.text = $"Day: {facilityManager.GetDay()}";
        stableDayLabel.text = $"Days of stable power: {facilityManager.GetStableDay()}";

        mapFacilityEnergySlider.maxValue = FacilityManager.maxPower;
        mapFacilityEnergyGainSlider.maxValue = FacilityManager.maxPower;
        mapFacilityEnergyLossSlider.maxValue = FacilityManager.maxPower;

        mapFacilityEnergySlider.value = facilityManager.GetPower();
        mapFacilityEnergyGainSlider.value = facilityManager.GetPowerGain();
        mapFacilityEnergyLossSlider.value = facilityManager.GetPowerLoss();

        mapCurrentPowerText.text = $"Facility Power: {facilityManager.GetPower()}%";
        mapPowerGainText.text = $"Power Generation: {facilityManager.GetPowerGain() - facilityManager.GetPowerLoss()}%";

        repairLabel1.text = $"{facilityManager.functionalGenerators.Count} generators online | {facilityManager.brokenGenerators.Count} require attention";
        repairLabel2.text = $"{facilityManager.functionalGenerators.Count}/{facilityManager.allGenerators.Count} generators online";

        missionLabel.text = $"Keep net positive power for {facilityManager.winningDay} days";
    }
}
