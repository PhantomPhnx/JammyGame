using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using TMPro;

public class DamagePopup : MonoBehaviour
{
    public TMP_Text textMesh;
    Color color;
    public Color weakColor;
    public Color strongColor;
    Vector3 moveVector;
    void Awake()
    {
        color = textMesh.color;
    }
    public void Setup(float damageAmount, float health)
    {
        string text = damageAmount.ToString("F1");
        float value = float.Parse(text);
        textMesh.text = value.ToString();
        
        textMesh.fontSize = 40;

        if (damageAmount > (health/2))
        {
            color = (color + strongColor) / 2;
        }
        else
        {
            color = (color + weakColor) / 2;
        }
    
        dtimer = dtimermax;
        textMesh.color = color;

        moveVector = new Vector3(Random.Range(-1f, 1f),Random.Range(1f, 3f)) * 10f;
    }

    const float dtimermax = 1f;
    float dtimer;
    void Update()
    {
        transform.position += moveVector * Time.deltaTime;
        moveVector -= moveVector * 8f * Time.deltaTime;

        if (dtimer > dtimermax / 2)
        {
            float incsamount = 0.3f;
            transform.localScale += Vector3.one * incsamount * Time.deltaTime;
        }
        else
        {
            float decsamount = 0.5f;
            transform.localScale -= Vector3.one * decsamount * Time.deltaTime;
        }
        dtimer -= Time.deltaTime;
        if (dtimer <= 0)
        {
            float dspeed = 5f;
            color.a -= dspeed * Time.deltaTime;
            textMesh.color = color;
        }
        if (color.a < 0)
        {
            Destroy(gameObject);
        }
    }
}
