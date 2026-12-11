using UnityEngine;

public class StopAtLastFrame : StateMachineBehaviour
{
    override public void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {       
        if (stateInfo.normalizedTime > 0.9f) animator.speed = 0f;
    }
}
