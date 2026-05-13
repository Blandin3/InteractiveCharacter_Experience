using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.Audio;

public class OptionsMenu : MonoBehaviour
{
    [Header("Audio Controls")]
    public AudioMixer audioMixer;
    public Slider masterVolumeSlider;
    public Slider bgmVolumeSlider;
    public Slider sfxVolumeSlider;
    public Toggle soundToggle;
    public Toggle muteToggle;
    private string previousScene;

    private const float VOLUME_MIN_DB = -80f;
    private const float VOLUME_MAX_DB = 0f;
    private const string MASTER_VOLUME_KEY = "MasterVolume";
    private const string BGM_VOLUME_KEY = "BGMVolume";
    private const string SFX_VOLUME_KEY = "SFXVolume";
    private float lastNonMutedVolume;

    private void Start()
    {
        previousScene = PlayerPrefs.GetString("Previous", "MainMenu");
        float masterVolume = PlayerPrefs.GetFloat(MASTER_VOLUME_KEY, 1f);
        float bgmVolume = PlayerPrefs.GetFloat(BGM_VOLUME_KEY, 1f);
        float sfxVolume = PlayerPrefs.GetFloat(SFX_VOLUME_KEY, 1f);

        masterVolumeSlider.value = masterVolume;
        bgmVolumeSlider.value = bgmVolume;
        sfxVolumeSlider.value = sfxVolume;

        masterVolumeSlider.onValueChanged.AddListener(SetMasterVolume);
        bgmVolumeSlider.onValueChanged.AddListener(SetBGMVolume);
        sfxVolumeSlider.onValueChanged.AddListener(SetSFXVolume);

        soundToggle.isOn = PlayerPrefs.GetInt("SoundEnabled", 1) == 1;
        soundToggle.onValueChanged.AddListener(ToggleSound);

        muteToggle.onValueChanged.AddListener(ToggleMute);

        SetMasterVolume(masterVolume);
        SetBGMVolume(bgmVolume);
        SetSFXVolume(sfxVolume);
    }

    private void SetMasterVolume(float value)
    {
        lastNonMutedVolume = value;
        float dbVal = value <= 0 ? VOLUME_MIN_DB : Mathf.Lerp(VOLUME_MIN_DB, VOLUME_MAX_DB, value);
        audioMixer.SetFloat("MasterVolume", dbVal);
        PlayerPrefs.SetFloat(MASTER_VOLUME_KEY, value);
    }

    private void SetBGMVolume(float value)
    {
        float dbVal = value <= 0 ? VOLUME_MIN_DB : Mathf.Lerp(VOLUME_MIN_DB, VOLUME_MAX_DB, value);
        audioMixer.SetFloat("BGMVolume", dbVal);
        PlayerPrefs.SetFloat(BGM_VOLUME_KEY, value);
    }

    private void SetSFXVolume(float value)
    {
        float dbVal = value <= 0 ? VOLUME_MIN_DB : Mathf.Lerp(VOLUME_MIN_DB, VOLUME_MAX_DB, value);
        audioMixer.SetFloat("SFXVolume", dbVal);
        PlayerPrefs.SetFloat(SFX_VOLUME_KEY, value);
    }

    private void ToggleSound(bool isOn)
    {
        PlayerPrefs.SetInt("SoundEnabled", isOn ? 1 : 0);
        audioMixer.SetFloat("MasterVolume", isOn ? VOLUME_MAX_DB : VOLUME_MIN_DB);
    }

    private void ToggleMute(bool isMuted)
    {
        if (isMuted)
        {
            audioMixer.GetFloat("MasterVolume", out float currentVolume);
            lastNonMutedVolume = currentVolume;

            audioMixer.SetFloat("MasterVolume", VOLUME_MIN_DB);
        }
        else
        {
            SetMasterVolume(lastNonMutedVolume);
        }
    }

    public void Apply()
    {
        PlayerPrefs.Save();
    }

    public void Back()
    {
        float savedVolume = PlayerPrefs.GetFloat(BGM_VOLUME_KEY, 1f);
        float savedSFXVolume = PlayerPrefs.GetFloat(SFX_VOLUME_KEY, 1f);
        SetBGMVolume(savedVolume);
        SetSFXVolume(savedSFXVolume);
        SceneManager.LoadScene(previousScene);
    }
}