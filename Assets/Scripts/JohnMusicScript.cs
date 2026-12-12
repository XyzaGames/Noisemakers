using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class JohnMusicScript : MonoBehaviour
{
    Text text;
    Image image;
    public static int score=0;
    int acc = 0;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        image = GetComponentInChildren<Image>();
        text = GetComponentInChildren<Text>();
        acc=0;
    }
    private readonly String[] dialogue = {
        " points huh?",
        "Not bad kid. Pretty good job making some noise.",
        "Yep, it's real, you're standing next to the ledgendary John Music.",
        "Uhhh...",
        "Yeah congradulations, go in peace, uhh and make some noise!",
        "...",
        "Oh you wanted some sort of reward?",
        "Uhhh... let's see...",
        "Oh, you can take this cool hat.",
        "You can go now, bye."
    };
    // Update is called once per frame
    void Update()
    {
        if (acc>9) return;
        if (acc==0) {
            text.text = score+dialogue[acc];
        } else {
            text.text = dialogue[acc];
        }
        image.sprite = Resources.LoadAll<Sprite>("Textures/Misc/JohnMusic")[acc];
        if (Keyboard.current.spaceKey.wasPressedThisFrame || Keyboard.current.enterKey.wasPressedThisFrame) {
            acc++;
            if (acc==9) Utilities.LoadScene("Title Screen");
            Utilities.PlaySound(new Vector3(0,0,0),"knobup",0.5f);
            PlayerPrefs.SetInt("CoolHat",1);
        }
    }
}
