// 10/18/2025 AI-Tag
// This was created with the help of Assistant, a Unity Artificial Intelligence product.

using UnityEngine;

public class FixAnimatorLayerWeight : MonoBehaviour
{
    public Animator animator;

    void Start()
    {
        if (animator != null)
        {
            // Set the default weight of the Base Layer to 1
            animator.SetLayerWeight(0, 1f);
            Debug.Log("Default weight of Base Layer set to 1.");
        }
        else
        {
            Debug.LogError("Animator reference is missing.");
        }
    }
}