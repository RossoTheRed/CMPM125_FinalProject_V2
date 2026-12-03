using UnityEngine;
using UnityEngine.Events;
using System;
using System.Collections;

public class InteractableObject : MonoBehaviour
{
    public enum InteractionMode
    {
        Pulse,
        Hold,
    }

    [SerializeField] InteractionMode interactionMode;

    [SerializeField] string label;
    [SerializeField] string interactionVerb;

    [SerializeField] bool resetOnLostFocus = true;
    [SerializeField] bool infiniteUses;

    [Min(1)]
    [SerializeField] int totalUses = 1;
    [SerializeField] int remainingUses;
    bool used = false;
    bool charging = false;


    [SerializeField] float holdDuration;
    float holdProgress;

    [Serializable] public class InteractionEvent : UnityEvent {}

    [SerializeField] InteractionEvent onInteract = new InteractionEvent();
    [Tooltip("What the object should do when it gets highlighted by the player")]
    [SerializeField] InteractionEvent onSelect = new InteractionEvent();
    [Tooltip("What the object should do when it stops being highlighted by the player")]
    [SerializeField] InteractionEvent onDeselect = new InteractionEvent();

    void Start()
    {
        if (interactionMode == InteractionMode.Pulse)
        {
            holdDuration = 0;
        }

        if (infiniteUses == true)
        {
            totalUses = 1;
        }

        if (label == "")
        {
            label = transform.name;
        }

        Reset();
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

    public void Select()
    {
        onSelect.Invoke();
    }

    public void Deselect()
    {
        onDeselect.Invoke();

        if (resetOnLostFocus == true)
        {
            ResetHold();
        }
    }

    public void Reset()
    {
        ResetHold();
        remainingUses = totalUses;
    }

    public void ResetHold()
    {
        holdProgress = 0;
        if (remainingUses > 0) { used = false; }
    }

    IEnumerator ChargeInteraction()
    {
        charging = true;

        yield return new WaitForSeconds(0.1f);
        holdProgress += 0.1f;

        if (holdProgress >= holdDuration)
        {
            Use();
        }

        charging = false;
    }

    void Use()
    {
        if (infiniteUses == false) { remainingUses -= 1; }
        ResetHold();
        used = true;
        onInteract.Invoke();
    }

    public bool IsUsable()
    {
        bool result = (remainingUses > 0) && (used == false) && ((holdProgress < holdDuration) || (interactionMode == InteractionMode.Pulse));

        return(result);
    }

    public float GetProgress()
    {
        return(holdProgress);
    }

    public class InteractionData
    {
        public InteractionMode type;
        public float duration;
        public int remainingUses;
        public string name;
        public string verb;
        public InteractableObject controller;
    }

    public InteractionData GetObjectData()
    {
        InteractionData data = new InteractionData {
            type = interactionMode,
            duration = (interactionMode == InteractionMode.Hold) ? holdDuration : 0,
            remainingUses = remainingUses,
            name = label,
            verb = interactionVerb,
            controller = this,
        };

        return(data);
    }
}
