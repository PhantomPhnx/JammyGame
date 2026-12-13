using System.Collections;
using System.Collections.Generic;
using UnityEngine.InputSystem;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.UIElements.Experimental;

public class CameraScript : MonoBehaviour
{
    public GameObject cam;
    public float SensX = 10f;
    public float SensY = 7f;
    Vector2 look;
    float mouseX;
    float mouseY;
    public Transform pb;
    float xRot = 0f;

    public Slider xSlider;
    public Slider ySlider;
    public TMP_Text xText;
    public TMP_Text yText;
    public GameObject Menu;

    

    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        xText.text = SensX.ToString();
        yText.text = SensY.ToString();
    }
    void OnLook(InputValue value)
    {
        look = value.Get<Vector2>();
        mouseX = look.x * SensX/100;
        mouseY = look.y * SensY/100;
    }
    
    void Update()
    {
        if (Menu.activeInHierarchy)
        {
            xText.text = SensX.ToString("F1");
            yText.text = SensY.ToString("F1");
            SensX = xSlider.value;
            SensY = ySlider.value;
        }
        xRot -= mouseY;
        
        xRot = Mathf.Clamp(xRot, -85, 85);    

        cam.transform.localRotation = Quaternion.Euler(xRot, 0f, 0f);
        pb.Rotate(Vector3.up * mouseX);
    }
    
}
