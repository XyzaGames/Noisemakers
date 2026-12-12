using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public class TransitionHandler : MonoBehaviour
{
    float velocity;
    public Action action;
    Vector3 additionaltransform= new(0,-30,30);
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        DontDestroyOnLoad(gameObject);
    }

    // Update is called once per frame
    void Update()
    {
        if (Time.unscaledDeltaTime>0.1) return;
        transform.rotation = Quaternion.Euler(0,0,30);
        velocity+=20f*Time.unscaledDeltaTime;
        velocity=Math.Min(40,velocity);
        Vector3 prevpos = additionaltransform;
        additionaltransform+=Vector3.up*velocity*Time.unscaledDeltaTime*2;
        if (additionaltransform.y>=0 && prevpos.y<0) {
            additionaltransform = new Vector3(additionaltransform.x, 0, additionaltransform.z);
            action.Invoke();
        }
        if (additionaltransform.y>50) {
            Destroy(gameObject);
        };
        transform.position=Camera.main.transform.position+additionaltransform;
    }
}
