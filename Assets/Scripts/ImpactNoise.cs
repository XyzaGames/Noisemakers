using System;
using UnityEngine;

[RequireComponent(typeof(CircleCollider2D))]
public class ImpactNoise : NoiseProvider
{
    int time=0;
    public override void Start()
    {
        base.Start();
        this.strength=25;
        Utilities.PlaySound(transform.position,"sonic",0.5f);
    }
    public override void FixedUpdate() {
        base.FixedUpdate();
        GetComponent<SpriteRenderer>().size = new Vector2(radius*0.2f*time,radius*0.2f*time);
        GetComponent<SpriteRenderer>().color=new(1,1,1,0.1f-(((float)time)*0.005f));
        time++;
        if (time>10) Destroy(gameObject);
    }
}
