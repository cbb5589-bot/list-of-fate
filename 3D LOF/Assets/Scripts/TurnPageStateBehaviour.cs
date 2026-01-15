// 10/9/2025 AI-Tag
// This was created with the help of Assistant, a Unity Artificial Intelligence product.

using UnityEngine;
using UnityEngine.Playables;

public class TurnPageStateBehaviour : StateMachineBehaviour
{
    private PlayableDirector playableDirector;

    public override void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        // Find the PlayableDirector in the scene
        if (playableDirector == null)
        {
            GameObject timelineObject = GameObject.Find("TurnPageTimelineObject");
            if (timelineObject != null)
            {
                playableDirector = timelineObject.GetComponent<PlayableDirector>();
            }
        }

        // Play the timeline when entering the state
        if (playableDirector != null && playableDirector.state != PlayState.Playing)
        {
            playableDirector.Play();
        }
    }
}