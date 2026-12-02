using UnityEngine;

public class Projectile : MonoBehaviour
{
    [SerializeField] private float speed;
    private int dir = 1;
    private Vector2 worldSize;
    public int Dir
    {
        get { return dir; }
        set { dir = value; }
    }
    public enum Origin { 
        player,
        boss
    }
    [SerializeField] private Origin origin;
    public Origin GetOrigin
    {
        get { return origin; }
    }
    
    void Start() {
        GetComponent<SpriteRenderer>().flipX = dir > 0 ? false : true;
        worldSize = GetWorldSize();       
    }

    Vector2 GetWorldSize() {

        Camera cam = Camera.main;       
        Vector2 worldSize = (Vector2)cam.ScreenToWorldPoint(new Vector3(cam.pixelWidth, cam.pixelHeight, 0));
        return worldSize;
        
    }

    void Update()
    {
        transform.Translate(transform.right * dir * speed * Time.deltaTime);


        

        if (transform.position.x > worldSize.x || transform.position.x < -worldSize.x) Destroy(this.gameObject);
    }    
   
}
