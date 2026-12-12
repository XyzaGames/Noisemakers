using System;
using UnityEngine;

public class GenericEnemyScript : MonoBehaviour
{
    
    public PhysX phys;
    public SpriteRenderer sr;
    [NonSerialized] public Vector3 target;
    [NonSerialized] public int dedtime=0;
    [NonSerialized] public int time=0;
    public virtual bool IsPlayerSafe(PlayerScript player) {
        return player.dangertime==0;
    }
    public virtual void HitPlayer(PlayerScript player) {
        player.Hit();
    }
    public virtual void HitByPlayer(PlayerScript player) {
        phys.rigidbody.linearVelocity=new Vector2(player.sr.flipX?-8:8,8);
        Utilities.PlaySound(transform.position,"enemydie");
        dedtime=1;
        phys.airfriction=0;
        player.Raxd("raxdoopsies");
    }
    public virtual void OnTriggerStay2D(Collider2D other)
    {
        if (dedtime>0) return;
        PlayerScript player = other.GetComponentInParent<PlayerScript>();
        if (player != null && other.name.Contains("Hitbox"))
        {
            if (IsPlayerSafe(player)) {
                if (player.hitcd==0) HitPlayer(player);
            } else {
                HitByPlayer(player);
            }
        }
    }
    public virtual void Die() {
        Utilities.LoadParticle(transform.position,Vector3.zero,"DustPoof");
        Utilities.PlaySound(transform.position,"enemypoof");
        Destroy(gameObject);
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public virtual void Start()
    {
        phys = GetComponent<PhysX>();
        sr = GetComponentInChildren<SpriteRenderer>();
    }

    // Update is called once per frame
    public virtual void FixedUpdate()
    {
        Vector3 target = GameObject.Find("Player").transform.position;
        if (Vector3.Distance(target,transform.position)>100) Destroy(gameObject);
        
        Vector2 v = phys.rigidbody.linearVelocity;
        if (dedtime>0) {
            dedtime++;
            if (dedtime>25) {
                Die();
            }
        }
        time++;
    }
}
