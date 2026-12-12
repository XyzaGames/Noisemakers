using System;
using UnityEngine;

public class EnemyMarker : MonoBehaviour
{
    SpriteRenderer sr;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        sr = GetComponent<SpriteRenderer>();   
    }

    // Update is called once per frame
    void Update()
    {
        if (PlayerScript.character>1) {
            sr.color = new(1,1,1,0);
            return;
        }
        transform.localPosition = Vector3.zero;
        Vector3 v = Camera.main.WorldToViewportPoint(transform.position);
        v.x = Math.Clamp(v.x,0f+0.03f,1f-0.03f);
        v.y = Math.Clamp(v.y,0f+0.03f*Camera.main.aspect,1f-0.03f*Camera.main.aspect);
        ;
        transform.position = Camera.main.ViewportToWorldPoint(v);
        Vector3 a=transform.parent.position-transform.position;
        transform.rotation=Quaternion.Euler(0,0,Mathf.Atan2(a.x,-a.y)*Mathf.Rad2Deg-90);
        sr.enabled=true;
        if (transform.localPosition.magnitude<1) {
            sr.enabled=false;
        }
        Color c = sr.color;
        c.a=1f/Math.Max(1,transform.localPosition.magnitude-2);
        sr.color = c;
    }
}
