using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;
using UnityEngine.UI;
using Cursor = UnityEngine.Cursor;

public class SimpleFPSController : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 5f;
    public float jumpForce = 5f;

    [Header("Gravity")]
    public float gravity = -9.81f;

    [Header("Mouse Look")]
    public float mouseSensitivity = 100f;
    public Transform cameraTransform;
    
    [Header("Interaction")]
    public float InteractDistance = 3;
    
    [Header("Debug")]
    public Color NoHitColor = Color.white;
    public Color HitMiscColor = Color.blue;
    public Color HitClickColor = Color.red;
    public Color HitDragColor = Color.green;

    [Header("GUI")] 
    
    public UnityEngine.UI.Image Crosshair;
    public Sprite DefaultCrosshair;
    public Sprite HitDrag;
    public Sprite HitClick;
    
    [Header("Misc.")]
    public bool isHidden;
    public bool canMove = true;
    public float lookThreshold = 0.85f;
    
    private CharacterController controller;
    private Vector3 velocity;
    private bool isGrounded;
    private float xRotation;
    private bool lookingAtInteractable;
    private RaycastHit hit;
    private GameObject InteractingWithObject;
    

    void Start()
    {
        controller = GetComponent<CharacterController>();

        Cursor.lockState = CursorLockMode.Locked;
    }

    void Update()
    {
        if (!canMove)
            return;
        HandleMouseLook();
        HandleMovement();
        HandleInteraction();
        if (LookingAt() == 1)
        {
            Crosshair.sprite = DefaultCrosshair;
        }
        else if (LookingAt() == 2)
        {
            Crosshair.sprite = HitClick;
        }
        else if (LookingAt() == 3)
        {
            Crosshair.sprite = HitDrag;
        }
        else if (LookingAt() == 0)
        {
            Crosshair.sprite = DefaultCrosshair;
        }
    }

    void HandleInteraction()
    {
        if (Input.GetKeyDown(KeyCode.Mouse0))
        {
            if (LookingAt() == 1)
            {
                InteractingWithObject = null;
                Debug.Log("Looking at misc. obj.");
            }
            else if (LookingAt() == 2)
            {
                hit.collider.gameObject.GetComponent<InteractableTag>().StartInteract.Invoke();
                InteractingWithObject = hit.transform.gameObject;
                Debug.Log("Looking at "  + hit.transform.name + ". Is a button.");
            }
            else if (LookingAt() == 3)
            {
                hit.collider.gameObject.GetComponent<InteractableTag>().StartInteract.Invoke();
                InteractingWithObject = hit.transform.gameObject;
                Debug.Log("Looking at "  + hit.transform.name + ". Is a draggable.");
            }
            else if (LookingAt() == 0)
            {
                InteractingWithObject = null;
                Debug.Log("Looking at nothing.");
            }
        }
        if (Input.GetKeyUp(KeyCode.Mouse0))
        {
            if (InteractingWithObject)
            {
                InteractingWithObject.GetComponent<InteractableTag>().StopInteract.Invoke();
            }
        }
    }

    void HandleMouseLook()
    {
        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity * Time.deltaTime;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity * Time.deltaTime;

        // Up/down camera rotation
        xRotation -= mouseY;
        xRotation = Mathf.Clamp(xRotation, -90f, 90f);

        cameraTransform.localRotation = Quaternion.Euler(xRotation, 0f, 0f);

        // Left/right player rotation
        transform.Rotate(Vector3.up * mouseX);
        
        Physics.Raycast(cameraTransform.position, cameraTransform.forward, out hit, InteractDistance);
    }

    void HandleMovement()
    {
        // Grounded check
        isGrounded = controller.isGrounded;

        // Small downward force to stay grounded
        if (isGrounded && velocity.y < 0)
        {
            velocity.y = -2f;
        }

        // Ceiling check
        // Stops upward velocity when hitting a roof
        if ((controller.collisionFlags & CollisionFlags.Above) != 0 && velocity.y > 0)
        {
            velocity.y = 0f;
        }

        // Movement input
        float moveX = Input.GetAxisRaw("Horizontal");
        float moveZ = Input.GetAxisRaw("Vertical");

        Vector3 move =
            (transform.right * moveX + transform.forward * moveZ).normalized;

        controller.Move(move * (moveSpeed * Time.deltaTime));

        // Jump
        if (Input.GetButtonDown("Jump") && isGrounded)
        {
            velocity.y = Mathf.Sqrt(jumpForce * -2f * gravity);
        }

        // Gravity
        velocity.y += gravity * Time.deltaTime;

        // Apply vertical movement
        controller.Move(velocity * Time.deltaTime);
    }

    int LookingAt()
    {
        if (hit.collider != null)
        {
            if (hit.transform.gameObject.GetComponent<InteractableTag>())
            {
                if (hit.transform.gameObject.GetComponent<InteractableTag>().interactableTag == InteractableType.Button)
                {
                    return 2;
                }
                else if (hit.transform.gameObject.GetComponent<InteractableTag>().interactableTag == InteractableType.Move)
                { 
                    return 3;
                }
            }
            else
            {
                return 1;
            }
        }
        else
        {
            return 0;
        }
        return -1;
    }
    private void OnDrawGizmos()
    {
        if (LookingAt() == 1)
        {
            Gizmos.color = HitMiscColor;
        }
        else if (LookingAt() == 2)
        { 
            Gizmos.color = HitClickColor;
        }
        else if (LookingAt() == 3)
        {
            Gizmos.color = HitDragColor;
        }
        else if (LookingAt() == 0)
        {
            Gizmos.color = NoHitColor;
        }
        Gizmos.DrawLine(cameraTransform.position, cameraTransform.position + cameraTransform.forward * InteractDistance);
        if (hit.collider != null)
        {
            Handles.Label(hit.point + hit.normal * 0.1f, "Hit " + hit.collider.name);
        }
        else
        {
            Handles.Label(cameraTransform.position + cameraTransform.forward * InteractDistance, "Nothing hit");
        }
    }
}