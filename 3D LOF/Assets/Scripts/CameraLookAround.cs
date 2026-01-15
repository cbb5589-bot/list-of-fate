// 10/18/2025 AI-Tag
// This was created with the help of Assistant, a Unity Artificial Intelligence product.

// 10/12/2025 AI-Tag
// This was created with the help of Assistant, a Unity Artificial Intelligence product.

using UnityEngine;
using UnityEngine.InputSystem;

public class CameraLookAround : MonoBehaviour
{
    public Transform cameraTransform; // Assign the Main Camera here
    public float rotationSpeed = 5f; // Speed of camera rotation
    public float snapBackDuration = 0.5f; // Duration of the Snap Back transition in seconds

    public Vector3 originalPosition = new Vector3(3.23f, 2.301f, 2f); // Original position of the camera
    public Vector3 originalRotationEuler = new Vector3(45f, 90f, 0f); // Original rotation of the camera in Euler angles

    public float minPitch = -45f; // Minimum vertical rotation (looking down)
    public float maxPitch = 45f;  // Maximum vertical rotation (looking up)
    public float minYaw = -90f;   // Minimum horizontal rotation (left)
    public float maxYaw = 90f;    // Maximum horizontal rotation (right)

    private Quaternion originalRotation; // The camera's original rotation as a Quaternion
    private bool isDragging = false; // Whether the mouse is being dragged
    private bool isSnappingBack = false; // Whether the camera is currently snapping back

    private InputAction lookAction; // Reference to the Look action
    private Animator animator; // Reference to the Animator component

    private float currentPitch = 0f; // Tracks the current vertical rotation
    private float currentYaw = 0f;   // Tracks the current horizontal rotation
    private float snapBackTimer = 0f; // Timer for the Snap Back transition

    private static readonly int StartScreenHash = Animator.StringToHash("StartScreen");
    private static readonly int PressStartHash = Animator.StringToHash("PressStart");

    void Awake()
    {
        // Set the camera's original position and rotation
        if (cameraTransform == null)
        {
            cameraTransform = transform; // Default to the GameObject this script is attached to
        }
        cameraTransform.position = originalPosition;
        originalRotation = Quaternion.Euler(originalRotationEuler);
        cameraTransform.rotation = originalRotation;

        // Initialize current pitch and yaw based on the original rotation
        currentPitch = originalRotationEuler.x;
        currentYaw = originalRotationEuler.y;

        // Get the PlayerInput component
        var playerInput = GetComponent<PlayerInput>();

        // Find the Look action directly from the InputActionAsset
        lookAction = playerInput.actions["Look"];

        // Get the Animator component
        animator = GetComponent<Animator>();
    }

    void OnEnable()
    {
        // Enable the Look action
        lookAction.Enable();
    }

    void OnDisable()
    {
        // Disable the Look action
        lookAction.Disable();
    }

    void Update()
    {
        // Check if the Look action is being performed
        if (Mouse.current.leftButton.isPressed)
        {
            isDragging = true;
            isSnappingBack = false;
            snapBackTimer = 0f; // Reset the Snap Back timer

            // Disable Animator while dragging, but only if not in StartScreen or PressStart states
            if (animator != null && !IsInProtectedState())
            {
                animator.enabled = false;
            }

            // Get the current mouse delta from the Look action
            Vector2 mouseDelta = lookAction.ReadValue<Vector2>();

            // Calculate new yaw and pitch values
            currentYaw += mouseDelta.x * rotationSpeed * Time.deltaTime;
            currentPitch -= mouseDelta.y * rotationSpeed * Time.deltaTime; // Inverted for natural feel

            // Clamp the yaw and pitch values
            currentYaw = Mathf.Clamp(currentYaw, minYaw, maxYaw);
            currentPitch = Mathf.Clamp(currentPitch, minPitch, maxPitch);

            // Apply the clamped rotation to the camera
            cameraTransform.localRotation = Quaternion.Euler(currentPitch, currentYaw, 0f);
        }
        else
        {
            isDragging = false;

            // Start the Snap Back transition if not already snapping back
            if (!isSnappingBack)
            {
                isSnappingBack = true;
                snapBackTimer = 0f; // Reset the Snap Back timer
            }

            // Perform the Snap Back transition
            if (isSnappingBack)
            {
                snapBackTimer += Time.deltaTime;
                float t = Mathf.Clamp01(snapBackTimer / snapBackDuration);

                // Smoothly move the camera back to its original position and rotation
                cameraTransform.position = Vector3.Lerp(cameraTransform.position, originalPosition, t);
                cameraTransform.rotation = Quaternion.Slerp(cameraTransform.rotation, originalRotation, t);

                // Smoothly reset pitch and yaw
                currentPitch = Mathf.Lerp(currentPitch, originalRotationEuler.x, t);
                currentYaw = Mathf.Lerp(currentYaw, originalRotationEuler.y, t);

                // Re-enable Animator after the Snap Back transition is complete
                if (t >= 1f)
                {
                    isSnappingBack = false;
                    if (animator != null && !IsInProtectedState())
                    {
                        animator.enabled = true;
                    }
                }
            }
        }
    }

    private bool IsInProtectedState()
    {
        if (animator == null) return false;

        AnimatorStateInfo stateInfo = animator.GetCurrentAnimatorStateInfo(0);
        return stateInfo.shortNameHash == StartScreenHash || stateInfo.shortNameHash == PressStartHash;
    }
}