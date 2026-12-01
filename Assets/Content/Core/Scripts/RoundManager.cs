using System;
using UnityEngine;
using UnityEngine.Events;

public class RoundManager : MonoBehaviour
{
    public enum RoundPhase
    {
        Cheated,
        Start,
        Game,
        Submit,
        Incorrect,
        Correct,
    }
    
    private RoundPhase _roundPhase;
    private int _round;
    private TargetManager _targetManager;
    private RevolverSystem  _revolverSystem;
    private DiceManager _diceManager;
    private GameStateManager _gameStateManager;

    // ReadOnly GamePhase for reading outside of this script
    public RoundPhase Phase => _roundPhase;
    
    void Awake()
    {
        _targetManager = FindFirstObjectByType<TargetManager>();
        _revolverSystem = FindFirstObjectByType<RevolverSystem>();
        _diceManager = FindFirstObjectByType<DiceManager>();
        _gameStateManager = FindFirstObjectByType<GameStateManager>();
    }
    
    // allows other scripts to set the state of the round
    public void SetPhase(RoundPhase phase)
    {      
        // this stops the state changing when the GameManager is not in this phase (so state will end in Correct right now
        if (_gameStateManager.Phase != GameStateManager.GamePhase.Game)
        {
            Debug.LogWarning($"Only when in the gamephase game can you set the round phase to anything");
            return;
        }
        SetRoundPhase(phase);
    }
    
    private void SetRoundPhase(RoundPhase roundPhase)
    {
        if (roundPhase == _roundPhase) return;
        RoundPhase prevRoundPhase = _roundPhase;
        _roundPhase = roundPhase;
        switch (roundPhase)
        {
            case RoundPhase.Start: // ups round counter, generates the target, sets phase to game
                Load();// enable needed elements?
                _round++;
                _targetManager.GenerateTarget(_round);
                // disable interaction with dice and dice bag?
                SetRoundPhase(RoundPhase.Game);
                break;
            case RoundPhase.Game:
                // enable interaction with dice and dice bag?
                // show submit button?
                break;
            case RoundPhase.Submit: // compares dice total
                // disable interaction with dice and dice bag?
                _diceManager.CountTotal();
                _targetManager.CompareDiceTotalToTarget();
                break;
            case RoundPhase.Incorrect: // shoots and sets back the phase to game
                // disable interaction with dice and dice bag?
                _revolverSystem.Shoot();
                SetRoundPhase(RoundPhase.Game);
                break;
            case RoundPhase.Correct: // sends you to gamephase shop
                Unload(); // disable uneeded elements?
                // disable dice interactions here as well
                _gameStateManager.SetPhase(GameStateManager.GamePhase.Shop);
                break;
            case RoundPhase.Cheated: // calls on function if cheating happens then goes back to game state
                // disable interactions?
                // small dialogue?
                // disable interaction with dice and dice bag?
                _revolverSystem.Cheating();
                SetRoundPhase(RoundPhase.Game);
                break;
        }
    }

    private void Unload()
    {
        
    }

    private void Load()
    {
        
    }
}
