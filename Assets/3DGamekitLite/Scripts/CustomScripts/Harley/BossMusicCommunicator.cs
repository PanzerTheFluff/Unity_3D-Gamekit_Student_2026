using UnityEngine;

public class BossMusicCommunicator : MonoBehaviour
{
    public int myNumber = 0;

    //private MyEnum myEnum;

    public void MyMethod()
    {
        AudioManager.Instance.RandomMethod(myNumber);
    }
}
