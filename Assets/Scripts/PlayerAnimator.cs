using UnityEngine;
using System;
using UnityEngine.InputSystem;
using Unity.VisualScripting;

[RequireComponent(typeof(PlayerScript))]
public class PlayerAnimator : MonoBehaviour {
    public PlayerScript p;
    public void Start() {
        p = GetComponent<PlayerScript>();
        hatsheet = Resources.Load<Texture2D>("Textures/Players/coolhat");
    }
    private Texture2D hatsheet;
    private int prevstate=0;
    private float runacc=0;
    public void FixedUpdate() {
        int spx=0;
        int spy=0;
        
        Vector3 scale = new Vector3(1,1,1);
        Vector2 v = p.phys.rigidbody.linearVelocity;  
        if (p.phys.IsGrounded()) {
            spx=(int)Math.Floor(p.time/20f)%2;
            if (Math.Abs(v.x)>0.1 && p.state==0) {
                spy=1;
                spx=(int)Math.Floor(runacc);
                runacc+=Math.Abs(v.x)*0.02f;
                runacc%=6;
            } else {
                runacc=0;
            }
            if (p.state==2) {
                spx=6+(int)Math.Floor(p.time/5f)%2;
            }
        } else {
            float vysquish = Math.Clamp(v.y,-12,12);
            scale.x+=(float)Math.Pow(vysquish,2f)*0.002f*Math.Sign(vysquish);
            scale.y+=(float)Math.Pow(vysquish,2f)*-0.002f*Math.Sign(vysquish);
            if (v.y>0) {
                spx=2;
            } else {
                spx=3;
            }
            if (p.state==1) {
                spx=4+(int)Math.Floor(p.time/5f)%2;
            }
            if (p.state==4 && v.y<0 && p.acc!=0) {
                spx=4+(int)Math.Floor(p.time/20f)%2;
                spy=2;
            }
        }
        if (p.punchtime>0) {
            spy=2;
            spx=(int)Math.Min(3f,4.5f-p.punchtime/4f);
        }
        if (p.state==5 || p.state==6) {
            spy=1;
            spx=6;
        }
        if (p.state==7) {
            spy=2;
            spx=6;
        }
        SpriteRenderer coolhat = transform.Find("Sprite").Find("CoolHat").gameObject.GetComponent<SpriteRenderer>();
        coolhat.enabled = PlayerPrefs.GetInt("CoolHat")>0;
        p.sr.transform.localScale=scale;
        Sprite sprite = Sprite.Create(p.sheet, new Rect(spx*32,p.sheet.height-spy*32-32,32,32), new Vector2(0.5f,p.state==7?1f:0.5f),16);
        p.sr.sprite = sprite;
        Sprite sprite2 = Sprite.Create(hatsheet, new Rect(spx*32,p.sheet.height-spy*32-32,32,32), new Vector2(0.5f,p.state==7?1f:0.5f),16);
        coolhat.sprite = sprite2;
        coolhat.flipX = p.sr.flipX;
        Vector3 hatpos = Vector3.zero;
        if (PlayerScript.character==3 && (p.state==0 || p.state==4 || p.state==3)) {
            hatpos.x+=coolhat.flipX?-0.2f:0.2f;
            hatpos.y+=0.1f;
        }
        coolhat.transform.localPosition = hatpos;

        prevstate = p.state;
    }
}