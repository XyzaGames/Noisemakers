using UnityEngine;

public class BubbleGumScript : MonoBehaviour
{
    void OnTriggerStay2D(Collider2D other)
    {
        PlayerScript player = other.GetComponentInParent<PlayerScript>();
        if (player != null && other.name.Contains("Hitbox"))
        {
            player.bubblegum = true;
        }
    }
}
