using System;
using UnityEngine;

public class SignScript : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }
    float alpha=0;
    // Update is called once per frame
    void FixedUpdate()
    {
        Vector3 target = GameObject.Find("Player").transform.position;
        if (Vector3.Distance(transform.position,target)<2) {
            alpha = (alpha-1)/1.1f+1;
        } else {
            alpha/=1.1f;
        }
        alpha=Math.Clamp(alpha,0,1);
        GetComponentInChildren<CanvasGroup>().alpha=alpha;
        transform.Find("Canvas").transform.localPosition=new(0,alpha,0);
    }
}
