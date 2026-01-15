// 10/23/2025 AI-Tag
// This was created with the help of Assistant, a Unity Artificial Intelligence product.

using UnityEngine;
using UnityEngine.UI;

public class StartButtonFade : MonoBehaviour
{
    public Animator startScreenAnimator; // Reference to the StartScreenUI Animator
    public CanvasGroup startButtonCanvasGroup; // Reference to the CanvasGroup for fading the button
    public float fadeDuration = 0.5f; // Duration of the fade

    public void TriggerFadeOut()
    {
        // Trigger the LOF_TitleFadeOut animation in the StartScreenUI Animator
        startScreenAnimator.SetBool("Press2Start", true);

        // Start fading out the button
        StartCoroutine(FadeOutButton());
    }

    private System.Collections.IEnumerator FadeOutButton()
    {
        float elapsedTime = 0f;

        while (elapsedTime < fadeDuration)
        {
            elapsedTime += Time.deltaTime;
            startButtonCanvasGroup.alpha = 1 - (elapsedTime / fadeDuration); // Reduce alpha over time
            yield return null;
        }

        startButtonCanvasGroup.alpha = 0; // Ensure it's fully transparent
        startButtonCanvasGroup.interactable = false; // Disable interaction
        startButtonCanvasGroup.blocksRaycasts = false; // Prevent further clicks
    }
}