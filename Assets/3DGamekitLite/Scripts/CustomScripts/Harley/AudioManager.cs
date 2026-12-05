using System;
using UnityEngine;
using FMODUnity;
using FMOD.Studio;

public class AudioManager : MonoBehaviour
{
    public enum FMODAction
     {
         Play,
         Stop,
         SetParameter,
         Stinger,
         Pause
     }
    public static AudioManager Instance;
    [SerializeField] private EventInstance musicName;
    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this);
        }
        else
        {
            {
                Instance = this;
            }
            DontDestroyOnLoad(gameObject);
        }
    }
    public void Play(EventReference MyEvent)
    {
        musicName = RuntimeManager.CreateInstance(MyEvent);
        musicName.start();
        Debug.Log("mp.3 spelas up");
    }

    public void Stop()
    {
        musicName.stop(FMOD.Studio.STOP_MODE.ALLOWFADEOUT);
        Debug.Log("Stoppar musik");
    }
    
}
    