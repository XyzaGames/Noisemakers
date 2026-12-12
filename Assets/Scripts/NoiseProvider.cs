using System;
using UnityEngine;

[RequireComponent(typeof(CircleCollider2D))]
public class NoiseProvider : MonoBehaviour
{
    public float radius;
    public float strength=1;
    public CircleCollider2D collider;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public virtual void Start()
    {
        collider = GetComponent<CircleCollider2D>();
    }

    // Update is called once per frame
    public virtual void FixedUpdate()
    {
        if (GetComponent<CircleLine>()!=null) GetComponent<CircleLine>().radius=radius;
        collider.radius=radius;
        if (radius==0) return;
        ColliderArray2D ar = collider.Overlap(ContactFilter2D.noFilter);
        for (int i=0; i<ar.Length; i++) {
            NoiseAcceptor acceptor = ar[i].gameObject.GetComponent<NoiseAcceptor>();
            if (acceptor!=null) {
                acceptor.anger+=strength/(-collider.Distance(ar[i]).distance>radius/2?25f:50f);
                acceptor.noisecooldown=10;
            }
        }
        transform.rotation = Quaternion.Euler(transform.rotation.eulerAngles+new Vector3(0,0,0.25f));
    }
}
