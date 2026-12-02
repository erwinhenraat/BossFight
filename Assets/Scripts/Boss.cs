using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
public class Boss : MonoBehaviour
{
    [SerializeField] private int life = 10;
    [SerializeField] private List<Transform> waypoints = new List<Transform>();
    [SerializeField] private float speed = 5f;
    [SerializeField] Transform player;
    [SerializeField] Vector2 rangeMargin = new Vector2(100,20);
    [SerializeField] GameObject projectile;
        

    private int currentWaypointIndex = 0;
    private Animator animator;
    private SpriteRenderer spriteRenderer;
    private int dir = 1;    
    private AnimationState state;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private enum AnimationState { 
        Idle,
        Patrol,
        Attack,
        Die
    }
    void Start() {
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        state = AnimationState.Idle;
        Flip();
    }
    void Flip()
    {        
        spriteRenderer.flipX = dir < 0 ? false : true;
    }
    // Update is called once per frame
    void Update()
    {

        if (player == null) return;
        if (life > 0)CheckPlayer();        
        if (life <= 0) Die();
    }
    private void CheckPlayer() {


        if (player.position.y > transform.position.y - rangeMargin.y && player.position.y < transform.position.y + rangeMargin.y)
        {
            ChangeState(AnimationState.Patrol);
            Patrol();
            float xDist = player.position.x - transform.position.x;            
            if (xDist * dir > 0 && xDist * dir < rangeMargin.x && state != AnimationState.Attack)
            {
                ChangeState(AnimationState.Attack);
                if (animator.GetAnimatorTransitionInfo(0).normalizedTime > 0.95f) {
                    Shoot();
                }
                
            }
        }
        else {
            ChangeState(AnimationState.Idle);
        }

    }
    void Shoot()
    {
        GameObject p = Instantiate(projectile);
        p.transform.position = transform.position + transform.up * 0.5f;
        p.GetComponent<Projectile>().Dir = dir;      

    }
   
    private void Patrol() {
        dir = transform.position.x < waypoints[currentWaypointIndex].position.x ? 1 : -1;        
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
            Flip();
        }
    }    
    void ChangeState(AnimationState newState)
    {
        state = newState;
        animator.ResetTrigger("Idle");
        animator.ResetTrigger("Patrol");
        animator.ResetTrigger("Attack");
        animator.ResetTrigger("Die");
        animator.SetTrigger(newState.ToString());
        //Debug.Log($"State : {newState}");
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!collision.CompareTag("Projectile"))return;
        if (collision.gameObject.GetComponent<Projectile>().GetOrigin != Projectile.Origin.player)return;                     
        Destroy(collision.gameObject);
        life--;        
        spriteRenderer.color = Color.red;
        if (isActiveAndEnabled) StartCoroutine(StopHitTint());
        
             
    }
    
    IEnumerator StopHitTint(){
        yield return new WaitForSeconds(.1f);
        spriteRenderer.color = Color.white;
    }
    private void Die() {

        

        AnimatorStateInfo stateInfo = animator.GetCurrentAnimatorStateInfo(0);
        AnimatorClipInfo[] clipInfo = animator.GetCurrentAnimatorClipInfo(0);

        if (state != AnimationState.Die) { 
            ChangeState(AnimationState.Die); 
        }
        else if (clipInfo.Length == 1) {

            if (clipInfo[0].clip.name == "Boss_die_Clip" && stateInfo.normalizedTime>0.9f)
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
