using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameState : MonoBehaviour
{
    public double knoblevel=1;
    public int score=0;
    public int time=300*50;
    public int GetKnob() => (int)Math.Floor(knoblevel);
    public AudioSource[] audioSources;
    public bool boombox_on=true;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        audioSources = GetComponents<AudioSource>();
        knoblevel=1;
        score=0;
        time=300*50;
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        if (SceneManager.GetActiveScene().name!="Tutorial") {
            if (time>0) time--;
            knoblevel=(knoblevel-1)*0.9995d+1;
        }
        if (time<=10*50 && time>0 && time%50==0) Utilities.PlaySound(Vector3.zero,"count",0.5f);
        if (knoblevel<1) knoblevel+=1f/200f;
        knoblevel=Math.Min(11.9f,knoblevel);
    }
}
