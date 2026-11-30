using UnityEngine;

public enum FMODAction
{
    Play,
    Stop,
    SetParameter
}

public class MusicTrigger : MonoBehaviour
{
    public string targetTag = "Player";
    public string parameterName = "Elevation";
    public float parameterValue = 1.0f;
    public FMODAction selectedAction;
    public string eventName = "BackgroundMusic";
    public bool destroyAfterTrigger = false; 
    private bool isPlaying = false;
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag(targetTag) == false)
        {
            return;
        }

        switch (selectedAction)
        {
            case FMODAction.Play:
                if (isPlaying == true)
                {
                    Debug.Log(eventName + " spelas redan och kan inte triggas igen");
                    break;
                }
                Debug.Log("Spelaren gick in i " + eventName + " (Spelar musik)");
                isPlaying = true;
                break;

            case FMODAction.Stop:
                Debug.Log("Spelaren gick in i " + eventName + " (Stoppar musik)");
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

