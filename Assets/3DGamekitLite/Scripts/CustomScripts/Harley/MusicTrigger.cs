using UnityEngine;
using FMODUnity;
using FMOD.Studio;
public enum FMODAction
{
    Play,
    Stop,
    SetParameter
}

public class MusicTrigger : MonoBehaviour
{
    public FMODUnity.EventReference MyEvent;
    public string targetTag = "Player";
    public string parameterName = "Elevation";
    public float parameterValue = 1.0f;
    public FMODAction selectedAction;
    public string eventName = "BackgroundMusic";
    public bool destroyAfterTrigger = false; 
    private bool isPlaying = false;
    
    private void OnTriggerEnter(Collider other) //när något colliderar med oss
    {
        if (other.CompareTag(targetTag) == false) //om deras tagg inte är target tag (player)
        {
            return; //inget händer
        }
        else
        switch (selectedAction) //om deras tagg är "player" gör detta:
        {
            case FMODAction.Play: //case (betyder typ "I detta fall...") gör denna FMOD action: Play
                if (isPlaying == true) //ifall FMODAction.play redan är aktiv, debugga och ta bort all progress
                {
                    Debug.Log(eventName + " spelas redan");
                    break;
                }
                else
                {
                    Debug.Log("Spelaren gick in i " + eventName + " (Spelar musik)");
                    AudioManager.Instance.Play(MyEvent);
                    isPlaying = true;
                    break;
                }
            case FMODAction.Stop:
                Debug.Log("Spelaren gick in i " + eventName + " (Stoppar musik)");
                AudioManager.Instance.Stop();
                isPlaying = false;
                break;
            case FMODAction.SetParameter:
                Debug.Log("Ändrar parameter " + parameterName + " till " + parameterValue);
                break;
        }

        if (destroyAfterTrigger == true)
        {
            Destroy(gameObject);
        }
    }
}

