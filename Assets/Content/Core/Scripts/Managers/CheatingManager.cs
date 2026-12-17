using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Events;

public class CheatingManager : MonoBehaviour
{
    
    // This enum is marked a sa Flags enum, that means that each of these can also be true or false.
    // This is used to later see which cheats happened. Its basically like a dictionary of strings
    // and bools, but way more optimized due to bit stuff.
    [Flags]
    public enum CheatType
    {
        None = 0,
        Reroll = 1,
        ReturnedToBag = 2,
        SubmittedWrongValue = 3
    }
    
    // Everything the dealer will need later to react: what happened and how many dice were involved.
    public readonly struct CheatEvent
    {
        public readonly CheatType types;
        public readonly int diceCount;
 
        public CheatEvent(CheatType types, int diceCount)
        {
            this.types = types;
            this.diceCount = diceCount;
        }
    }

    private enum BulletTotal
    {
        None = 141,
        One = 152,
        Two = 158,
        Three = 163,
        Four = 168,
        Six = 175
    }
    
    [Header("Timing")]
    [Tooltip("Placeholder pause between the cheat being caught and the revolver firing. " +
             "Replace with dealer dialogue/animation later.")]
    [SerializeField] private float reactionDelay = 0f;
 
    // Hooks for the future dealer (animations, dialogue, UI, camera...)
    /// <summary>Fired when a cheat has been caught, before the revolver is used.</summary>
    public UnityEvent<CheatEvent> OnCheatDetected;
    /// <summary>Fired after the revolver has been used. bool = the player was actually shot.</summary>
    public UnityEvent<CheatEvent, bool> OnCheatPunished;
 
    private GameStateManager _gameStateManager;
    private RoundManager _roundManager;
    private RevolverSystem _revolverSystem;
    private DiceManager _diceManager;
    private DealerCheatAnimReturn _cheatAnimReturn;
 
    private CheatType _pendingTypes = CheatType.None;
    private int _pendingDiceCount;
    private bool _resolving;
    private bool _cheatingPausedDebug = false;
    private int _tutorialCheat = 0;
 
    public bool IsResolving => _resolving;
 
    // Cheating is only possible if we are in the game phase, and not already resolving a cheat this frame.
    // Also you cant cheat if the RoundManager isnt in game phase, so you can reroll and submit safely.
    private bool CheatingPossible =>
        !_resolving
        && _gameStateManager.Phase == GameStateManager.GamePhase.Game
        && _roundManager.Phase == RoundManager.RoundPhase.Game
        && _cheatingPausedDebug == false;
    
    
    private void Awake()
    {
        _gameStateManager = FindFirstObjectByType<GameStateManager>();
        _roundManager = FindFirstObjectByType<RoundManager>();
        _revolverSystem = FindFirstObjectByType<RevolverSystem>();
        _diceManager = FindFirstObjectByType<DiceManager>();

        _cheatAnimReturn = FindFirstObjectByType<DealerCheatAnimReturn>();
    }

    public void DEBUGCHEATREROLL() => ReportCheat(CheatType.Reroll);
    public void DEBUGCHEATBAG() => ReportCheat(CheatType.ReturnedToBag);
    
    public void DEBUGPAUSECHEATING() => _cheatingPausedDebug = true;
    public void DEBUGUNPAUSECHEATING() => _cheatingPausedDebug = false;
    
    /// <summary>
    /// Call once per die that was cheated with. Any number of calls within the same frame
    /// (e.g. DropAll with several dice) count as a single instance of cheating.
    /// The cheat is not acted on until all dice have finished rolling, including rerolls of cocked dice.
    /// </summary>
    public void ReportCheat(CheatType type)
    {
        if (type == CheatType.None || !CheatingPossible)
            return;
        
        Debug.Log(TutorialManager.Instance.DoTutorial);
        if (_tutorialCheat < 1 && TutorialManager.Instance.DoTutorial)
        {
            DialogueManager.Instance.SetDialogueType(5);
            _tutorialCheat++;
        }
        else
        {
            _pendingTypes |= type;
            _pendingDiceCount++;
        }
    }
 
