using UnityEngine;
using UnityEngine.Events;
using System;
using System.Collections;

public class InteractableObject : MonoBehaviour
{
    enum InteractionMode
    {
        Pulse,
        Hold,
    }

    [SerializeField] InteractionMode interactionMode;

    [SerializeField] bool infiniteUses;
    [SerializeField] float uses = 1;
    bool used = false;
    bool charging = false;


    [SerializeField] float holdDuration;
    public float currHold;

    [Serializable] public class InteractionEvent : UnityEvent {}

    [SerializeField] InteractionEvent onInteract = new InteractionEvent();

    void Start()
    {
        
    }

    public void Interact()
    {
        if (IsUsable())
        {
            switch(interactionMode)
            {
                case(InteractionMode.Hold):
                    if (charging == false) { StartCoroutine("ChargeInteraction"); }
                    break;

                case(InteractionMode.Pulse):
                    Use();
                    break;

                default:
                    Debug.LogError($"[{interactionMode}] is not a valid interaction mode!");
                    break;
            }
        }
    }

    public void Reset()
    {
        currHold = 0;
        if (uses > 0) { used = false; }
    }

    IEnumerator ChargeInteraction()
    {
        charging = true;

        yield return new WaitForSeconds(0.1f);
        currHold += 0.1f;

        if (currHold >= holdDuration)
        {
            Use();
        }

        charging = false;
    }

    void Use()
    {
        if (infiniteUses == false) { uses -= 1; }
        used = true;
        onInteract.Invoke();
    }

    public bool IsUsable()
    {
        bool result = (uses > 0) && (used == false) && (currHold < holdDuration);

        return(result);
    }
}
