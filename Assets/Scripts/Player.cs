using System.Collections;
using UnityEngine;

public class Player : Unit
{    
    private float currentSpeed = 0f;   
    private Rigidbody2D rigidbody;    
    private Vector2 playerInput;
    private Boss b;

    private AudioSource audioSource;
    [SerializeField] int lives = 5;
    [SerializeField] float moveSpeed = 5f;
    [SerializeField] private float jumpForce = 250f;
    [SerializeField] private string deathClip = "Ani_die_player_Clip";

    [SerializeField] private AudioClip shootClip;
    
    void Start()
    {
        b = FindAnyObjectByType<Boss>();
        animator = GetComponent<Animator>();      
        rigidbody = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();
        audioSource = GetComponent<AudioSource>();
        ChangeState(AnimationState.Jump);        
    }       
    void Update()
    {
        if (lives <= 0)
        {
            Die();
            return;

        } 

        playerInput = Vector2.zero;
        playerInput.x = Input.GetAxis("Horizontal");
        playerInput.y = Input.GetAxis("Vertical");
        currentSpeed = moveSpeed * Time.deltaTime * playerInput.x;

        if (playerInput.x != 0) {
            dir = playerInput.x > 0 ? 1 : -1;
            
            Flip();            
        }
        if (Input.GetKeyDown(KeyCode.Space) && shotTimer > coolDownTime ) {
            shotTimer = 0;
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
        else if (state == AnimationState.Jump || state == AnimationState.Fall)
        {
            if (playerInput.x != 0)
            {
                Move();
            }
        }
     

        shotTimer += Time.deltaTime;
        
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

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (state == AnimationState.Die) return;
        if (collision.collider.CompareTag("Ground")) {
            ChangeState(AnimationState.Idle); 
        }
        if (collision.collider.CompareTag("Boss")&& b.State != AnimationState.Die) {
            lives--;
        }
        
    }
    private void OnCollisionExit2D(Collision2D collision)
    {
        if (state == AnimationState.Die) return;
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
        if (state == AnimationState.Die) return;
        if (collision.CompareTag("Projectile"))
        {
     
            if (collision.gameObject.GetComponent<Projectile>().GetOrigin == Projectile.Origin.boss)
            {
                Destroy(collision.gameObject);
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

            if (clipInfo[0].clip.name == deathClip && stateInfo.normalizedTime > 0.85f)
            {
                animator.speed = 0f;
            }

        }

    }
}