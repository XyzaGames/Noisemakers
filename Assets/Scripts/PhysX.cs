using System;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class PhysX : MonoBehaviour {
    public float friction;
    public float airfriction;
    public float frictionMultiplier=1;
    public Rigidbody2D rigidbody;
    ContactFilter2D groundfilter;
    public bool IsGrounded() => rigidbody.IsTouching(groundfilter);
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start() {
        rigidbody = GetComponent<Rigidbody2D>();
        rigidbody.angularDamping=1f;
        rigidbody.sharedMaterial.friction=0;
        groundfilter = new ContactFilter2D();
        groundfilter.SetNormalAngle(40f,140f);
        
    }
    // Update is called once per frame
    void FixedUpdate() {
        Vector2 v = rigidbody.linearVelocity;  
        if (IsGrounded()) {
            v.x = Utilities.ApplyFriction(v.x,friction*frictionMultiplier);
        } else { 
            v.x = Utilities.ApplyFriction(v.x,airfriction*frictionMultiplier);
        }
        rigidbody.linearVelocity = v;
    }

}
