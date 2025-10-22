using UnityEngine;
using UnityEngine.UI;

public class SoundPanelController : MonoBehaviour
{
    public Slider masterSlider;
    public Slider musicSlider;
    public Slider sfxSlider;

    void OnEnable() // Changed from Start() to OnEnable()
    {
        // Get reference to AudioManager and set initial values
        AudioManager audioManager = AudioManager.Instance;

        if (audioManager != null)
        {
            masterSlider.value = PlayerPrefs.GetFloat("MasterVolume", 0.25f);
            musicSlider.value = PlayerPrefs.GetFloat("MusicVolume", 0.25f);
            sfxSlider.value = PlayerPrefs.GetFloat("SFXVolume", 0.25f);

            // Add listeners
            masterSlider.onValueChanged.AddListener(audioManager.SetMasterVolume);
            musicSlider.onValueChanged.AddListener(audioManager.SetMusicVolume);
            sfxSlider.onValueChanged.AddListener(audioManager.SetSFXVolume);
        }
    }

    void OnDisable()
    {
        // Remove listeners when panel closes to prevent memory leaks
        AudioManager audioManager = AudioManager.Instance;
        if (audioManager != null)
        {
            masterSlider.onValueChanged.RemoveListener(audioManager.SetMasterVolume);
            musicSlider.onValueChanged.RemoveListener(audioManager.SetMusicVolume);
            sfxSlider.onValueChanged.RemoveListener(audioManager.SetSFXVolume);
        }
    }
}