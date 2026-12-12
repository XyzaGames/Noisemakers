using UnityEngine;
using Unity.Cinemachine;

public class Parallax : MonoBehaviour
{
    public float parallax = 0.5f;  
    Vector3 lastCamPos;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void LateUpdate() {
        Transform cam = Camera.main.transform;
        Vector3 delta = cam.position - lastCamPos;
        transform.position += new Vector3(delta.x * parallax, delta.y * parallax, 0f);
        lastCamPos = cam.position;
    }
}
