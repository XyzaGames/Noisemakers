using UnityEngine;

public class TrashCanScript : MonoBehaviour
{
    public Sprite[] anim;
    int animtime=0;
    SpriteRenderer sr;
    void Start() {
        sr = GetComponent<SpriteRenderer>();
    }
    void OnTriggerStay2D(Collider2D other)
    {
        PlayerScript player = other.GetComponentInParent<PlayerScript>();
        if (player != null && other.name.Contains("Hitbox") && player.state==1)
        {
            player.state=0;
            player.phys.rigidbody.linearVelocity=new(0,18);
            animtime=17;
            Utilities.PlaySound(transform.position, "clang");
        }
    }
    void FixedUpdate() {
        if (animtime>0) {
            animtime--;
        }
        sr.sprite=anim[animtime/6];
    }
}
