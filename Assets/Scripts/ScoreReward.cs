using System;
using UnityEngine;
using UnityEngine.UI;

public class ScoreReward : MonoBehaviour
{
    public String message;
    private int time=0;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        GetComponentInChildren<Text>().text=message;
        time++;
        if (time>25) Destroy(gameObject);
        transform.position+=Vector3.up/15f;
        transform.localScale-= new Vector3(1,1,1)*1/25f*0.02960332f;
    }
}
