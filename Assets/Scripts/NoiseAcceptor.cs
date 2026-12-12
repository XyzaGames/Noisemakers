using System;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Rendering.Universal;

public class NoiseAcceptor : MonoBehaviour
{
    [NonSerialized]public int noisecooldown=0;
    [NonSerialized]public float anger=0;
    [NonSerialized]public int fallasleeptime=0;
    public SpriteRenderer sp;

    public float threshhold;
    public float reward;
    public Sprite sleep;
    public Sprite waking;
    public Sprite awake;
    
    public virtual void Start() {
        sp = GetComponent<SpriteRenderer>();
    }

    // Update is called once per frame
    public virtual void FixedUpdate()
    {
        if (anger>=threshhold) {
            if (sp.sprite!=awake) {
                GameState state = Utilities.GetGameState();
                state.knoblevel+=reward;
                Utilities.AddScore(transform.position,(int)(reward*100*state.GetKnob()));
                Utilities.PlaySound(Utilities.GetGameState().audioSources[0], "lightswitch");
                fallasleeptime=60*50;
            }
            if (noisecooldown>0) {
                noisecooldown--;
            }
            sp.sprite=awake;
            if (fallasleeptime>0) {
                fallasleeptime--;
            } else {
                anger=0;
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
            if (anger>0) {
                sp.sprite=waking;
            }
        }
        if (GetComponent<Light2D>()) {
            GetComponent<Light2D>().enabled=anger>=threshhold;
        }
    }
}
