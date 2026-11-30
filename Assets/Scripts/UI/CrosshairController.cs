using Unity.VisualScripting;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.UIElements;
using TMPro;

using Image = UnityEngine.UI.Image;
using System;

public class CrosshairController : MonoBehaviour
{
    [SerializeField] Image crosshairVisual;
    [SerializeField] GameObject interactLabel;
    TMP_Text labelText;
    [SerializeField] GameObject meterObj;
    MeterController meterController;

    public enum CrosshairState
    {
        Idle,
        Interact,
        Danger,
        Hide
    }

    [SerializeField] CrosshairState state;
    public CrosshairParams selectedObj;

    [SerializeField] Color[] colors = {Color.white, Color.yellow, Color.red, new Color(1, 1, 1, 1)};
    [SerializeField] Vector3[] sizes = {Vector3.one, Vector3.one, Vector3.one, Vector3.one};
    // [SerializeField] Sprite[] sprites = new Sprite[4];

    void Start()
    {
        if (interactLabel.TryGetComponent<TMP_Text>(out labelText) == false)
        {
            if (interactLabel.transform.GetChild(0).TryGetComponent<TMP_Text>(out labelText) == false)
            {
                Debug.LogError($"{interactLabel.name} doesn't have a text component!");
            }
        }

        if (meterObj.TryGetComponent<MeterController>(out meterController) == false)
        {
            if (meterObj.transform.GetChild(0).TryGetComponent<MeterController>(out meterController) == false)
            {
                Debug.LogError($"{meterObj.name} doesn't have a MeterController component!");
            }
        }

        meterObj.SetActive(false);
    }

    void Update()
    {
        // if (state == CrosshairState.Interact && selectedObj.ChargeProgress() > 0)
        // {
        //     ShowMeter();
        // } else if (state == CrosshairState.Interact && meterController.activeSelf == true)
        // {
        //     HideMeter();
        // }
    }

    void ChangeColor(Color newColor)
    {
        // Debug.Log($"Crosshair color: {image.color.ToString()} -> {newColor.ToString()}");
        crosshairVisual.color = newColor;
    }

    void ChangeSize(Vector3 newSize)
    {
        transform.localScale = newSize;
    }

    void ChangeSize(float newSize)
    {
        ChangeSize(new Vector3(newSize, newSize, newSize));
    }

    void ChangeImage(Sprite newSprite)
    {
        crosshairVisual.sprite = newSprite;
    }

    void ShowLabel(string newText = null)
    {
        interactLabel.SetActive(true);
        if (newText != null)
        {
            labelText.text = newText;
        }
    }

    void HideLabel()
    {
        interactLabel.SetActive(false);
    }

    void ShowMeter(float? newValue = null)
    {
        // meterObj.meterData = new MeterData{objData= selectedObj.controller};
        meterObj.SetActive(true);
    }

    void HideMeter()
    {
        meterObj.SetActive(false);
    }

    [Serializable] public class CrosshairParams
    {
        public Transform obj;
        // public InteractableObject controller;
    }

    public void ChangeState(CrosshairState newState, CrosshairParams data = null)
    {
        Debug.Log($"Crosshair state: {state.ToString()} ({(int) state}) -> {newState.ToString()} ({(int) newState})");
        switch(newState) 
        {
            case(CrosshairState.Idle):
                ChangeColor(colors[(int) newState]);
                ChangeSize(sizes[(int) newState]);
                break;

            case (CrosshairState.Interact):
                ChangeColor(colors[(int)newState]);
                ChangeSize(sizes[(int)newState]);
                selectedObj = data;
                break;

            case (CrosshairState.Danger):
                ChangeColor(colors[(int)newState]);
                ChangeSize(sizes[(int)newState]);
                break;

            case (CrosshairState.Hide):
                ChangeColor(colors[(int)newState]);
                ChangeSize(sizes[(int)newState]);
                break;

            default:
                Debug.LogError($"\"{newState.ToString()}\" is not a valid crosshair state! Maybe you forgot to create a switch case for it?");
                break;
        }
    }

    // class MeterData : MeterController.IMeterReadable
    // {
    //     public InteractionController objData;

    //     public float CurrentValue()
    //     {
    //         return(objData.currHold);
    //     }

    //     public float MaxValue()
    //     {
    //         return(objData.holdDuration);
    //     }
    // }
}
