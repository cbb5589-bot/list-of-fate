// 10/18/2025 AI-Tag
// This was created with the help of Assistant, a Unity Artificial Intelligence product.

using UnityEngine;
using UnityEngine.InputSystem; // Import the New Input System namespace

public class TriggerPressStart : MonoBehaviour
{
    private Animator animator;

    void Start()
    {
        // Get the Animator component attached to the same GameObject
        animator = GetComponent<Animator>();
    }

    void Update()
    {
        // Check if the "Enter" key is pressed using the New Input System
        if (Keyboard.current.enterKey.wasPressedThisFrame) // Replace 'enterKey' with your desired key
        {
            TriggerPressStartState();
        }
    }

    public void TriggerPressStartState()
    {
        if (animator != null)
        {
            // Set the "PressStart" trigger in the Animator
            animator.SetTrigger("PressStart");
        }
        else
        {
            Debug.LogWarning("Animator component not found on this GameObject.");
        }
    }
}