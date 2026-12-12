using UnityEngine;

public class SwingBarBehavior : MonoBehaviour
{
    public int cooldown=0;
    void OnTriggerEnter2D(Collider2D other)
    {
        PlayerScript player = other.GetComponentInParent<PlayerScript>();
        if (player != null && other.name.Contains("Hitbox") && player.state!=7)
        {
            player.state=7;
            player.punchtime=-100;
            player.transform.position = transform.position;
            player.swingvel=player.phys.rigidbody.linearVelocityX;
            Utilities.PlaySound(transform.position, "grab");
        }
    }
    void OnTriggerStay2D(Collider2D other)
    {
        PlayerScript player = other.GetComponentInParent<PlayerScript>();
        if (player != null && other.name.Contains("Hitbox") && player.state==7)
        {
            cooldown=50;
            GetComponent<SpriteRenderer>().sortingOrder=player.transform.eulerAngles.z<0?11:3;
        }
    }
    void FixedUpdate() {
        if (cooldown>0) cooldown--;
    }
}
