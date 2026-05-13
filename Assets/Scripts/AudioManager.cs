using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

public class AudioManager : MonoBehaviour
{
    public static AudioManager instance;
    public Sounds[] sounds;
    public AudioSource background;
    private void Awake()
    {
        if (instance == null)
            instance = this;
        else
        {
            Destroy(gameObject);
            return;
        }
        DontDestroyOnLoad(gameObject);
        InitializeSounds();
    }

    public void InitializeSounds()
    {
        foreach (Sounds s in sounds)
        {
            s.audioSource = gameObject.AddComponent<AudioSource>();
            s.audioSource.clip = s.clip;
            s.audioSource.pitch = s.pitch;
            s.audioSource.outputAudioMixerGroup = s.mixerGroup;
            s.audioSource.loop = s.loop;
        }
    }



    public void Play(string name)
    {
        Sounds s = Array.Find(sounds, sound => sound.name == name);
        if (s ==  null)
        {
            Debug.LogWarning("Sound" + name + " Is not Found");
            return;
        }
        s.audioSource.Play();
    }

    public void PauseAll()
    {
        background.Pause();
        foreach(var sound in sounds)
        {
            if (sound.audioSource.isPlaying)
                sound.audioSource.Pause();
        }
    }

    public void UnPauseAll()
    {
        background.UnPause();
        foreach(var sound in sounds)
        {
            if (sound.audioSource.clip != null)
                sound.audioSource.UnPause();
        }
    }

    public void Stop(string name)
    {
        Sounds s = Array.Find(sounds, sound => sound.name == name);
        if (s == null)
        {
            Debug.LogWarning("Sound " + name + " is not found");
            return;
        }
        s.audioSource.Stop();
    }

    public void StopAll()
    {
        foreach (Sounds s in sounds)
        {
            s.audioSource.Stop();
        }
    }

}
