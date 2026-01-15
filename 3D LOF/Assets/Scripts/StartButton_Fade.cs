// 10/23/2025 AI-Tag
// This was created with the help of Assistant, a Unity Artificial Intelligence product.

using UnityEngine;
using UnityEngine.UI;

public class StartButtonScript : MonoBehaviour
{
    public Animator startScreenAnimator; // Reference to the StartScreenUI Animator
    public Animator introCameraAnimator; // Reference to the Intro Camera Animator
    public CanvasGroup startButtonCanvasGroup; // Reference to the CanvasGroup for fading the button

    public void OnStartButtonClicked()
    {
        // Trigger the LOF_TitleFadeOut animation in the StartScreenUI Animator
        startScreenAnimator.SetBool("Press2Start", true);

        // Trigger the PressStart_Animation in the Intro Camera Animator
        introCameraAnimator.SetBool("PressStart", true);

        // Start fading out the button
        StartCoroutine(FadeOutButton());
    }

    private System.Collections.IEnumerator FadeOutButton()
    {
        float duration = 0.5f; // Duration of the fade
        float elapsedTime = 0f;

        while (elapsedTime < duration)
        {
            elapsedTime += Time.deltaTime;
            startButtonCanvasGroup.alpha = 1 - (elapsedTime / duration); // Reduce alpha over time
            yield return null;
        }

        startButtonCanvasGroup.alpha = 0; // Ensure it's fully transparent
        startButtonCanvasGroup.interactable = false; // Disable interaction
        startButtonCanvasGroup.blocksRaycasts = false; // Prevent further clicks
    }
}