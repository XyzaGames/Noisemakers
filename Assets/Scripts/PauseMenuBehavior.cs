using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class PauseMenuBehavior : MonoBehaviour
{
    bool paused = false;
    CanvasGroup pause;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        pause = GetComponent<CanvasGroup>();
    }
    public void PlayClick() {
        Utilities.PlaySound(Vector3.zero,"button");
    }
    public void TogglePause() {
        paused=!paused;
    }
    public void RestartLevel() {
        Utilities.PlaySound(Vector3.zero,"button");
        Utilities.LoadScene(gameObject.scene.name);
    }
    public void Quit() {
        Utilities.PlaySound(Vector3.zero,"button");
        if (SceneManager.GetActiveScene().name=="Tutorial") {
            Utilities.LoadScene("Title Screen"); 
        } else {
            Utilities.GetGameState().time=0;
        }
    }
    // Update is called once per frame
    void Update()
    {
        if (Utilities.GetGameState().time==0) paused=false;
        if (Keyboard.current.escapeKey.wasPressedThisFrame || Keyboard.current.enterKey.wasPressedThisFrame) {
            TogglePause();
        }
        Time.timeScale= paused||Utilities.GetGameState().time==0 ? 0 : 1;
        if (paused) {
            pause.alpha+=3*Time.unscaledDeltaTime;
        } else {
            pause.alpha-=3*Time.unscaledDeltaTime;
        }
        pause.alpha=Math.Clamp(pause.alpha,0,1);
        pause.interactable=pause.alpha>0;
    }
}
