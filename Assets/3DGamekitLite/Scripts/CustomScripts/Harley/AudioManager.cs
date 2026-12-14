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

    [Header("Game Over")]
    public FMODUnity.EventReference gameOverStinger;

    [Header("Background music")] 
    public FMODUnity.EventReference zone1;
    public FMODUnity.EventReference zone2;
    public FMODUnity.EventReference zone3;
    public FMODUnity.EventReference zone4;
    public FMODUnity.EventReference zone5;

    [Header("Boss")] 
    public FMODUnity.EventReference bossTheme;

    public int bossStageValue;
    public string bossParamName;

    [Header("Combat")] 
    public FMODUnity.EventReference combo;
    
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
    
    public void PlayGameOverStinger()
    {
        RuntimeManager.PlayOneShot(gameOverStinger);

        GameObject boss = GameObject.Find("Grenadier");
        Debug.Log("Boss " + boss);
        
    }

    public void PlayBoss()
    {
        RuntimeManager.CreateInstance(bossTheme);
        Debug.Log("playing boss theme");
    }
    
    public void IncrementBossStage()
    {
        bossStageValue++;
        //combatInstance.setParamaterByName(bossParamName, bossStageValue);
    }

    public void ResetBossStageValue()
    {
        
    }
    //reset bossStageValue
    
}
    