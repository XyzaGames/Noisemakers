
using System;
using UnityEngine;
using UnityEngine.Rendering.Universal;

class MouseScript : NoiseAcceptor {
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
                sp.flipX=UnityEngine.Random.Range(0,2)==0;
                speed=0.2f;
                fallasleeptime=60*50;
                Utilities.PlaySound(Utilities.GetGameState().audioSources[0], "mouse");
            }
            if (noisecooldown>0) {
                noisecooldown--;
            }
            sp.sprite=speed<0?awake:waking;
            speed-=0.005f;
            if (speed>1) {
                sp.enabled=false;
            } else {
                transform.position += new Vector3(sp.flipX?0.1f:-0.1f,speed,0);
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