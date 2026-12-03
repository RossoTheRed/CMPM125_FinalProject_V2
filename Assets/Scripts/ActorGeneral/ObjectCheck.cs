using System;
using Unity.VisualScripting;
using UnityEngine;

public class ObjectCheck : MonoBehaviour
{
    [SerializeField] string[] layersToCheck;
    private int[] layerMask;
    private bool blocked;

    void Start()
    {
        layerMask = MakeLayerMask(layersToCheck);
    }

    // void OnTriggerEnter(Collider hit)
    // {
    //     if (hit.gameObject.layer == LayerMask.NameToLayer(layerToCheck))
    //     {
    //         blocked = true;
    //     }
    //     Debug.Log($"Hit entered {hit.transform.name}");
    // }

    void OnTriggerStay(Collider hit)
    {
        if (CheckIsTarget(hit.gameObject.layer))
        {
            blocked = true;
        } else
        {
            blocked = false;
        }
    }

    void OnTriggerExit(Collider hit)
    {
        if (CheckIsTarget(hit.gameObject.layer))
        {
            blocked = false;
        }
    }

    public bool IsBlocked()
    {
        return(blocked);
    }

    // Super inefficient, but it should be fine at low mask sizes
    bool CheckIsTarget(int objectLayer)
    {
        foreach(int layer in layerMask)
        {
            if (objectLayer == layer) { return(true); }
        }

        return(false);
    }

    int[] MakeLayerMask(string[] layers)
    {
        int[] mask = new int[layers.Length];

        for (int i = 0; i < layers.Length; i++)
        {
            mask[i] = LayerMask.NameToLayer(layers[i]);
        }

        return(mask);
    }
}
