using UnityEngine;

using InteractionData = InteractableObject.InteractionData;
using InteractionMode = InteractableObject.InteractionMode;

public class PlayerInteraction : MonoBehaviour
{
    [SerializeField] PlayerInputChecker inputChecker;
    [SerializeField] float reach;
    Transform camera;
    InteractionData selectionData;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        camera = Camera.main.transform;
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        CheckForInteractables();
        Interact();
    }

    void Interact()
    {
        if (selectionData == null) return;

        if (inputChecker.interactKey.IsPressed())
        {
            selectionData.controller.Interact();
        }

        selectionData = selectionData.controller.GetObjectData(); // Update anything that may have changed
    }

    void CheckForInteractables()
    {
        Ray ray = new Ray(camera.position, camera.forward);
        RaycastHit hit;
        Debug.DrawRay(ray.origin, ray.direction * reach, Color.skyBlue);
        if (Physics.Raycast(ray, out hit, reach) && hit.transform.CompareTag("Interactable"))
        {
            if (selectionData == null)
            {
                selectionData = hit.collider.GetComponent<InteractableObject>().GetObjectData();
                selectionData.controller.Select();
            }
        }
        else if (selectionData != null)
        {
            selectionData.controller.Deselect();
            selectionData = null;
        }
    }

    public InteractableObject.InteractionData GetData()
    {
        return(selectionData);
    }

    public bool HaveSelection()
    {
        return(selectionData != null);
    }
}
