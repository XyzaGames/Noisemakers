
using System;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class MainMenuBehavior : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start() {
        transform.Find("SFX").GetComponent<Slider>().value=PlayerPrefs.GetFloat("SFX",10);
        transform.Find("Music").GetComponent<Slider>().value=PlayerPrefs.GetFloat("Music",10);
    }
    public void PlayClick() {
        Utilities.PlaySound(Vector3.zero,"button");
    }
    public void AdaptiveMusic() {
        Utilities.PlaySound(Vector3.zero,"button");
        PlayerPrefs.SetInt("AdaptiveMusic",1-PlayerPrefs.GetInt("AdaptiveMusic",1));
    }
    public void Player0() {
        Utilities.PlaySound(Vector3.zero,"button");
        PlayerPrefs.SetInt("Char",0);
    }
    public void Player1() {
        Utilities.PlaySound(Vector3.zero,"button");
        PlayerPrefs.SetInt("Char",1);
    }
    public void Player2() {
        Utilities.PlaySound(Vector3.zero,"button");
        PlayerPrefs.SetInt("Char",2);
    }
    public void Player3() {
        Utilities.PlaySound(Vector3.zero,"button");
        PlayerPrefs.SetInt("Char",3);
    }
    public void StartButton() {
        Utilities.PlaySound(Vector3.zero,"button");
        Utilities.LoadScene("Level");
    }
    public void TutorialButton() {
        Utilities.PlaySound(Vector3.zero,"button");
        Utilities.LoadScene("Tutorial");
    }
    public void PlayButton() {
        Utilities.PlaySound(Vector3.zero,"button");
        Camera.main.transform.position = new Vector3(19.5f,0,-10);
    }
    public void QuitButton() {
        Utilities.PlaySound(Vector3.zero,"button");
        Application.Quit();
    }
    public void MoveCamMain() {
        Utilities.PlaySound(Vector3.zero,"button");
        Camera.main.transform.position = new Vector3(0,0,-10);
    }
    public void MoveCamSettings() {
        Utilities.PlaySound(Vector3.zero,"button");
        Camera.main.transform.position = new Vector3(-16.5f,0,-10);
    }
    public void MoveCamCredits() {
        Utilities.PlaySound(Vector3.zero,"button");
        Camera.main.transform.position = new Vector3(-16.5f,11.5f,-10);
    }
    public void ToggleCoolHat() {
        Utilities.PlaySound(Vector3.zero,"button");
        PlayerPrefs.SetInt("CoolHat",1-PlayerPrefs.GetInt("CoolHat",0));
    }
    private String[] chardescs = {
        "Follin\nStandard character, balanced traits, no special moves",
        "Brad\nHas a weaker radio, but doing actions will produce shockwaves",
        "Elise\nHas a very strong radio, but more susceptible to damage",
        "Flipnote\nThis gambling addict is a silly little fast guy who is extremely loud"
    };
    // Update is called once per frame
    void Update()
    {
        PlayerScript.character=PlayerPrefs.GetInt("Char",0);
        if (Application.isEditor) {
            if (Keyboard.current.rKey.wasPressedThisFrame && Keyboard.current.ctrlKey.isPressed) {
                Utilities.PlaySound(Vector3.zero,"damage");
                PlayerPrefs.SetInt("Highscore",0);
            }
            if (Keyboard.current.tKey.wasPressedThisFrame && Keyboard.current.ctrlKey.isPressed) {
                Utilities.PlaySound(Vector3.zero,"highscore");
                PlayerPrefs.SetInt("Highscore",800000);
            }
        }
        AudioMixer mixer = Resources.Load<AudioMixer>("MusicMixer");
        float val = PlayerPrefs.GetFloat("SFX",10)-10;
        mixer.SetFloat("SFXVol",(val==-10?-20:val)*4);
        float val2 = PlayerPrefs.GetFloat("Music",10)-10;
        mixer.SetFloat("MusicVol",(val2==-10?-17.5f:val2)*4-10);
        transform.Find("Adaptive").GetComponentInChildren<Text>().text = "Adaptive Music: " + (PlayerPrefs.GetInt("AdaptiveMusic",1)>0?"On":"Off");
        transform.Find("CharDesc").GetComponent<Text>().text = chardescs[PlayerScript.character];
        
        for (int i=0; i<4; i++) {
            GameObject obj = transform.Find("player"+i).gameObject;
            float sel = (i==PlayerScript.character)?1f:0.5f;
            obj.GetComponent<Image>().color = new(sel,sel,sel);
        }
        GameObject obj2 = transform.Find("player3").gameObject;
        obj2.GetComponent<Button>().interactable=PlayerPrefs.GetInt("Highscore",0)>=500000;
        if (PlayerPrefs.GetInt("Highscore",0)<500000) {
            obj2.GetComponent<Image>().sprite = Resources.LoadAll<Sprite>("Textures/Players/player0")[0];
            obj2.GetComponent<Image>().color = new(0,0,0,1);
            transform.Find("Unlock").gameObject.SetActive(true);
        } else {
            obj2.GetComponent<Image>().sprite = Resources.LoadAll<Sprite>("Textures/Players/player3")[0];
            transform.Find("Unlock").gameObject.SetActive(false);
        }
        transform.Find("CoolHat").gameObject.SetActive(PlayerPrefs.GetInt("Highscore",0)>=800000);
        transform.Find("CoolHat").gameObject.GetComponentInChildren<Text>().text = "Cool Hat: " + (PlayerPrefs.GetInt("CoolHat",0)>0?"On":"Off");
    }
    public void UpdateSliders() {
        PlayerPrefs.SetFloat("SFX",transform.Find("SFX").GetComponent<Slider>().value);
        PlayerPrefs.SetFloat("Music",transform.Find("Music").GetComponent<Slider>().value);
    }
}
