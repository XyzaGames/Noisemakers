using UnityEngine;

public class ScaleLimiter : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }
    float acc;
    // Update is called once per frame
    void Update()
    {
        acc+=Time.unscaledDeltaTime;
        while (acc>1/50f) {
            acc-=1/50f;
            transform.localScale = (transform.localScale-new Vector3(1,1,1))/1.1f+new Vector3(1,1,1);
        }
    }
}
