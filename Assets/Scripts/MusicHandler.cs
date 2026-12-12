using System;
using UnityEngine;

public class MusicHandler : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        AudioSource b = transform.Find("s0").GetComponent<AudioSource>();
        GameState state = Utilities.GetGameState();
        for (int i=0; i<=6; i++) {
            int j=i;
            if (i<3) j++;
            AudioSource src = transform.Find("s"+i).GetComponent<AudioSource>();
            src.volume=((j<state.GetKnob()/2f+1)||(PlayerPrefs.GetInt("AdaptiveMusic",1)==0))?1f:0f;
            src.loop=true;
            if (Math.Abs(src.timeSamples-b.timeSamples)>20) {
                src.timeSamples=b.timeSamples;
            }
            src.GetComponent<AudioLowPassFilter>().cutoffFrequency=
            (Time.timeScale==0)?2200:22000;
        }
    }
}
