using UnityEngine;

public class SewerWaterScript : MonoBehaviour
{
    public Sprite[] anim;
    SpriteRenderer sr;
    private int time=0;
    void OnCollisionEnter2D(Collision2D col)
    {
        PlayerScript player = col.collider.GetComponentInParent<PlayerScript>();
        if (player != null && col.collider.name.Contains("Hitbox")) {
            player.Die();
        }
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        time++;
        sr.sprite = anim[(time/15)%4];
    }
}
