using System;
using UnityEngine;

public class EatDiceZone : MonoBehaviour, IDropReceiver
{
    private DiceManager _diceManager;
    private GameStateManager _gameStateManager;
    

    [SerializeField] AudioClip[] eatDieSounds;
    AudioSource _audioSource;

    private void Awake()
    {
        _diceManager = FindFirstObjectByType<DiceManager>();
        _gameStateManager = FindFirstObjectByType<GameStateManager>();
        
        _audioSource = GetComponent<AudioSource>();
    }

    bool IDropReceiver.WillingToReceiveDrop(GameObject droppedObject)
    {
        if (gameObject.TryGetComponent<DiceBehaviour>(out var die))
        {
            if (_gameStateManager.Phase != GameStateManager.GamePhase.Game)
                return false;
            
            if (die.IsFresh || die.Definition == null)
                return false;
            
            if (die.IsCocked)
                return false;
            
            return true;
        }
        // dropped item was not a die, so we dont want it
        return false;
    }
    
    bool IDropReceiver.ReceiveDrop(GameObject droppedObject)
    {
        gameObject.TryGetComponent<DiceBehaviour>(out var die);
        
        IPlayRandomAudioClip.PlayRandomAudioClip(eatDieSounds, _audioSource, 1, 1, 1);
        
        // On Destroy dice already remove themselves from the manager, so no need to do it here.
        Destroy(die.gameObject);
        
        Debug.Log("Die eaten");
        return true;
    }
    // OnDropReceived starts a counter, then the counter adds up all the dice for a frame, then next frame we count how many dice are dropped and do shit from there
}
