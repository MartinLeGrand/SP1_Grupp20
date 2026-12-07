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

    public bool OnDropReceived(DiceBehaviour die)
    {
        if (_gameStateManager.Phase != GameStateManager.GamePhase.Game)
            return false;
            
        if (die.IsFresh)
            return false;
        
        if (die.IsCocked)
            return false;
        
        IPlayRandomAudioClip.PlayRandomAudioClip(eatDieSounds, _audioSource, 1, 1, 1);
        // On Destroy dice already remove themselves from the manager, so no need to do it here.
        Destroy(die.gameObject);
        
        Debug.Log("Die eaten");
        return true;
    }
    // OnDropReceived starts a counter, then the counter adds up all the dice for a frame, then next frame we count how many dice are dropped and do shit from there
}