    // Waiting until LateUpdate is what turns "5 dice dropped in the same frame" into one cheat.
    // The cheat then stays pending until the dice have finished rolling (and any cocked dice have
    // been rerolled), so the dealer never reacts to a roll that still has to be redone.
    private void LateUpdate()
    {
        // if there are no pending cheats, do nothing.
        if (_pendingTypes == CheatType.None)
            return;
 
        // If we arent in game phase, no cheating.
        if (_gameStateManager.Phase != GameStateManager.GamePhase.Game)
        {
            ClearPending();
            return;
        }
 
        // If the round manager is not in game phase, no cheating. 
        // This makes submitting safe.
        if (_roundManager.Phase != RoundManager.RoundPhase.Game)
            return;
 
        // If the DiceManager is not in state Finished, do nothing.
        // makes rerolling safe.
        if (_diceManager.State != DiceManager.RollState.Finished)
            return;
 
        // Save cheats
        CheatEvent cheat = new CheatEvent(_pendingTypes, _pendingDiceCount);
        // Clear the original cheat lists since we saved the stuff otherplace just now
        ClearPending();
        
        // Act on the cheating
        StartCoroutine(ResolveCheat(cheat));
    }
 
    private void ClearPending()
    {
        _pendingTypes = CheatType.None;
        _pendingDiceCount = 0;
    }
 
    private IEnumerator ResolveCheat(CheatEvent cheat)
    {
        // cant add more cheats when resolving one
        _resolving = true;
 
        // Set phase to cheated, the roundmanager freezes dice.
        // implement camera looking up here as well?
        _roundManager.SetPhase(RoundManager.RoundPhase.Cheated);
        
        // Apparently this is where we could hook OnCheatDetected, but maybe replace this with UnityEvents.
        OnCheatDetected?.Invoke(cheat);
        
        // Code starts another Coroutine, the code after this only starts when this coroutine is finished.
        // The coroutine we are waiting for is what should play the animation of cheating in the dealer.
        
        
        yield return PlayDealerCheatReaction(cheat);
        
        // Shoots, then adds a bullet. This should be moved to the animations and seperated so
        // the audio works correctly.
        bool shot = _revolverSystem.GotShot;
        AnimationManager.Instance.SetBoolAnimationState("SecondTime", true);
        AnimationManager.Instance.SetBoolAnimationState("Cheated", false);
        CameraManager.Instance.ReportCamSwitchUnblock(CameraManager.BlockCameraMovement.Dealer);
        // Here is where we can react to the shot either firing or not firing, perchance by loading back into the main
        // menu for example.
        OnCheatPunished?.Invoke(cheat, shot);
 
        
        // Cheating is now possible again.
        _resolving = false;
 
        // If the round manager is still cheating, then nothing has changed to be main menu,
        // or otherwise, and we continue the game.
        if (_roundManager.Phase == RoundManager.RoundPhase.Cheated)
            _roundManager.SetPhase(RoundManager.RoundPhase.Game);
    }
 
    // This is where we implement the dealer animation. It should be possible to have the dealer animation
    // return when the animation is over, which is when we finish this coroutine.
    private IEnumerator PlayDealerCheatReaction(CheatEvent cheat)
    {
        DialogueManager.Instance.SwitchDialogueData("--- Dealer ---");
            switch (_revolverSystem.TotalBullets)
            {
                case 0:
                    DialogueManager.Instance.SetDialogueType(8);
                    break;
                case 1:
                    DialogueManager.Instance.SetDialogueType(9);
                    break;
                case 2:
                    DialogueManager.Instance.SetDialogueType(10);
                    break;
                case 3:
                    DialogueManager.Instance.SetDialogueType(11);
                    break;
                case 4:
                    DialogueManager.Instance.SetDialogueType(12);
                    break;
                case 6:
                    DialogueManager.Instance.SetDialogueType(13);
                    break;
            }
        
        yield return _cheatAnimReturn.ReactToCheat();
    }
}
 