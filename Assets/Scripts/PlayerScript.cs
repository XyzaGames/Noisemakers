using UnityEngine;
using System;
using UnityEngine.InputSystem;
using System.Collections.Generic;

[RequireComponent(typeof(PhysX))]
public class PlayerScript : MonoBehaviour {
    public PhysX phys;
    public SpriteRenderer sr;
    public NoiseProvider noiseProvider;


    public float speed;
    public float acceleration;
    public float jumphold=0;
    public Texture2D sheet;
    public static int character;

    public bool bubblegum=false;

    [NonSerialized]public bool dead=false;
    //0: Normal, 1: Stomp, 2:Slide, 3:Punch, 4:Walljump, 5:Hurt, 6:Dead
    public int state=0;
    [NonSerialized]public int punchtime=0;
    [NonSerialized]public int time=0;
    [NonSerialized]public float acc=0;
    [NonSerialized]public float swingvel=0;
    [NonSerialized]public int walljtime=0;
    [NonSerialized]public int hitcd=0;
    [NonSerialized]public int dangertime=0;
    public void Hit() {
        Utilities.GetGameState().knoblevel/=2;
        if (character==2) Utilities.GetGameState().knoblevel=0;
        state=5;
        phys.rigidbody.linearVelocity=new Vector2(sr.flipX?8:-8,8);
        transform.position+=new Vector3(0,0.1f,0);
        hitcd=50;
        Utilities.PlaySound(transform.position,"damage");
        Raxd("raxddangit");
    }
    public void Die() {
        Hit();
        state=6;
        Utilities.PlaySound(transform.position,"damage");
        Vector3 safe = lastsafepos[0];
        Utilities.ActionTransition(() => {
            transform.position = safe;
            phys.rigidbody.linearVelocity = Vector2.zero;
            state=0;
            Utilities.GetGameState().knoblevel=0;
            Raxd("raxdgambling");
        });
    }
    private bool[] keys = {false,false,false};
    void Start() {
        character = PlayerPrefs.GetInt("Char");
        phys = GetComponent<PhysX>();
        sr = GetComponentInChildren<SpriteRenderer>();
        noiseProvider = GetComponentInChildren<NoiseProvider>();
        for (int i=0; i<10; i++) {
            lastsafepos.Add(Vector3.zero);
        }
        sheet = Resources.Load<Texture2D>("Textures/Players/player"+character);
        Raxd("raxdgambling");
    }
    void Update() {
        keys[0] = Keyboard.current.xKey.wasPressedThisFrame || Keyboard.current.spaceKey.wasPressedThisFrame || keys[0];
        keys[1] = Keyboard.current.downArrowKey.wasPressedThisFrame || Keyboard.current.sKey.wasPressedThisFrame || keys[1];
        keys[2] = Keyboard.current.zKey.wasPressedThisFrame || Mouse.current.leftButton.wasPressedThisFrame || keys[2];
    }
    public List<Vector3> lastsafepos= new List<Vector3>{};
    // Update is called once per frame
    void FixedUpdate() {
        character = PlayerPrefs.GetInt("Char");
        Vector3 t = transform.position;
        t.x = (t.x+816)%800-16;
        transform.position = t;
        if (state!=7) sr.transform.rotation=Quaternion.identity;
        
        phys.rigidbody.bodyType=RigidbodyType2D.Dynamic;
        time++;
        Keyboard k = Keyboard.current;
        phys.rigidbody.gravityScale=2;
        phys.frictionMultiplier=1;
        Vector2 v = phys.rigidbody.linearVelocity;  
        if (!dead) {
            if (state==7) v.x=swingvel;
            if (dangertime>0) dangertime--;
            if (character==2 && dangertime>3) dangertime=3;
            acc=0;
            if (k.rightArrowKey.isPressed || k.dKey.isPressed) acc+=1;
            if (k.leftArrowKey.isPressed || k.aKey.isPressed) acc-=1;
            if (walljtime!=0 || state==5 || state==6) acc=0;
            float maxspeed = character==3?16:speed;
            float slidespeed= character==3?20:16;
            if ((sr.flipX&&v.x>0)||(!sr.flipX&&v.x<0)) slidespeed=character==3?24:20;
            if (bubblegum) maxspeed=4;

            if (acc>0 && v.x>0 && v.x<=maxspeed) phys.frictionMultiplier=0;
            if (acc<0 && v.x<0 && v.x>=-maxspeed) phys.frictionMultiplier=0;
            
            if (acc>0 && v.x<maxspeed) v.x=Math.Min(maxspeed,v.x+acc*acceleration);
            if (acc<0 && v.x>-maxspeed) v.x=Math.Max(-maxspeed,v.x+acc*acceleration);

            if (acc>0 && state!=2) sr.flipX=false;
            if (acc<0 && state!=2) sr.flipX=true;

            
            ContactFilter2D wallfilter = new();
            wallfilter.SetNormalAngle(140f,220f);
            if (sr.flipX) {
                wallfilter.SetNormalAngle(-40f,40f);
            }
            if (phys.IsGrounded() && state!=6) {
                lastsafepos.Add(transform.position);
                lastsafepos.RemoveAt(0);
                if (state==5 || state==7) state=0;
                if (bubblegum) {
                    v.x=Utilities.ApplyFriction(v.x,0.4f);
                }
                walljtime=0;
                if (state==1) {
                    state=0;
                    SummonImpact(2);
                    Utilities.PlaySound(transform.position,"land");
                    if (acc!=0) {
                        state=2;
                        v.x=acc*slidespeed;
                        Raxd("raxdbuzz");
                        v.y=-slidespeed;
                        Utilities.PlaySound(transform.position,"slide");
                    }
                };
                if (state==0)
                {
                    if (Math.Abs(v.x)>4 && keys[1]) {
                        SummonImpact(1);
                        Raxd("raxdbuzz");
                        state=2;
                        v.x=Math.Sign(v.x)*slidespeed;
                        v.y=-slidespeed;
                        Utilities.PlaySound(transform.position,"slide");
                    }
                }
                if (keys[0]) {
                    SummonImpact(1);
                    v.y+=8;
                        Raxd("raxdhit");
                    if (!bubblegum) {
                        jumphold=20;
                    } else {
                        Utilities.PlaySound(transform.position,"slime",0.5f);
                        Utilities.LoadParticle(transform.position+new Vector3(0,-0.8f,0),Vector3.zero,"Bubblegum");
                    }
                    state=0;
                    Utilities.PlaySound(transform.position,"jump");
                }
                if (state==2) {
                    dangertime=25;
                    phys.frictionMultiplier=0;
                    
                    if (Math.Abs(v.x)<3 || acc*v.x<0) state=0; 
                    if (time%5==0) Utilities.LoadParticle(transform.position+Vector3.down,Vector3.zero,"Dust");
                }
            } else if (state!=5 && state!=6)
            {
                if (phys.rigidbody.IsTouching(wallfilter)) {
                    if (state==0) state=4;
                } else {
                    if (state==4) state=0;
                }
                if (state==4) {
                    if (v.y<-2 && !bubblegum) {
                        if (time%10==0) Utilities.LoadParticle(transform.position+new Vector3(sr.flipX?-0.5f:0.5f,0.5f,0),Vector3.zero,"Dust");
                    }
                    if (acc!=0) v.y=Math.Max(v.y,-2f);
                    if (bubblegum && acc!=0) v.y=Math.Max(v.y,0);
                    if (keys[0]) {
                        SummonImpact(0.5f);
                        Raxd("raxdhit");
                        v.y=10;
                        state=0;
                        Utilities.PlaySound(transform.position,"walljump",0.5f);
                        if (!bubblegum) {
                            v.x=sr.flipX?9:-9;
                            walljtime=20;
                            sr.flipX=!sr.flipX;
                        } else {
                            Utilities.PlaySound(transform.position,"slime",0.5f);
                            Utilities.LoadParticle(transform.position+new Vector3(sr.flipX?-0.4f:0.4f,0,0),new Vector3(0,0,sr.flipX?-90:90),"Bubblegum");
                        }
                    }
                }
                if (jumphold>0) {
                    if (k.xKey.isPressed || k.spaceKey.isPressed && v.y>0) {
                        phys.rigidbody.gravityScale=0.1f;
                        jumphold--;
                    } else {
                        v.y=Math.Min(v.y,Utilities.ApplyFriction(v.y,1));
                       jumphold=0;
                    }
                }
                if (keys[1] && (state==0||state==4)) {
                    SummonImpact(1);
                    Raxd("raxdcube");
                    state=1;
                    Utilities.PlaySound(transform.position,"stomp");
                }
                if (state==2) state=0;
                if (state==1) {
                    v.y=-20;
                    v.x/=4f;
                    dangertime=25;
                }
                if (hitcd>45) state=5;
                if (state==7) {
                    phys.rigidbody.bodyType=RigidbodyType2D.Kinematic;
                    float angle = sr.transform.eulerAngles.z;
                    if (angle>180) angle-=360;
                    float dvx=v.x;
                    if (angle>0&&acc<=0) {
                        dvx-=phys.friction/-Math.Min(-1,dvx)*phys.frictionMultiplier;
                    } 
                    if (angle<0&&acc>=0) {
                        dvx+=phys.friction/Math.Max(1,dvx)*phys.frictionMultiplier;
                    }
                    if (Math.Clamp(dvx,-maxspeed,maxspeed)==dvx) v.x=dvx;
                    sr.transform.rotation=Quaternion.Euler(sr.transform.eulerAngles+new Vector3(0,0,v.x));
                    swingvel=v.x;
                    v=Vector2.zero;
                    if (keys[0]) {
                        phys.rigidbody.bodyType=RigidbodyType2D.Dynamic;
                        v.y=Math.Abs(swingvel)*0.8f;
                        v.x=swingvel;
                        swingvel=0;
                        jumphold=20;
                        state=0;
                        Utilities.PlaySound(transform.position,"jump");
                        SummonImpact(1);
                    }
                }
            }
            if (keys[2] && punchtime<-14) {
                state=3;
                punchtime=16;
                v.y=Utilities.ApplyFriction(v.y,6);
                Utilities.PlaySound(transform.position,"punch",0.6f);
                v.x+=sr.flipX?-4:4;
                SummonImpact(1);
                Raxd("raxdhit");
            }
            if (punchtime>-1000) {
                punchtime--;
            }
            if (punchtime<0 && state==3) {
                state=0;
            }
            phys.rigidbody.linearVelocity = v;
            if (state==3) {
                dangertime=25;
            }
        }
        if (hitcd>0 && state!=5 && state!=6) hitcd--;
        if (walljtime>0) walljtime--;
        for (int i=0; i<keys.Length; i++) {
            keys[i]=false;
        }
        transform.Find("StandingHitbox").GetComponent<Collider2D>().enabled=state!=2;
        transform.Find("SlidingHitbox").GetComponent<Collider2D>().enabled=state==2;
        transform.Find("StandingHitbox").GetComponent<Collider2D>().isTrigger=state==6;
        transform.Find("SlidingHitbox").GetComponent<Collider2D>().isTrigger=state==6;
        noiseProvider.radius=Utilities.GetGameState().GetKnob()/2f*charrads[character]+1;
        GameState gstate = Utilities.GetGameState();
        if (gstate.GetKnob()==0) noiseProvider.radius=0;
        if (gstate.knoblevel>12.4f && UnityEngine.Random.Range(0,3)==0) Raxd("raxdcouch");
        bubblegum=false;
    }
    public void Raxd(String sound) {
        if (character!=3) return;
        if (sound!="raxdhit" && sound!="raxdbuzz" && sound!="raxddangit") {
            if (!Utilities.GetGameState().audioSources[1].isPlaying) {
                Utilities.PlaySound(Utilities.GetGameState().audioSources[1],sound);
            }
        } else {
            Utilities.PlaySound(transform.position,sound,0.25f);
        }
    }
    private void SummonImpact(float radMult) {
        if (character!=1) return;
        GameObject obj= Instantiate(Resources.Load<GameObject>("Objects/ImpactNoise"), transform.position, Quaternion.identity);
        obj.GetComponent<ImpactNoise>().radius=Utilities.GetGameState().GetKnob()/3f*radMult+1;
    }
    private readonly float[] charrads = {1f,0.4f,1.2f,1f};
}
