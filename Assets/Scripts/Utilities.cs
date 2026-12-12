using System;
using UnityEngine;
using UnityEngine.Audio;

public class Utilities
{ 
    public static void AddScore(Vector3 src, int amount) {
        GetGameState().score+=amount;
        GameObject obj = UnityEngine.Object.Instantiate(Resources.Load<GameObject>("Objects/ScoreObject"), src, Quaternion.identity);
        obj.GetComponent<ScoreReward>().message=amount.ToString();
    }
    public static void LoadScene(String scenename) {
        ActionTransition(() => {
            UnityEngine.SceneManagement.SceneManager.LoadScene(scenename);
        });
    }
    public static void ActionTransition(Action action) {
        Camera cam = Camera.main;
        Vector3 pos = cam.transform.position;
        if (GameObject.Find("Transition(Clone)")) return;
        GameObject obj = UnityEngine.Object.Instantiate(Resources.Load<GameObject>("Objects/Transition"), Vector3.zero, Quaternion.identity);
        obj.GetComponent<TransitionHandler>().action=action;
    }
    public static GameState GetGameState() {
        return GameObject.Find("GameState").GetComponent<GameState>();
    }
    public static float ApplyFriction(float v,float f) {
        if (v>0) return Math.Max(0,v-f);
        if (v<0) return Math.Min(0,v+f);
        return 0;
    }
    public static Vector2 ApplyFriction(Vector2 v, float f) {
        return new Vector2(ApplyFriction(v.x,f),ApplyFriction(v.y,f));   
    }
    public static void PlaySound(AudioSource audioSource, String dir) {
        audioSource.PlayOneShot(Resources.Load<AudioClip>("Sounds/"+dir));
    }
    private static void PlayClipAtPoint(AudioClip clip, Vector3 position, float volume)
    {
        GameObject obj = new("One shot audio");
        obj.transform.position = position;
        UnityEngine.Object.DontDestroyOnLoad(obj);
        AudioSource obj2 = (AudioSource)obj.AddComponent(typeof(AudioSource));
        obj2.clip = clip;
        obj2.spatialBlend = 0f;
        obj2.volume = volume;
        obj2.outputAudioMixerGroup=Resources.Load<AudioMixer>("MusicMixer").FindMatchingGroups("Master/SFX")[0];
        obj2.ignoreListenerPause=true;
        obj2.Play();
        
        
        UnityEngine.Object.Destroy(obj, clip.length * ((1 < 0.01f) ? 0.01f : 1));
    }
    public static void PlaySound(Vector3 src, String dir) {
        Utilities.PlayClipAtPoint(Resources.Load<AudioClip>("Sounds/"+dir),src,1);
    }
    public static void PlaySound(Vector3 src, String dir, float volume) {
        Utilities.PlayClipAtPoint(Resources.Load<AudioClip>("Sounds/"+dir),src,volume);
    }
    public static void LoadParticle(Vector3 src, Vector3 dir, String id) {
        UnityEngine.Object.Instantiate(Resources.Load<GameObject>("Objects/Particles/"+id), src, Quaternion.Euler(dir));
    }
    public static void RunCollides(Collider2D cd, Action<Collider2D> callback) {
        Collider2D[] multicol = new Collider2D[64];
        cd.Overlap(ContactFilter2D.noFilter,multicol);
        for (int i=0; i<multicol.Length; i++) {
            if (multicol[i]==null) return;
            callback(multicol[i]);
        }
    }
}
