using UnityEngine;
using UnityEngine.Events;

public class RoundManager : MonoBehaviour
{
    private int RoundType;
    
    public UnityEvent StartShop;
    public UnityEvent StartDialogue;
    public UnityEvent StartBattle;

    public void SetRoundType(int round)
    {
        RoundType = round;
    }
    
    void FixedUpdate()
    {
        if (RoundType == 1)
        {
            StartBattle.Invoke();
            RoundType = 0;
            Debug.Log("Started Battle round");
        }
        else if (RoundType == 2)
        {
            StartShop.Invoke();
            RoundType = 0;
        }
        else if (RoundType == 3)
        {
            StartDialogue.Invoke();
            RoundType = 0;
        }
    }
}
