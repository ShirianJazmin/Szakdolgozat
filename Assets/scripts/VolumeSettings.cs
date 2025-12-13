using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public class VolumeSettings : MonoBehaviour
{
    [SerializeField] AudioMixer MyMixer;

    [SerializeField] Slider MusicSlider;
    [SerializeField] Slider PauseMusicSlider;

    [SerializeField] Slider SFXSlider;
    [SerializeField] Slider PauseSFXSlider;

    void Start()
    {
        float savedMusic = PlayerPrefs.GetFloat("MusicVolume", 0.75f);
        float savedSFX = PlayerPrefs.GetFloat("SFXVolume", 0.75f);

        if (MusicSlider) MusicSlider.value = savedMusic;
        if (PauseMusicSlider) PauseMusicSlider.value = savedMusic;

        if (SFXSlider) SFXSlider.value = savedSFX;
        if (PauseSFXSlider) PauseSFXSlider.value = savedSFX;

        MyMixer.SetFloat("music", Mathf.Log10(savedMusic) * 20);
        MyMixer.SetFloat("sfx", Mathf.Log10(savedSFX) * 20);
    }

    public void SetMusicVolume()
    {
        float v = GetActiveMusicSliderValue();
        PlayerPrefs.SetFloat("MusicVolume", v);
        MyMixer.SetFloat("music", Mathf.Log10(v) * 20);
    }

    public void SetSFXVolume()
    {
        float v = GetActiveSFXSliderValue();
        PlayerPrefs.SetFloat("SFXVolume", v);
        MyMixer.SetFloat("sfx", Mathf.Log10(v) * 20);
    }

    private float GetActiveMusicSliderValue()
    {
        if (MusicSlider) return MusicSlider.value;
        if (PauseMusicSlider) return PauseMusicSlider.value;
        return 0.75f;
    }

    private float GetActiveSFXSliderValue()
    {
        if (SFXSlider) return SFXSlider.value;
        if (PauseSFXSlider) return PauseSFXSlider.value;
        return 0.75f;
    }
}
