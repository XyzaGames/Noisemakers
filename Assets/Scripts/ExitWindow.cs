using UnityEngine;

public class ExitWindow : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (GetComponent<NoiseAcceptor>().fallasleeptime>0) {
            Destroy(gameObject);
            Utilities.LoadScene("Title Screen");
        }
        
    }
}
