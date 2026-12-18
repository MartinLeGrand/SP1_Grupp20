using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Rendering;

public class RoundManager : MonoBehaviour
{
    public static RoundManager Instance;
    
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
    private int _difficulty;
    private TargetManager _targetManager;
    private TutorialManager _tutorialManager;
    private RevolverSystem  _revolverSystem;
    private DiceManager _diceManager;
    private GameStateManager _gameStateManager;
    private CameraManager _cameraManager;
    private MusicManager _musicManager;
    private DiceManager.RollResult _result;
    public GameObject ButtonPanel;

    // ReadOnly GamePhase for reading outside of this script
    public RoundPhase Phase => _roundPhase;
    
    void Awake()
    {   
        if (Instance == null) Instance = this;
        else Destroy(gameObject); // makes sure only once instance exists
        _targetManager = FindFirstObjectByType<TargetManager>();
        _revolverSystem = FindFirstObjectByType<RevolverSystem>();
        _diceManager = FindFirstObjectByType<DiceManager>();
        _gameStateManager = FindFirstObjectByType<GameStateManager>();
        _cameraManager = FindFirstObjectByType<CameraManager>();
        _musicManager = FindFirstObjectByType<MusicManager>();
        _tutorialManager = FindFirstObjectByType<TutorialManager>();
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
    
    public void SetGamePhase(int state)
    {
        switch (state)
        {
            case 0:
                SetPhase(RoundPhase.Game);
                break;
        }
        
    }
    
    private void SetRoundPhase(RoundPhase roundPhase)
    {
        if (roundPhase == _roundPhase) return;
        Debug.Log($"SetRoundPhase {roundPhase}");
        RoundPhase prevRoundPhase = _roundPhase;
        _roundPhase = roundPhase;
        switch (roundPhase)
        {
            case RoundPhase.Start: // disables interaction with dice and bag, ups round counter, generates the target, sets phase to game
                _diceManager.SetAllLocked(true);
                _targetManager.SubmitDiceTotal(0);
                Load();// enable needed elements?
                _round++;
                if (_round % 3 == 1)
                {
                    _difficulty++;
                    TargetManager.Instance.GenerateNewBlind(_difficulty);
                }
                TargetManager.Instance.GenerateTarget(_round);
                SetPhase(RoundPhase.Game);
                break;
            case RoundPhase.Game: // enables interaction with dice and bag
                _diceManager.SetAllLocked(false);
                if (_round == 1 && _revolverSystem.TotalBullets > 0 && _tutorialManager.DoTutorial && !_targetManager.MeetsRequirements(_diceManager.CurrentRollResult.value))
                {
                    _tutorialManager.PlateTutorial();
                }
                // show submit button?
                break;
            case RoundPhase.Submit: // disables interaction with dice and bag, compares dice total
                _diceManager.SetAllLocked(true);
                _result = _diceManager.CurrentRollResult;
                Debug.Log(_result.validRoll);
                if (_result.validRoll) // checks if when you press the button the result is valid.
                {
                    _targetManager.CompareDiceTotalToTarget();
                }
                else
                {
                    SetPhase(RoundPhase.Game);
                }
                // can make an else statement that send you back to the game phase or counts it as cheat?
                break;
            case RoundPhase.Incorrect: // disables interaction with dice and bag, shoots and sets back the phase to game
                _diceManager.SetAllLocked(true); 
                DialogueManager.Instance.SwitchDialogueData("--- Dealer ---");
                DialogueManager.Instance.SetDialogueType(4);
                SetPhase(RoundPhase.Game);
                break;
            case RoundPhase.Correct: // disables interaction with dice and bag, sends you to gamephase shop
                _diceManager.SetAllLocked(true); 
                Unload(); // disable uneeded elements?
                _gameStateManager.SetPhase(GameStateManager.GamePhase.Shop);
                break;
            case RoundPhase.Cheated: // disables interaction with dice and bag, calls on function if cheating happens then goes back to game state
                _diceManager.SetAllLocked(true); 
                CameraManager.Instance.SetLookDirection(CameraManager.ELookDirection.Up, true);
                CameraManager.Instance.ReportCamSwitchBlock(CameraManager.BlockCameraMovement.Dealer);
                _musicManager.SetState(MusicManager.MusicState.None);
                // disable other interactions?
                // small dialogue?
                break;
        }
    }

    private void Unload()
    {
        // ButtonPanel.SetActive(false);
        // AnimationManager.Instance.SetTriggerAnimationState("Game"); // dont know what it does so its disabled for now
    }

    private void Load()
    {
        RevolverSystem.Instance.ResetSurvivedRound();
        EatDiceZone.NomNomReset();
    }
}
