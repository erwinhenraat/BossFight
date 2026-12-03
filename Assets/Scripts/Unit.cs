using UnityEngine;

public class Unit : MonoBehaviour
{
    protected enum AnimationState
    {
        Idle,
        Walk,
        Jump,
        Shoot,
        Hit,
        Die,
        Fall
    }
    [SerializeField]protected GameObject projectile;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    protected SpriteRenderer sr;
    protected Animator animator;
    protected int dir = 1;
    protected AnimationState state;
   
    protected void Shoot()
    {
        GameObject p = Instantiate(projectile);

        p.transform.position = transform.position + transform.up * 0.5f;
        p.GetComponent<Projectile>().Dir = dir;// sr.flipX ? -1 : 1;
    }    
    protected void Flip()
    {
        sr.flipX = dir > 0 ? false : true;        
    }
    protected void ChangeState(AnimationState newState)
    {
       
        state = newState;

        foreach (var p in animator.parameters) {
            animator.ResetTrigger(p.name);
        }
        
        animator.SetTrigger(newState.ToString());
        
    }
}
