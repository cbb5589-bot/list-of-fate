// 10/2/2025 AI-Tag
// This was created with the help of Assistant, a Unity Artificial Intelligence product.

using UnityEngine;

public class ButtonClickAnimationTrigger : MonoBehaviour
{
    private Animator animator;

    private void Awake()
    {
        // Get the Animator component
        animator = GetComponent<Animator>();
    }

    public void PlayClickAnimation()
    {
        // Trigger the animation
        if (animator != null)
        {
            animator.SetTrigger("Click");
        }
    }
}