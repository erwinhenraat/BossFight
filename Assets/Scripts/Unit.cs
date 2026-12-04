using UnityEngine;

public class Unit : MonoBehaviour
{    
    public enum AnimationState
    {
        Idle,
        Walk,
        Jump,
        Shoot,       
        Die,
        Fall
    }
    [SerializeField] protected GameObject projectile;
    [SerializeField] protected Vector2 projectileOffset = Vector2.zero;
    [SerializeField] protected float coolDownTime = 0.3f;

    protected float shotTimer = 0f;

    protected SpriteRenderer sr;
    protected Animator animator;
    protected int dir = 1;
    protected AnimationState state;
    public AnimationState SetState
    {
        set { state = value; }
    }
    
   
    protected void Shoot()
    {
        GameObject p = Instantiate(projectile);

        p.transform.position = transform.position + (Vector3)projectileOffset;
        p.GetComponent<Projectile>().Dir = dir;// sr.flipX ? -1 : 1;
    }    
    protected void Flip()
    {
        sr.flipX = dir > 0 ? false : true;        
    }
    protected void ChangeState(AnimationState newState)
    {
        
        state = newState;
        if (state == AnimationState.Die) return;
        foreach (var p in animator.parameters) {
            animator.ResetTrigger(p.name);
        }
        
        animator.SetTrigger(newState.ToString());
        
    }
}
