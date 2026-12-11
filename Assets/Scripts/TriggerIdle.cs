using UnityEngine;

public class TriggerIdle : StateMachineBehaviour
{   
    override public void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        animator.GetComponentInParent<Player>().State = Unit.AnimationState.Idle; 
    }
}
