// 10/22/2025 AI-Tag
// This was created with the help of Assistant, a Unity Artificial Intelligence product.

using UnityEngine;
using UnityEngine.InputSystem;

public class StartScreenUIController : MonoBehaviour
{
    public Animator startScreenAnimator; // Reference to the Animator component
    private bool anyKeyPressed = false;

    void Update()
    {
        // Detect any key press using the New Input System
        if (!anyKeyPressed && Keyboard.current.anyKey.wasPressedThisFrame)
        {
            anyKeyPressed = true;
            startScreenAnimator.SetBool("Press2Start", true); // Trigger the transition
        }
    }
}