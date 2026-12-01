using System;
using UnityEngine;

public class EatDiceZone : MonoBehaviour, IDropReceiver
{
    private DiceManager _diceManager;

    private void Awake()
    {
        _diceManager = FindFirstObjectByType<DiceManager>();
    }

    public bool OnDropReceived(DiceBehaviour die)
    {
        if (die.IsFresh)
            return false;
        
        if (die.IsCocked)
            return false;
        
        
        // On Destroy dice already remove themselves from the manager, so no need to do it here.
        Destroy(die.gameObject);
        
        Debug.Log("Die eaten");
        return true;
    }
}
