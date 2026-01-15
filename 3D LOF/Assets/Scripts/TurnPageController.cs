// 10/9/2025 AI-Tag
// This was created with the help of Assistant, a Unity Artificial Intelligence product.

using UnityEngine;
using UnityEngine.Playables;

public class TurnPageController : MonoBehaviour
{
    private Animator animator;
    private PlayableDirector playableDirector;

    void Start()
    {
        // Find the Animator and PlayableDirector components
        animator = GameObject.Find("Codex 1").GetComponent<Animator>();
        playableDirector = GetComponent<PlayableDirector>();
    }

    void Update()
    {
        // Check for the "P" key press
        if (Input.GetKeyDown(KeyCode.P))
        {
            // Set the "TurnPage" parameter to true in the Animator
            animator.SetBool("TurnPage", true);

            // Play the timeline
            if (playableDirector != null)
            {
                playableDirector.Play();
            }
        }
    }
}