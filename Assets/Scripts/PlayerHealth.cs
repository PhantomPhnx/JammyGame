using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.UI;
using TMPro;
public class PlayerHealth : MonoBehaviour
{
    public float maxHealth = 100;
    public float baseHealth = 100;
    public float currentHealth;
    public float healthRegenRate = 1f;
    public float baseRegenRate = 1f;
    float healthRegenTimer = 0f;
    float healthRegenDelay = 5f;
    public Slider healthSlider;
    public Gradient healthGradient;
    public Image fill;
    public HelmetLogic hL;
    public float iFrames;
    float iframes;
    public bool damaged;
    bool isDead;
    public TextMeshProUGUI waveCount;
    public TextMeshProUGUI roundCount;
    public GameObject DeathScreen;
    Color color = new Color(1,1,1,0);
    public TMP_Text deathText;
    public bool godMode;
    public GameObject restart;
    public GameObject quit;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        currentHealth = maxHealth;
        maxHealth = baseHealth;
    }

    public void EquipHelmet(HelmetLogic Helm)
    {
        hL = Helm;
        maxHealth = baseHealth * (hL.healthBonusPercent/100);
    }

    void Update()
    {
        if (hL == null)
        {
            maxHealth = baseHealth;
        }
        if (damaged)
        {
            iframes -= Time.deltaTime;
            if (iframes <=0)
            {
                damaged = false;
            }
        }
        fill.color = healthGradient.Evaluate(currentHealth / maxHealth);
        healthSlider.maxValue = maxHealth;
        healthSlider.value = currentHealth;


        if (currentHealth < maxHealth)
        {
            healthRegenTimer += Time.deltaTime;
            if (healthRegenTimer >= healthRegenDelay)
            {
                currentHealth += healthRegenRate * Time.deltaTime;
                currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);
            }
        }
        else
        {
            healthRegenTimer = 0f;
        }
        if (currentHealth > maxHealth)
        {
            currentHealth = maxHealth;
        }

        waveCount.text  = "Wave: " + (spawnManager.instance.wave - 1);
        roundCount.text = "Round: " + spawnManager.instance.round;

        if (isDead)
        {
            GetComponent<CameraScript>().enabled = false;
            GetComponent<Shotgun>().enabled = false;
            GetComponent<MovementScript>().enabled = false;
            Cursor.lockState = CursorLockMode.None;
            color.a += (Time.unscaledDeltaTime/7);
            if (Time.timeScale>0)
            {
                Time.timeScale -= Time.deltaTime;
            }
            deathText.color = color;
            if (color.a > 0.5)
            {
                restart.SetActive(true);
            }
            if (color.a > 0.7)
            {
                quit.SetActive(true);
            }
        }
        else
        {
            restart.SetActive(false);
            quit.SetActive(false);
        }

    }
    // Update is called once per frame
    public void TakeDamage(float damage)
    {
        if (!damaged)
        {
            currentHealth -= damage;
            iframes = iFrames;
            damaged = true;
            if (currentHealth <= 0 && !isDead && !godMode)
            {
                isDead = true;
                DeathScreen.SetActive(true);
            }
        }
    }
}
