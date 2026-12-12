using System;
using UnityEngine;

public class EnemySheildScript : GenericEnemyScript
{
    
    public Texture2D sheet;
    [NonSerialized]public int punchtime=0;
    [NonSerialized]public float runacc=0;
    public override void HitPlayer(PlayerScript player) {
        double knoblevel = Utilities.GetGameState().knoblevel;
        base.HitPlayer(player);
        Utilities.GetGameState().knoblevel = knoblevel;
        punchtime=10;
        phys.rigidbody.linearVelocity=Vector2.zero;
    }
    public override void HitByPlayer(PlayerScript player) {
        base.HitByPlayer(player);
        punchtime=0;
    }
    private bool SheildSafe(PlayerScript player) {
        int sign = sr.flipX?-1:1;
        return punchtime>0 && (player.transform.position.x - transform.position.x)*sign>0 && player.state!=1;
    }
    public override bool IsPlayerSafe(PlayerScript player) {
        return player.dangertime==0 || SheildSafe(player);
    }
    public override void Die() {
        base.Die();
        Utilities.AddScore(transform.position,75*Utilities.GetGameState().GetKnob());
        Utilities.GetGameState().knoblevel+=0.25f;
    }
    // Update is called once per frame
    public override void FixedUpdate()
    {
        base.FixedUpdate();
        Vector2 v = phys.rigidbody.linearVelocity;  
        Vector3 target = GameObject.Find("Player").transform.position;
        if (dedtime==0) {
            if (punchtime==0) {
                RaycastHit2D raycast = Physics2D.Raycast(transform.position, Vector2.Normalize(target-transform.position),12,LayerMask.GetMask("Level","Player"));
                if (raycast.collider!=null && raycast.collider.name.Contains("Hitbox") && raycast.collider.GetComponentInParent<PlayerScript>()!=null) {
                    sr.flipX=target.x<transform.position.x;
                    if (Math.Abs(target.x-transform.position.x)>1) {
                        v.x=Math.Clamp(v.x+Math.Sign(target.x-transform.position.x)*0.5f,-8,8);
                    }
                } else {
                    if (time%50==0) {
                        sr.flipX=UnityEngine.Random.Range(0,2)>0;
                    }
                    v.x=sr.flipX?-3:3;
                }
            }
            
            if (GameObject.Find("Player").GetComponent<PlayerScript>().dangertime>0) {
                punchtime=50;
                sr.flipX=target.x<transform.position.x;
            }
        }
        phys.rigidbody.linearVelocity=v;
        int spx=0;
        if (phys.IsGrounded()) {
            if (Math.Abs(v.x)<0.1) {
                spx=0;
            } else {
                spx=(int)Math.Floor(1+runacc);
                runacc+=Math.Abs(v.x)*0.02f;
                runacc%=4;
            }
        } else {
            spx=5;
        }
        if (dedtime>0) {
            spx=8;
        } else {
            if (punchtime>0) {
                spx=6;
                if (punchtime<6) spx=7;
                punchtime--;
            }
        }
        Sprite sprite = Sprite.Create(sheet, new Rect(spx*32,0,32,32), new Vector2(0.5f,0.5f),16);
        sr.sprite = sprite;
    }
}
