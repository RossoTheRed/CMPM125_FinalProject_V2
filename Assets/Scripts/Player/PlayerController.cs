
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

// Thanks Brackeys
// [link](https://www.youtube.com/watch?v=_QajrabyTJc&list=PLPV2KyIb3jR6Wxj8HaJ_pZhBtaamtXL7J)


/* To do:

*/

[RequireComponent(typeof(CharacterController))]
[RequireComponent(typeof(StaminaController))]
public class PlayerController : MonoBehaviour
{ 
    static PlayerDataParams queuedLoadData;

    [SerializeField] CharacterController charController;
    Transform camera;
    public PlayerInputChecker inputChecker; // Should be set by the Player's state machine

    [Header("State", order = 1)]

    [SerializeField] BoxCollider groundChecker;
    ObjectCheck groundCheckScript;
    [Tooltip("Is the player on the ground? Read only!")]
    public bool isGrounded = true;
    [Tooltip("The object that checks for overhead obstructions. Gets resized when crouching.")]
    [SerializeField] BoxCollider ceilingChecker;
    ObjectCheck ceilingCheckScript;
    [Tooltip("Is the player blocked from above? Read only!")]
    public bool isCramped = false;

    public enum Height
    {
        Normal,
        Crouch,
    }

    [Header("Movement", order = 1)]
    [SerializeField] float moveSpeed;
    private Vector3 currentVelocity = Vector3.zero;

    [Header("Crouching", order = 2)]
    float baseHeight;

    [Header("Jumping", order = 2)]
    [SerializeField] float jumpPower = 6;
    [SerializeField] float gravity = -9.81f;
    Vector3 verticalVelocity = new Vector3(0f, 0f, 0f);
    [SerializeField] float weight = 80f;

    [Header("Interaction", order = 1)]
    [SerializeField] float interactReach;
    public Transform highlightedObj {get; private set; }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        baseHeight = charController.height;

        camera = Camera.main.transform;

        groundCheckScript = groundChecker.gameObject.GetComponent<ObjectCheck>();
        if (groundCheckScript == null)
        {
            groundChecker.gameObject.AddComponent<ObjectCheck>();
            groundCheckScript = groundChecker.gameObject.GetComponent<ObjectCheck>();
        }

        ceilingCheckScript = ceilingChecker.gameObject.GetComponent<ObjectCheck>();
        if (ceilingCheckScript == null)
        {
            ceilingChecker.gameObject.AddComponent<ObjectCheck>();
            ceilingCheckScript = ceilingChecker.gameObject.GetComponent<ObjectCheck>();
        }

        if (queuedLoadData != null)
        {
            LoadFromSave(queuedLoadData);
            queuedLoadData = null;
        }
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        CheckGrounded();
        CheckHeadBlocked();
        CheckForInteractables();

        Interact();
        Move();
        Jump();
    }

    void Move()
    {
        if (inputChecker.moveKeys.IsPressed())
        {
            Vector2 inputValue = inputChecker.moveKeys.ReadValue<Vector2>(); // [0] Sideways value | [1] Forward value
            charController.Move(transform.forward * moveSpeed * inputValue[1]);
            charController.Move(transform.right * moveSpeed * inputValue[0]);
            if (isGrounded) currentVelocity = charController.velocity;
            else currentVelocity = Vector3.zero;
            
        }
        currentVelocity = charController.velocity;
        //else currentVelocity = Vector3.zero;
    }

    void Jump()
    {
        if (inputChecker.jumpKey.WasPressedThisFrame() && isGrounded)
        {
            verticalVelocity[1] = Mathf.Sqrt(jumpPower * -2 * gravity);
        }

        if (isCramped && verticalVelocity.y > 0)
        {
            verticalVelocity = Vector3.zero;
        }

        CheckGravity();

        charController.Move(verticalVelocity * Time.deltaTime);
    }

    void Interact()
    {
        if (inputChecker.interactKey.IsPressed() && highlightedObj != null)
        {
            highlightedObj.GetComponent<InteractableObject>().Interact();
        } else if (inputChecker.interactKey.IsPressed() == false && highlightedObj != null)
        {
            highlightedObj.GetComponent<InteractableObject>().ResetHold();
        }
    }

    void CheckForInteractables()
    {
        Ray ray = new Ray(camera.position, camera.forward);
        RaycastHit hit;
        Debug.DrawRay(ray.origin, ray.direction * interactReach, Color.skyBlue);
        if (Physics.Raycast(ray, out hit, interactReach) && hit.transform.tag == "Interactable")
        {
            highlightedObj = hit.collider.transform;
        } else
        {
            highlightedObj = null;
        }
    }

    void CheckGravity()
    {
        if (isGrounded == false)
        {
            verticalVelocity[1] += gravity * weight * Time.deltaTime;
        } else if (verticalVelocity.y < 0)
        {
            verticalVelocity = Vector3.zero;
        }
    }

    public void ChangeHeight(Height newHeight)
    {
        switch(newHeight)
        {
            case(Height.Normal):
                charController.height = 1f;
                ceilingChecker.size = new Vector3(0.5f, 0.1f, 0.5f);
                transform.localScale = new Vector3(transform.localScale.x, 1.5f, transform.localScale.z); // Placeholder until we have a player with animations
                break;
            
            case(Height.Crouch):
                charController.height = 0.75f;
                ceilingChecker.size = new Vector3(0.5f, 0.6f, 0.5f);
                transform.localScale = new Vector3(transform.localScale.x, 1f, transform.localScale.z); // Placeholder until we have a player with animations
                break;
        }
    }

    public void ChangeSpeed(float newSpeed)
    {
        moveSpeed = newSpeed;
    }

    void CheckGrounded()
    {
        isGrounded = groundCheckScript.IsBlocked();
    }

    void CheckHeadBlocked()
    {
        isCramped = ceilingCheckScript.IsBlocked();
    }

    public class PlayerDataParams
    {
        public Vector3 position;
        public Vector3 rotation; 
        public float maxStamina;
    }

    void LoadFromSave(PlayerDataParams data)
    {
        charController.enabled = false; // The position change gets blocked when this is enabled
        transform.position = data.position;
        Debug.Log($"Player position is now {transform.position}");
        transform.eulerAngles = data.rotation;
        Debug.Log($"Player rotation is now {transform.eulerAngles}");

        StaminaController SC = this.GetComponent<StaminaController>();
        SC.ReduceMaximum(SC.CurrentMaxStamina());
        SC.RestoreMaximum(data.maxStamina);
        SC.Replenish(data.maxStamina);
        Debug.Log($"Player max stamina is now {SC.CurrentMaxStamina()}");
        charController.enabled = true;
    }

    public static void QueueLoadFromSave(PlayerDataParams data)
    {
        queuedLoadData = data;
    }

    void Debug_LogVelocity()
    {
        // Debug.Log($"Linear Velocity: {myRB.linearVelocity}\nAngular Velocity: {myRB.angularVelocity}");
        Debug.Log($"velocity: {verticalVelocity}");
    }

    public Vector3 GetCharacterSpeedIfGrounded()
    {
        return currentVelocity;
    }
}
