
using System;
using UnityEngine;
using UnityEngine.Rendering.Universal;

class BirdScript : NoiseAcceptor {
    [NonSerialized]public int time=0;
    [NonSerialized]public float speed=0;
    private Vector3 origin;
    public override void Start() {
        base.Start();
        origin = transform.position;
    }
    public override void FixedUpdate()
    {
        sp.enabled=true;
        if (anger>=threshhold) {
            if (sp.sprite!=awake && sp.sprite!=waking) {
                GameState state = Utilities.GetGameState();
                state.knoblevel+=reward;
                Utilities.AddScore(transform.position,(int)(reward*100*state.GetKnob()));
                Utilities.PlaySound(Utilities.GetGameState().audioSources[0], "birdflap");
                sp.flipX=UnityEngine.Random.Range(0,2)==0;
                fallasleeptime=60*50;
            }
            if (noisecooldown>0) {
                noisecooldown--;
            }
            sp.sprite=(time/8)%2>0?awake:waking;
            speed+=0.01f;
            if (speed>1) {
                sp.enabled=false;
            } else {
                transform.position += new Vector3(sp.flipX?speed:-speed,speed,0);
            }
            if (fallasleeptime>0) {
                fallasleeptime--;
            } else {
                anger=0;
                transform.position=origin;
                speed=0;
            }
        } else {
            if (noisecooldown>0) {
                noisecooldown--;
            } else {
                if (anger>0) {
                    anger = Math.Max(0,anger-1/50f);
                }
            }
            sp.sprite=sleep;
        }
        if (GetComponent<Light2D>()) {
            GetComponent<Light2D>().enabled=anger>=threshhold;
        }
        time++;
    }
}