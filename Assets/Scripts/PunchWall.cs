using UnityEngine;

public class PunchWall : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    void OnCollisionStay2D(Collision2D collision) {
        PlayerScript player = collision.collider.GetComponentInParent<PlayerScript>();
        if (player != null && collision.collider.name.Contains("Hitbox") && player.state==3)
        {
            Destroy(gameObject);
        }
    }
    // Update is called once per frame
    void Update()
    {
        
    }
}
