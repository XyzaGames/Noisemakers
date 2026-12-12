using System;
using UnityEngine;

public class CircleLine : MonoBehaviour
{
    public float radius;
    public int segments;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void FixedUpdate()
    {
        LineRenderer lr = GetComponent<LineRenderer>();
        lr.positionCount=segments;
        float step = 2f* (float)Math.PI / segments;
        for (int i=0; i<segments; i++) {
            float angle = i*step;
            lr.SetPosition(i,new Vector3((float)Math.Sin(angle)*radius,(float)Math.Cos(angle)*radius,0));
        }
        lr.useWorldSpace=false;
    }
}
