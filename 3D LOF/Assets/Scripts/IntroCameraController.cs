// 10/22/2025 AI-Tag
// This was created with the help of Assistant, a Unity Artificial Intelligence product.

using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class IntroScreenController : MonoBehaviour
{
    public Animator introAnimator; // Reference to the Animator component
    public string nextSceneName = "MainScreen"; // Name of the next scene to load
    private bool anyKeyPressed = false;

    void Update()
    {
        // Detect any key press using the New Input System
        if (!anyKeyPressed && Keyboard.current.anyKey.wasPressedThisFrame)
        {
            anyKeyPressed = true;
            introAnimator.SetTrigger("AnyKeyPressed"); // Trigger the animation transition
        }
    }

    // This method will be called at the end of the second animation
    public void OnPressStartAnimationComplete()
    {
        SceneManager.LoadScene(nextSceneName); // Load the next scene
    }
}