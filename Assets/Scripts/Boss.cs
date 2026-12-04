using System.Collections;
using System.Collections.Generic;
using UnityEngine;
public class Boss : Unit
{
    [SerializeField] private int life = 10;
    [SerializeField] private List<Transform> waypoints = new List<Transform>();
    [SerializeField] private float speed = 5f;
    [SerializeField] Transform player;
    [SerializeField] Vector2 rangeMargin = new Vector2(100,20);
    [SerializeField] private string deathClip = "Boss_die_Clip";
    

    private int currentWaypointIndex = 0;    
    
    void Start() {
        animator = GetComponent<Animator>();
        sr = GetComponent<SpriteRenderer>();
        
        
        state = AnimationState.Idle;
        dir = 1;
        Flip();       
    }    
    void Update()
    {

        if (player == null) return;        
        if (life <= 0)
        {
            Die();
            return;
        }
        else {
            CheckPlayer();
        }
        
    }
    private void CheckPlayer() {


        if (player.position.y > transform.position.y - rangeMargin.y && player.position.y < transform.position.y + rangeMargin.y)
        {
            if (state != AnimationState.Walk)
            {
                ChangeState(AnimationState.Walk);
             
            }
            Patrol();
            float xDist = player.position.x - transform.position.x;            
            if (xDist * dir > 0 && xDist * dir < rangeMargin.x )
            {
                
                if (shotTimer > coolDownTime) {
                    ChangeState(AnimationState.Shoot);
                    Shoot();
                    shotTimer = 0;
                }
                
            }
        }
        else {
            ChangeState(AnimationState.Idle);
        }
        shotTimer += Time.deltaTime;

    }
    
   
    private void Patrol() {

        
        dir = transform.position.x < waypoints[currentWaypointIndex].position.x ? 1 : -1;
        Flip();
        
        transform.Translate(transform.right * dir * Time.deltaTime * speed);

        float distance = Mathf.Abs(waypoints[currentWaypointIndex].transform.position.x - transform.position.x);

        if (distance < (speed * Time.deltaTime / 2))
        {

            if (currentWaypointIndex < waypoints.Count-1)
            {
                currentWaypointIndex++;
            }
            else
            {
                currentWaypointIndex = 0;
            }
           
        }
    }    
    
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (state == AnimationState.Die) return;
        if (!collision.CompareTag("Projectile"))return;
        if (collision.gameObject.GetComponent<Projectile>().GetOrigin != Projectile.Origin.player)return;                     
        Destroy(collision.gameObject);
        life--;        
        sr.color = Color.red;
        if (isActiveAndEnabled) StartCoroutine(StopHitTint());        
             
    }    
    IEnumerator StopHitTint(){
        yield return new WaitForSeconds(.1f);
        sr.color = Color.white;
    }
    private void Die() {           

        AnimatorStateInfo stateInfo = animator.GetCurrentAnimatorStateInfo(0);
        AnimatorClipInfo[] clipInfo = animator.GetCurrentAnimatorClipInfo(0);
        

        if (state != AnimationState.Die) { 
            ChangeState(AnimationState.Die); 
        }
        else if (clipInfo.Length == 1) {

            if (clipInfo[0].clip.name == deathClip && stateInfo.normalizedTime>0.9f)
            {
                animator.speed = 0f;
                Destroy(GetComponent<Rigidbody2D>());
                CircleCollider2D[] colliders = GetComponents<CircleCollider2D>();
                foreach (CircleCollider2D c in colliders)
                {
                    c.enabled = false;
                }
            }                            
            
        }
        
    }
}
