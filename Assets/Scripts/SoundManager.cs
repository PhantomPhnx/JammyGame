using UnityEngine;
using UnityEngine.Audio;

public class SoundManager : MonoBehaviour
{
    public static SoundManager instance;

    [SerializeField] AudioSource soundObj;
    [SerializeField] AudioMixer mixer;

    void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
    } 

    public void SetMasterVolume(float level)
    {
        mixer.SetFloat("Master Vol", Mathf.Log10(level) * 20f);
    }
    public void SetMusicVolume(float level)
    {
        mixer.SetFloat("Music Vol", Mathf.Log10(level) * 20f);
        
    }
    public void SetSFXVolume(float level)
    {
        mixer.SetFloat("Sfx Vol", Mathf.Log10(level) * 20f);
        
    }

    public void PlaySound(AudioClip clip, Transform spawn, float volume)
    {
        AudioSource source = Instantiate(soundObj, spawn.position, Quaternion.identity);

        source.clip = clip;

        source.volume = volume;

        source.Play();

        float length = source.clip.length;

        Destroy(source.gameObject, length);
    }
}
