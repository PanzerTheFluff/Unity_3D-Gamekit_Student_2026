using UnityEngine;
using System.Collections.Generic;
using FMOD.Studio;
using FMODUnity;

public class WS4 : MonoBehaviour
{

    public static WS4 Instance;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this.gameObject);
        }
    }
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public int CoolMethod()
    {
        return 5;
    }
}
