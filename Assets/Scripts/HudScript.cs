
using System;
using System.Text;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.UI;

public class HudScript : MonoBehaviour
{
    public int prevknob=1;
    public int scoreinterp=0;
    GameObject knobObject;
    Texture2D sheet;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        sheet=Resources.Load<Texture2D>("Textures/UI/knobs");
        knobObject= transform.Find("Knob").gameObject;
    }
    void FixedUpdate() {
        int knob = Utilities.GetGameState().GetKnob();
        knobObject.transform.localScale=(knobObject.transform.localScale-new Vector3(1,1,1))/1.1f+new Vector3(1,1,1);
        if (prevknob!=knob) {
            knobObject.transform.localScale=new Vector3(1.3f,1.3f,1f);
            Utilities.PlaySound(new Vector3(0,0,0),prevknob>knob?"knobdown":(knob==11?"knobmax":"knobup"),0.5f);
        }
        prevknob=knob;
        for (int i=0;i<=Math.Abs(Utilities.GetGameState().score-scoreinterp)/10;i++) {
            scoreinterp+=Math.Sign(Utilities.GetGameState().score-scoreinterp);
        }
        transform.Find("Score").GetComponent<Text>().text=(scoreinterp+1000000000).ToString().Substring(1,9);
        int time = Utilities.GetGameState().time;
        StringBuilder strb = new();
        strb.Append(((time/3000)+100).ToString().Substring(1,2));
        strb.Append(":");
        strb.Append(((time/50)%60+100).ToString().Substring(1,2));
        strb.Append(":");
        strb.Append(((time*2)%100+100).ToString().Substring(1,2));
        transform.Find("Time").GetComponent<Text>().text=strb.ToString();
    }
    // Update is called once per frame
    void Update()
    {
        int knob = Utilities.GetGameState().GetKnob();
        Sprite sprite = Sprite.Create(sheet, new Rect((knob%4)*48,96-(knob/4)*48,48,48), new Vector2(0.5f,0.5f), 16);
        knobObject.GetComponent<UnityEngine.UI.Image>().sprite=sprite;
    }
}
