using System;
using System.Collections;
using UnityEngine;
 
/// <summary>
/// Sits between cheating actions (rerolling a die, putting a die back in the bag) and the revolver.
/// Other scripts only call ReportCheat(). This script decides whether it counts, batches everything
/// reported in the same frame into ONE cheat, and runs the punishment sequence.
/// </summary>
public class CheatingManager : MonoBehaviour
{
    [Flags]
    public enum CheatType
    {
        None = 0,
        Reroll = 1,
        ReturnedToBag = 2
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
 
    [Header("Timing")]
    [Tooltip("Placeholder pause between the cheat being caught and the revolver firing. " +
             "Replace with dealer dialogue/animation later.")]
    [SerializeField] private float reactionDelay = 0f;
 
    // Hooks for the future dealer (animations, dialogue, UI, camera...)
    /// <summary>Fired when a cheat has been caught, before the revolver is used.</summary>
    public event Action<CheatEvent> OnCheatDetected;
    /// <summary>Fired after the revolver has been used. bool = the player was actually shot.</summary>
    public event Action<CheatEvent, bool> OnCheatPunished;
 
    private GameStateManager _gameStateManager;
    private RoundManager _roundManager;
    private RevolverSystem _revolverSystem;
    private DiceManager _diceManager;
 
    private CheatType _pendingTypes = CheatType.None;
    private int _pendingDiceCount;
    private bool _resolving;
 
    public bool IsResolving => _resolving;
 
    // Cheating only exists while a round is actively being played
    private bool CheatingPossible =>
        !_resolving
        && _gameStateManager.Phase == GameStateManager.GamePhase.Game
        && _roundManager.Phase == RoundManager.RoundPhase.Game;
 
    private void Awake()
    {
        _gameStateManager = FindFirstObjectByType<GameStateManager>();
        _roundManager = FindFirstObjectByType<RoundManager>();
        _revolverSystem = FindFirstObjectByType<RevolverSystem>();
        _diceManager = FindFirstObjectByType<DiceManager>();
    }
 
    /// <summary>
    /// Call once per die that was cheated with. Any number of calls within the same frame
    /// (e.g. DropAll with several dice) count as a single instance of cheating.
    /// The cheat is not acted on until all dice have finished rolling, including rerolls of cocked dice.
    /// </summary>
    public void ReportCheat(CheatType type)
    {
        if (type == CheatType.None || !CheatingPossible)
            return;
 
        _pendingTypes |= type;
        _pendingDiceCount++;
    }
 
    // Waiting until LateUpdate is what turns "5 dice dropped in the same frame" into one cheat.
    // The cheat then stays pending until the dice have finished rolling (and any cocked dice have
    // been rerolled), so the dealer never reacts to a roll that still has to be redone.
    private void LateUpdate()
    {
        if (_pendingTypes == CheatType.None)
            return;
 
        // Left the game phase (e.g. went to the shop) before the cheat could be resolved, so drop it
        if (_gameStateManager.Phase != GameStateManager.GamePhase.Game)
        {
            ClearPending();
            return;
        }
 
        // Something else (submit, etc.) is busy with the round, wait until we're back in Game
        if (_roundManager.Phase != RoundManager.RoundPhase.Game)
            return;
 
        // Rolling or ContainsCockedDice: keep waiting
        if (_diceManager.State != DiceManager.RollState.Finished)
            return;
 
        CheatEvent cheat = new CheatEvent(_pendingTypes, _pendingDiceCount);
        ClearPending();
        
        _roundManager.SetPhase(RoundManager.RoundPhase.Cheated);
        
        // StartCoroutine(ResolveCheat(cheat));
    }
 
    private void ClearPending()
    {
        _pendingTypes = CheatType.None;
        _pendingDiceCount = 0;
    }
    
    private IEnumerator ResolveCheat(CheatEvent cheat)
    {
        _resolving = true;
 
        // Locks the dice while the dealer deals with this
        _roundManager.SetPhase(RoundManager.RoundPhase.Cheated);
        OnCheatDetected?.Invoke(cheat);
 
        yield return PlayDealerReaction(cheat);
 
        // Shoots, then adds a bullet
        bool shot = _revolverSystem.Cheating();
        OnCheatPunished?.Invoke(cheat, shot);
 
        _resolving = false;
 
        // Only hand control back if nothing else (win/lose, etc.) has taken over in the meantime
        if (_roundManager.Phase == RoundManager.RoundPhase.Cheated)
            _roundManager.SetPhase(RoundManager.RoundPhase.Game);
    }
 
    // Placeholder. When the dealer exists, wait here for dialogue/animation to finish
    // (e.g. yield return dealer.ReactToCheat(cheat)) before the revolver fires.
    private IEnumerator PlayDealerReaction(CheatEvent cheat)
    {
        if (reactionDelay > 0f)
            yield return new WaitForSeconds(reactionDelay);
    }
}
 