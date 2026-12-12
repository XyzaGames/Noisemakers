using System;
using UnityEngine;
using UnityEngine.UI;

public class GameEndScript : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        wintime=0;
        oldtime=0;
        slerp=0;
        GetComponent<CanvasGroup>().interactable=false;
        GetComponent<CanvasGroup>().alpha=0;
    }
    float slerp=0;
    float wintime=0;
    float oldtime=0;
    // Update is called once per frame
    public void Quit() {
        Utilities.PlaySound(Vector3.zero,"button");
        if (JohnMusicScript.score>=800000) {
            Utilities.LoadScene("SecretScene");
        } else {
            Utilities.LoadScene("Title Screen");
        }
    }
    void Update()
    {
        if (Utilities.GetGameState().time==0) {
            if (slerp==0) {
                Utilities.PlaySound(Vector3.zero,"timeup");
            }
            slerp=slerp+1*Time.unscaledDeltaTime;
            slerp = Math.Min(slerp,1);
            GetComponent<CanvasGroup>().alpha=slerp;
            if (slerp==1) {
                if (wintime>0 && oldtime<=0) {
                    GameObject obj = transform.Find("Score").gameObject;
                    obj.transform.localScale = new(2f,2f);
                    obj.GetComponent<Text>().enabled=true;
                    obj.GetComponent<Text>().text="Score:\n"+Utilities.GetGameState().score;
                    JohnMusicScript.score = Utilities.GetGameState().score;
                    Utilities.PlaySound(Vector3.zero,"menubang");
                }
                if (wintime>40 && oldtime<=40) {
                    GameObject obj = transform.Find("Highscore").gameObject;
                    obj.transform.localScale = new(2f,2f);
                    obj.GetComponent<Text>().enabled=true;
                    obj.GetComponent<Text>().text="High Score:\n"+PlayerPrefs.GetInt("Highscore",0);
                    Utilities.PlaySound(Vector3.zero,"menubang");
                }
                if (wintime>80 && oldtime<=80 && PlayerPrefs.GetInt("Highscore",0)<Utilities.GetGameState().score) {
                    GameObject obj = transform.Find("Record").gameObject;
                    obj.transform.localScale = new(2f,2f);
                    obj.GetComponent<Text>().enabled=true;
                    PlayerPrefs.SetInt("Highscore",Utilities.GetGameState().score);
                    Utilities.PlaySound(Vector3.zero,"highscore");
                    GameObject obj2 = transform.Find("Highscore").gameObject;
                    obj2.transform.localScale = new(2f,2f);
                    obj2.GetComponent<Text>().text="High Score:\n"+PlayerPrefs.GetInt("Highscore",0);
                    Utilities.PlaySound(Vector3.zero,"menubang");
                }
                if (wintime>80) {
                    GetComponent<CanvasGroup>().interactable=true;
                    GetComponent<CanvasGroup>().blocksRaycasts=true;
                }
                oldtime=wintime;
                wintime+=50*Time.unscaledDeltaTime;
            }
        }
    }
}
