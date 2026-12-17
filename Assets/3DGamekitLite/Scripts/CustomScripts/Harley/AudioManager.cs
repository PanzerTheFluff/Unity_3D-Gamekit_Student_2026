using System;
using System.Collections;
using UnityEngine;
using FMODUnity;
using FMOD.Studio;
using UnityEngine.Serialization;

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

    public void RandomMethod(int number)
    {
        switch (number)
        {
            case 0:
                Debug.Log("First stage");
                break;
            case 1:
                Debug.Log("Second stage");
                break;
            default:
                Debug.Log("Third stage");
                break;
        }
    }
    
    [Header("Combat")] 
    [ParamRef] public string combatParam;

    public float combatWaitTime = 3f;
    public bool inCombat = false;

    public void Combat()
    {
        if (!inCombat)
        {
            RuntimeManager.StudioSystem.setParameterByName(combatParam, 1);
            StartCoroutine(CombatTimer());
            inCombat = true;
            Debug.Log("combatParam set to 1");
        }

        if (inCombat)
        {
            StopAllCoroutines();
            StartCoroutine(CombatTimer());
        }
    }

    private IEnumerator CombatTimer()
    {
        yield return new WaitForSeconds(combatWaitTime);
        RuntimeManager.StudioSystem.setParameterByName(combatParam, 0);
        inCombat = false;
        Debug.Log("combatParam set to 1");
    }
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
        if (musicName.isValid())
        {
            Stop();
            musicName.release();
            return;
        }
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
    