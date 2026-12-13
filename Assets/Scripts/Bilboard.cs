using UnityEngine;


public class Bilboard : MonoBehaviour
{
    public Transform cam;

    void LateUpdate()
    {
        cam = GameObject.FindGameObjectWithTag("MainCamera").transform;
        transform.LookAt(transform.position + cam.forward);
    }
}
