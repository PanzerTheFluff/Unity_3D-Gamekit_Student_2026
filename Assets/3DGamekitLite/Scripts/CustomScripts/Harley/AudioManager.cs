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
    public bool isPlaying = false;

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

    public void Update()
    {
        if(isPlaying == true)
        {
            Debug.Log("nu borde musik spelas");
            Play();
            isPlaying = false;
        }
    }

    public void Play()
    {
            Debug.Log("mp.3 spelas up");
    }
    
}
    