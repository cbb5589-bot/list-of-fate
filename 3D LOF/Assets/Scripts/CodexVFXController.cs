// 10/15/2025 AI-Tag
// This was created with the help of Assistant, a Unity Artificial Intelligence product.

// 10/15/2025 AI-Tag
// This was created with the help of Assistant, a Unity Artificial Intelligence product.

using UnityEngine;

public class CodexVFXController : MonoBehaviour
{
    public Animator codexAnimator; // Reference to the Codex 1 Animator
    public GameObject spellVFX;    // Reference to the SpellVFX GameObject
    public string[] activeStates;  // List of states that should activate the SpellVFX
    public float startDelay = 0.5f; // Delay before the effect starts
    public float effectDuration = 2.0f; // Duration the effect should remain active

    private bool isVFXActive = false;
    private bool isDelayActive = false;
    private bool hasPlayedOnce = false; // Ensures the effect only plays once per state activation
    private float delayTimer = 0.0f;
    private float effectTimer = 0.0f;

    void Update()
    {
        if (codexAnimator != null && spellVFX != null)
        {
            // Check if the Codex Animator is in any of the specified active states
            AnimatorStateInfo stateInfo = codexAnimator.GetCurrentAnimatorStateInfo(0);
            bool isInActiveState = false;

            foreach (string stateName in activeStates)
            {
                if (stateInfo.IsName(stateName))
                {
                    isInActiveState = true;
                    break;
                }
            }

            if (isInActiveState)
            {
                // Only proceed if the effect hasn't already played for this state activation
                if (!hasPlayedOnce)
                {
                    // Start the delay timer if the delay is not already active
                    if (!isDelayActive && !isVFXActive)
                    {
                        isDelayActive = true;
                        delayTimer = startDelay; // Reset the delay timer
                    }

                    // Handle the delay timer
                    if (isDelayActive)
                    {
                        delayTimer -= Time.deltaTime;
                        if (delayTimer <= 0.0f)
                        {
                            // Enable the SpellVFX after the delay
                            spellVFX.SetActive(true);
                            isVFXActive = true;
                            isDelayActive = false; // Delay is complete
                            effectTimer = effectDuration; // Reset the effect timer
                        }
                    }

                    // Handle the timer to disable the effect after the duration
                    if (isVFXActive)
                    {
                        effectTimer -= Time.deltaTime;
                        if (effectTimer <= 0.0f)
                        {
                            spellVFX.SetActive(false);
                            isVFXActive = false;
                            hasPlayedOnce = true; // Mark the effect as played for this state activation
                        }
                    }
                }
            }
            else
            {
                // Reset everything if none of the active states are playing
                if (isVFXActive || isDelayActive || hasPlayedOnce)
                {
                    spellVFX.SetActive(false);
                    isVFXActive = false;
                    isDelayActive = false;
                    hasPlayedOnce = false; // Reset for the next state activation
                }
            }
        }
    }
}