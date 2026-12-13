using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;



public class Menu : MonoBehaviour
{
    public GameObject menu;
    PlayerInput _input;
    InputActionMap Player;
    InputActionMap UI;
    public GameObject soundMenu;
    public GameObject controlsMenu;
    public GameObject Inventory;

    void Start()
    {
        _input = GetComponent<PlayerInput>();
        Player = _input.actions.FindActionMap("Player");
        UI = _input.actions.FindActionMap("UI");
        menu.SetActive(false);
        controlsMenu.SetActive(false);
        soundMenu.SetActive(false);
    }
    public void Play()
    {
        Time.timeScale = 1;
        SceneManager.LoadSceneAsync(1);
    }
    public void Quit()
    {
        Time.timeScale = 1;
        SceneManager.LoadSceneAsync(0);
    }

    //these functions are both used by buttons
    public void SetSoundActive()
    {
        soundMenu.SetActive(!soundMenu.activeInHierarchy);
        controlsMenu.SetActive(false);
    }
    public void SetControlsActive()
    {
        controlsMenu.SetActive(!controlsMenu.activeInHierarchy);
        soundMenu.SetActive(false);
    }
    
    void OnMenu(InputValue value)
    {
        if(value.isPressed && !Inventory.activeInHierarchy)
        {
            menu.SetActive(!menu.activeInHierarchy);
            if (menu.activeInHierarchy)
            {
                UI.Enable();
                Player.Disable();
                Cursor.lockState = CursorLockMode.None;
                Time.timeScale = 0;
            }
            else
            {
                Player.Enable();
                UI.Disable();
                Cursor.lockState = CursorLockMode.Locked;
                Time.timeScale = 1;
            }
        }
    }

}
