using UnityEngine;

public class MaterialUpdate : MonoBehaviour
{
    Material mat;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        mat = GetComponent<Renderer>().material;
    }

    // Update is called once per frame
    void Update()
    {
        mat.SetFloat("_UnscaledTime", Time.unscaledTime);
    }
}
