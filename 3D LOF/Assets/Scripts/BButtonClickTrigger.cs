// 10/2/2025 AI-Tag
// This was created with the help of Assistant, a Unity Artificial Intelligence product.

using UnityEngine;

public class BButtonClickTrigger : MonoBehaviour
{
    private Animator animator;

    private void Awake()
    {
        // Get the Animator component attached to this GameObject
        animator = GetComponent<Animator>();
    }

    public void TriggerAnimation()
    {
        // Trigger the animation state in the Animator
        if (animator != null)
        {
            animator.SetTrigger("Click"); // Replace "Click" with the name of your trigger parameter
        }
    }
}