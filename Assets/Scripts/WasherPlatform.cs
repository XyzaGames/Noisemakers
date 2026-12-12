using UnityEngine;
using UnityEngine.InputSystem;

public class WasherPlatform : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    
    CircleCollider2D cir;
    Rigidbody2D rb;
    public PlayerScript p=null;
    public float speed;
    void Start()
    {
        cir = GetComponent<CircleCollider2D>();
        rb = GetComponent<Rigidbody2D>();
    }
    void OnCollisionStay2D(Collision2D collision) {
        PlayerScript player = collision.collider.GetComponentInParent<PlayerScript>();
        if (player != null && collision.collider.name.Contains("Hitbox"))
        {
            p=player;
        }
    }
    // Update is called once per frame
    void FixedUpdate()
    {
        if (p!=null) {
            if (Keyboard.current.upArrowKey.isPressed || Keyboard.current.wKey.isPressed) {
                cir.offset+=Vector2.up*speed;
                
                if (cir.Distance(transform.parent.GetComponent<Collider2D>()).isOverlapped) {
                    rb.MovePosition(rb.position+Vector2.up*speed);
                    //p.transform.localPosition+= Vector3.up*speed;
                }
            }
            if (Keyboard.current.downArrowKey.isPressed || Keyboard.current.sKey.isPressed) {
                cir.offset+=Vector2.down*speed;
                if (cir.Distance(transform.parent.GetComponent<Collider2D>()).isOverlapped) {
                    rb.MovePosition(rb.position+Vector2.down*speed);
                    p.transform.localPosition+= Vector3.down*speed;
                }
            }
        } else {
            cir.offset+=Vector2.down*speed/2f;
            if (cir.Distance(transform.parent.GetComponent<Collider2D>()).isOverlapped) {
                rb.MovePosition(rb.position+Vector2.down*speed/2f);
            }
        }
        
        cir.offset=Vector2.zero;
        p=null;
    }
}
