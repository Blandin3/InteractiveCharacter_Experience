using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Audio;

public class InGameVolume : MonoBehaviour
{
    [SerializeField] private AudioMixer Mixer;
    [SerializeField] private Slider slider;
    private const string BGM_VOLUME_KEY = "BGMVolume";
    private const float VOLUME_MIN_DB = -80f;
    private const float VOLUME_MAX_DB = 0f;
    public Toggle toggle;

    private void Start()
    {
        float bgmVolume = PlayerPrefs.GetFloat(BGM_VOLUME_KEY, 1f);
        slider.value = bgmVolume;
    }

    public void handleVolumeChange()
    {
        float volume = slider.value;
        if (volume <= 0)
            volume = VOLUME_MIN_DB;
        else
        {
            volume = Mathf.Lerp(VOLUME_MIN_DB, VOLUME_MAX_DB, volume);
        }
        Mixer.SetFloat("BGMVolume", volume);
        PlayerPrefs.SetFloat(BGM_VOLUME_KEY, slider.value);
        PlayerPrefs.Save();
    }

    public void handleSoundChange()
    {
        Debug.Log("Triggered");
        Mixer.SetFloat("MasterVolume",  toggle.isOn ? VOLUME_MAX_DB : VOLUME_MIN_DB);
    }
}
