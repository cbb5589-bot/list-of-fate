// 10/18/2025 AI-Tag
// This was created with the help of Assistant, a Unity Artificial Intelligence product.

// 10/12/2025 AI-Tag
// This was created with the help of Assistant, a Unity Artificial Intelligence product.

using UnityEngine;

public class CameraAnimationSync : MonoBehaviour
{
    public Animator codexAnimator; // Reference to Codex 1's Animator
    public Animator cameraAnimator; // Reference to Main Camera's Animator

    // Mapping of CodexAnimator states to Main Camera states
    [System.Serializable]
    public class AnimationStateMapping
    {
        public string codexStateName; // State name in CodexAnimator
        public string cameraStateName; // Corresponding state name in Main Camera Animator
    }

    public AnimationStateMapping[] stateMappings; // Array of state mappings

    private string currentCodexState = ""; // Tracks the current state of CodexAnimator

    void Update()
    {
        if (codexAnimator == null || cameraAnimator == null)
        {
            Debug.LogWarning("CodexAnimator or CameraAnimator is not assigned.");
            return;
        }

        // Get the current state of CodexAnimator
        AnimatorStateInfo codexStateInfo = codexAnimator.GetCurrentAnimatorStateInfo(0);

        // Check if the state has changed
        if (!codexStateInfo.IsName(currentCodexState))
        {
            currentCodexState = codexStateInfo.IsName(currentCodexState) ? currentCodexState : codexStateInfo.shortNameHash.ToString();

            // Find the corresponding camera state
            foreach (var mapping in stateMappings)
            {
                if (codexStateInfo.IsName(mapping.codexStateName))
                {
                    // Trigger the corresponding camera state
                    cameraAnimator.Play(mapping.cameraStateName);
                    Debug.Log($"Transitioning CameraAnimator to state: {mapping.cameraStateName} based on CodexAnimator state: {mapping.codexStateName}");
                    break;
                }
            }
        }
    }
}