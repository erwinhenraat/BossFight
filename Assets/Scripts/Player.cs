using System.Collections;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

public class Player : MonoBehaviour
{
    private enum AnimationState { 
        Idle,
        Walk,
        Jump,
        Shoot,
        Hit,
        Die,
        Fall
    }
    private float currentSpeed = 0f;
    private Animator animator;
    private Rigidbody2D rigidbody;
    private AnimationState state;
    private SpriteRenderer sr;
    private Vector2 playerInput;

    [SerializeField] int lives = 5;
    [SerializeField] float moveSpeed = 5f;
    [SerializeField] private float jumpForce = 250f;
    [SerializeField] private GameObject projectile;    

    void Start()
    {
        animator = GetComponent<Animator>();      
        rigidbody = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();
        ChangeState(AnimationState.Jump);        
    }       
    void Update()
    {
        playerInput = Vector2.zero;
        playerInput.x = Input.GetAxis("Horizontal");
        playerInput.y = Input.GetAxis("Vertical");
        currentSpeed = moveSpeed * Time.deltaTime * playerInput.x;

        if (playerInput.x != 0) {
            Flip();            
        }
        if (Input.GetKeyDown(KeyCode.Space) && state!= AnimationState.Shoot) {
            ChangeState(AnimationState.Shoot);
            Shoot();
        }
        if (state == AnimationState.Idle || state == AnimationState.Walk)
        {
            if (playerInput.x != 0)
            {
                ChangeState(AnimationState.Walk);
            }
            else
            {
                ChangeState(AnimationState.Idle);
            }
            if (Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.UpArrow))
            {
                ChangeState(AnimationState.Jump);
                if (Jump()) { 
                
                }
            }
            Move();
        }
        else if (state == AnimationState.Jump)
        {
            if (playerInput.x != 0)
            {
                Move();
            }
        }
        else if (state == AnimationState.Shoot) {
           
            if (animator.GetAnimatorTransitionInfo(0).normalizedTime > 0.9f)
            {
                ChangeState(AnimationState.Idle);
            }
        }

        if (lives <= 0) Die();
        
    }
    bool Jump()
    {
        rigidbody.AddForceY(jumpForce);
        return true;
    }
    void Move()
    {
        transform.Translate(transform.right * currentSpeed);
    }
    void Shoot() {
        GameObject p = Instantiate(projectile);

        p.transform.position = transform.position + transform.up * 0.5f;
        p.GetComponent<Projectile>().Dir = sr.flipX ? -1 : 1;       
    }
    void Flip()
    {
        //Vector2 scale = new Vector2((playerInput.x >= 0) ? 1 : -1, 1);
        //transform.localScale = scale;
        sr.flipX = playerInput.x < 0 ? true:false;
    }
    void ChangeState(AnimationState newState)
    {
        state = newState;
        animator.ResetTrigger("Idle");
        animator.ResetTrigger("Walk");
        animator.ResetTrigger("Jump");
        animator.ResetTrigger("Shoot");
        animator.ResetTrigger("Fall");
        animator.ResetTrigger("Die");
        animator.SetTrigger(newState.ToString());
        //Debug.Log($"State : {newState}");
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.collider.CompareTag("Ground")) {
            ChangeState(AnimationState.Idle); 
        }
        if (collision.collider.CompareTag("Boss")) {
            lives--;
        }
        
    }
    private void OnCollisionExit2D(Collision2D collision)
    {

        if (collision.collider.CompareTag("Ground")) if (isActiveAndEnabled) StartCoroutine(DelayFall(.05f));
        
    }
    private IEnumerator DelayFall(float t) { 
        yield return new WaitForSeconds(t);
        if (state != AnimationState.Jump) {
            ChangeState(AnimationState.Fall);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {        
        if (collision.CompareTag("Projectile"))
        {
     
            if (collision.gameObject.GetComponent<Projectile>().GetOrigin == Projectile.Origin.boss)
            {
     
                GetHit();
            }
        }
    }
    private void GetHit() { 
        sr.color = Color.red;
        if(isActiveAndEnabled)StartCoroutine(ResetHit());
        lives--;
        


    }
    IEnumerator ResetHit() { 
        yield return new WaitForSeconds(.1f);
        sr.color = Color.white;
    }
       
    private void Die()
    {

        AnimatorStateInfo stateInfo = animator.GetCurrentAnimatorStateInfo(0);
        AnimatorClipInfo[] clipInfo = animator.GetCurrentAnimatorClipInfo(0);

        if (state != AnimationState.Die)
        {
            ChangeState(AnimationState.Die);
        }
        else if (clipInfo.Length == 1)
        {

            if (clipInfo[0].clip.name == "ani_die_player_Clip" && stateInfo.normalizedTime > 0.9f)
            {
                animator.speed = 0f;
            }

        }

    }
}