using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;

public class AudioManager : MonoBehaviour
{
    public static AudioManager instance;

    [SerializeField] AudioSource musicSource;
    [SerializeField] AudioSource SFXSource;

    [SerializeField] AudioMixer mixer;

    public AudioClip background;
    public AudioClip footsteps;

    private void Awake()
    {
        instance = this;
        ApplySavedVolumes();
    }

    private void Start()
    {
        musicSource.clip = background;
        musicSource.Play();
    }

    public void PlaySFX(AudioClip clip)
    {
        SFXSource.PlayOneShot(clip);
    }

    void ApplySavedVolumes()
    {
        float musicVol = PlayerPrefs.GetFloat("MusicVolume", 0.75f);
        float sfxVol = PlayerPrefs.GetFloat("SFXVolume", 0.75f);

        mixer.SetFloat("music", Mathf.Log10(Mathf.Clamp(musicVol, 0.0001f, 1f)) * 20);
        mixer.SetFloat("sfx", Mathf.Log10(Mathf.Clamp(sfxVol, 0.0001f, 1f)) * 20);
    }
}
