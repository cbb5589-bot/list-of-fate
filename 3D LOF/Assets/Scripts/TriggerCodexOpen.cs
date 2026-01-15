// 10/18/2025 AI-Tag
// This was created with the help of Assistant, a Unity Artificial Intelligence product.

// 10/18/2025 AI-Tag
// This was created with the help of Assistant, a Unity Artificial Intelligence product.

using UnityEngine;
using UnityEngine.InputSystem; // For the New Input System
using UnityEngine.Formats.Alembic.Importer; // For AlembicStreamPlayer

public class TriggerCodexOpen : MonoBehaviour
{
    [Header("Codex Animator Settings")]
    public Animator fbxAnimator; // Reference to the Animator component for the FBX model
    public string defaultStateName = "Standing"; // Name of the default state in the Animator
    public string idleStateName = "Idle"; // Name of the "Idle" state in the Animator
    public string codexOpenStateName = "CodexOpen"; // Name of the "CodexOpen" state in the Animator
    public string writeStateName = "Write"; // Name of the "Write" state in the Animator
    public string quillSummonTrigger = "QuillSummon"; // Name of the "QuillSummon" trigger in the Animator
    public string quillOutTrigger = "QuillOut"; // Name of the "QuillOut" trigger in the Animator
    public string turnPageTrigger = "TurnPage"; // Name of the "TurnPage" trigger in the Animator

    [Header("Codex Alembic Animation Settings")]
    public AlembicStreamPlayer alembicPlayer; // Reference to the AlembicStreamPlayer component for the Codex
    public float alembicAnimationDuration = 4.666667f; // Duration of the Alembic animation

    private InputSystem_Actions inputActions; // Reference to the Input Actions
    private bool alembicPlayed = false; // Flag to ensure Codex Alembic animation only plays once per transition

    private void Awake()
    {
        // Initialize the Input Actions
        inputActions = new InputSystem_Actions();

        // Set the default state to "Standing"
        if (fbxAnimator != null)
        {
            fbxAnimator.Play(defaultStateName);
        }
    }

    private void OnEnable()
    {
        // Enable the Input Actions
        inputActions.Enable();

        // Bind the "Open" action
        inputActions.Player.Open.performed += OnOpenPerformed;

        // Bind the "Q" key for QuillSummon
        inputActions.Player.QuillSummon.performed += OnQuillSummonPerformed;

        // Bind any key press for QuillOut
        inputActions.Player.QuillOut.performed += OnAnyKeyPerformed;

        // Bind the "P" key for TurnPage
        inputActions.Player.TurnPage.performed += OnTurnPagePerformed;
    }

    private void OnDisable()
    {
        // Disable the Input Actions
        inputActions.Player.Open.performed -= OnOpenPerformed;
        inputActions.Player.QuillSummon.performed -= OnQuillSummonPerformed;
        inputActions.Player.QuillOut.performed -= OnAnyKeyPerformed;
        inputActions.Player.TurnPage.performed -= OnTurnPagePerformed;
        inputActions.Disable();
    }

    private void OnOpenPerformed(InputAction.CallbackContext context)
    {
        // Trigger the "Codex Open" animation
        if (fbxAnimator != null)
        {
            fbxAnimator.SetTrigger("Open");
        }
    }

    private void OnQuillSummonPerformed(InputAction.CallbackContext context)
    {
        // Trigger the "QuillSummon" animation only if in the "Idle" state
        if (fbxAnimator != null)
        {
            AnimatorStateInfo stateInfo = fbxAnimator.GetCurrentAnimatorStateInfo(0);

            if (stateInfo.IsName(idleStateName))
            {
                fbxAnimator.SetTrigger(quillSummonTrigger);
            }
        }
    }

    private void OnAnyKeyPerformed(InputAction.CallbackContext context)
    {
        // Trigger the "QuillOut" animation only if in the "Write" state
        if (fbxAnimator != null)
        {
            AnimatorStateInfo stateInfo = fbxAnimator.GetCurrentAnimatorStateInfo(0);

            if (stateInfo.IsName(writeStateName))
            {
                fbxAnimator.SetTrigger(quillOutTrigger);
            }
        }
    }

    private void OnTurnPagePerformed(InputAction.CallbackContext context)
    {
        // Trigger the "TurnPage" animation only if in the "Idle" state
        if (fbxAnimator != null)
        {
            AnimatorStateInfo stateInfo = fbxAnimator.GetCurrentAnimatorStateInfo(0);

            if (stateInfo.IsName(idleStateName))
            {
                fbxAnimator.SetTrigger(turnPageTrigger);
            }
        }
    }

    private void Update()
    {
        if (fbxAnimator != null && alembicPlayer != null)
        {
            AnimatorStateInfo stateInfo = fbxAnimator.GetCurrentAnimatorStateInfo(0);

            // Check if the Animator is in the "CodexOpen" state
            if (stateInfo.IsName(codexOpenStateName))
            {
                // Check if the Animator transitioned from "Standing" to "CodexOpen" and the Alembic animation hasn't been played yet
                if (stateInfo.normalizedTime < 1f && !alembicPlayed)
                {
                    StartCodexAlembicAnimation();
                    alembicPlayed = true; // Set the flag to prevent re-triggering
                }
            }
            else
            {
                // Reset the flag when not in the "CodexOpen" state
                alembicPlayed = false;
            }
        }
    }

    private void StartCodexAlembicAnimation()
    {
        // Reset the Codex Alembic animation to the start
        alembicPlayer.CurrentTime = 0;

        // Play the Codex Alembic animation over its duration
        StartCoroutine(PlayAlembicAnimation(alembicPlayer, alembicAnimationDuration));
    }

    private System.Collections.IEnumerator PlayAlembicAnimation(AlembicStreamPlayer alembicPlayer, float duration)
    {
        float elapsedTime = 0;

        while (elapsedTime < duration)
        {
            // Update the Alembic animation time
            alembicPlayer.CurrentTime = elapsedTime;

            // Wait for the next frame
            yield return null;

            // Increment elapsed time
            elapsedTime += Time.deltaTime;
        }

        // Ensure the Alembic animation ends at its final frame
        alembicPlayer.CurrentTime = duration;
    }
}