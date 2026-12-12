using UnityEngine;

public class SewerScript : MonoBehaviour
{
    SpriteRenderer sr;
    Collider2D c;
    public Sprite[] sprites;
    public int hittime=0;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void OnCollisionEnter2D(Collision2D collision)
    {
        PlayerScript s = collision.collider.gameObject.GetComponentInParent<PlayerScript>();
        if (s!=null && s.state==1) {
            hittime=50;
            s.transform.position=new Vector3(transform.position.x, s.transform.position.y, s.transform.position.z);
        }
    }
    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        c= GetComponent<Collider2D>();
    }
    // Update is called once per frame
    void FixedUpdate()
    {
        if (hittime>0) {
            hittime--;
            sr.sprite=sprites[(hittime/2)%4];
            c.enabled=false;
        } else {
            sr.sprite=sprites[0];
            c.enabled=true;
        }
        
    }
}
