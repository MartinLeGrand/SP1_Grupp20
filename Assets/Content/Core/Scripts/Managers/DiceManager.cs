using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DiceManager : MonoBehaviour
{
    public static DiceManager Instance;
    
    public struct DieState
    {
        public DiceBehaviour die;
        public int value;
        public bool cocked;

        public DieState(DiceBehaviour die, bool cocked, int value)
        {
            this.die = die;
            this.cocked = cocked;
            this.value = value;
        }
    }

    public struct RollResult
    {
        public bool validRoll;
        public int value;
        public List<DieState> diceResults;
        public List<ScoredDie> ScoredDice;
        public List<BreakdownLine> BreakdownLines;

        public RollResult(bool validRoll, int value, List<DieState> diceResults, List<ScoredDie> scoredDice, List<BreakdownLine> breakdownLines)
        {
            this.validRoll = validRoll;
            this.value = value;
            this.diceResults = diceResults;
            this.ScoredDice = scoredDice;
            this.BreakdownLines = breakdownLines;
        }
    }
    
    private struct ActiveEffect
    {
        public ScoredDie Carrier;
        public EffectInstance Effect;
    }

    public enum RollState
    {
        Rolling,
        Holding,
        Finished,
        ContainsCockedDice
    }

    [SerializeField] private int diceLimit = 5;
    [SerializeField] private int maxDieCollisionSoundsPlayingPerFrame = 6;
    public bool InteractionLocked => _rerolling || _allLocked || _returnsInFlight > 0;
    public int DiceInPlay => _allDice.Count;
    public int DiceLimit => _gameStateManager.Phase == GameStateManager.GamePhase.Shop
        ? _shopManager.MaxDiceThrownInShop
        : diceLimit;
    public bool HasRoomForDie => _allDice.Count < DiceLimit; // capital D: uses the property above
    public RollState State => _rollState;
    public RollResult CurrentRollResult => _rollResult;
    public IReadOnlyList<DiceBehaviour> AllDice => _allDice;
    
    private DiceBehaviour _diceBehaviour;
    private DiceBag _diceBag;
    private TargetManager _targetManager;
    private GameStateManager _gameStateManager;
    private ShopManager _shopManager;
    private TutorialManager _tutorialManager;
    private PaperUI _paperUI;
    private PickupScript _pickupScript;
    private CameraManager _cameraManager;
    private RevolverSystem _revolverSystem;
    private EffectManager _effectManager;
    
    private RollResult _rollResult;
    private ScoringContext _scoringContext;
    private bool _rerolling;   // set by ContainsCockedDice, cleared by Finished
    private bool _allLocked;   // dealer check, etc.
    private int _returnsInFlight;
    
    private bool _startedMultipleDiceTutorialCountdown = false;

    private RollState _rollState = RollState.Finished;
    private List<DieState> _rolledDice = new List<DieState>();
    private List<DiceBehaviour> _allDice = new List<DiceBehaviour>();
    private List<DiceBehaviour> _cockedDice = new List<DiceBehaviour>();
    private List<DiceBehaviour> _heldDice = new List<DiceBehaviour>();
    private List<DiceBehaviour> _collidingDice = new List<DiceBehaviour>();

    private List<ScoredDie> _scoredDice = new List<ScoredDie>();
    private List<BreakdownLine> _allBreakdownLines = new List<BreakdownLine>();
    
    
    
    

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject); // makes sure only once instance exists
        
        _shopManager = FindFirstObjectByType<ShopManager>();
        _gameStateManager = FindFirstObjectByType<GameStateManager>();
        _targetManager = FindFirstObjectByType<TargetManager>();
        _tutorialManager =  FindFirstObjectByType<TutorialManager>();
        _pickupScript = FindFirstObjectByType<PickupScript>();
        _diceBag = FindFirstObjectByType<DiceBag>();
        _paperUI = FindFirstObjectByType<PaperUI>();
        _cameraManager  = FindFirstObjectByType<CameraManager>();
        _revolverSystem = FindFirstObjectByType<RevolverSystem>();
        _effectManager = FindFirstObjectByType<EffectManager>();
    }

    private void LateUpdate()
    {
        int soundsToPlay = Mathf.Min(_collidingDice.Count, maxDieCollisionSoundsPlayingPerFrame);

        for (int i = 0; i < soundsToPlay; i++)
        {
            _collidingDice[i].PlayDieCollisionAudio();
        }

        _collidingDice.Clear();
    }

    // CountTotal should include dice value, plus if the dice state is valid

    public RollResult CalculateRoll()
    {
        int total = 0;
        
        _allBreakdownLines.Clear();
        _scoredDice.Clear();
        
        foreach (DieState die in _rolledDice)
        {
            total += die.value;

            ScoredDie newScoredDie = new ScoredDie();

            newScoredDie.die = die.die;
            newScoredDie.Definition = die.die.Instance.DieDefinition;
            newScoredDie.RawValue = die.value;
            newScoredDie.Value = newScoredDie.RawValue;
            newScoredDie.Weight = 1;
            
            _scoredDice.Add(newScoredDie);
        }
        
        // total is for now just the pure die faces
        // first line in the breakdown of our score should be the dice
        _allBreakdownLines.Add(new BreakdownLine("Dice", total, string.Empty));

        _scoringContext = BuildContext();
        
        ApplyEffects(_scoredDice);
        
        // now we set total to be the sum of the breakdownlines, as that is the only place flat bonuses are stored
        total = 0;
        foreach (BreakdownLine line in _allBreakdownLines)
            total += line.Amount;
        
        
        _rollResult = new RollResult(IsRollValid(), total, new List<DieState>(_rolledDice), new List<ScoredDie>(_scoredDice), new List<BreakdownLine>(_allBreakdownLines));

        SetPaperUI(_rollResult);
                
        // return
        return _rollResult;
    }
    
    public void DetachDie(DiceBehaviour die)
    {
        _allDice.Remove(die);
        _rolledDice.RemoveAll(s => s.die == die);
        _heldDice.Remove(die);
        RefreshRollState();
    }

    public void PickUpAllCockedDice()
    {
        List<DiceBehaviour> tempCockedDice = new List<DiceBehaviour>(_cockedDice);
        foreach (var cockedDie in tempCockedDice)
        {
            _pickupScript.Pickup(cockedDie.gameObject);
        }
    }
    
    public void AddDice(DiceBehaviour die)
    {
        _allDice.Add(die);
        RefreshRollState();
    }

    public void RemoveDice(DiceBehaviour die)
    {
        _allDice.Remove(die);
        RefreshRollState();
    }

    public void AddRolledDie(DiceBehaviour die, bool cocked, int value)
    {
        _rolledDice.RemoveAll(s => s.die == die);   // at most one entry per die
        _rolledDice.Add(new DieState(die, cocked, value));
        RefreshRollState();
    }

    public void RemoveRolledDie(DiceBehaviour die)
    {
        int removed = _rolledDice.RemoveAll(state => state.die == die);

        if (_cockedDice.Contains(die))
            _cockedDice.Remove(die);
        
        if (removed > 0)
            RefreshRollState();
    }

    public void AddHeldDie(DiceBehaviour die)
    {
        //if (_heldDice.Contains(die)) return;
        _heldDice.Add(die);
        RefreshRollState();
    }

    public void RemoveHeldDie(DiceBehaviour die)
    {
        _heldDice.Remove(die);
        RefreshRollState();
    }

    public int GetDiceAmount()
    {
        return _allDice.Count;
    }
    
    public void SetAllLocked(bool locked)
    {
        _allLocked = locked;
        ApplyLocks();
    }
    
    public void ReturnAllDiceToBag()
    {
        Vector3 target = _diceBag.ReturnTarget;

        foreach (DiceBehaviour die in new List<DiceBehaviour>(_allDice))
        {
            if (die == null || die.State == DiceBehaviour.DieState.Returning) continue;
            if (die.Instance != null)
                _diceBag.AddDie(die.Instance);

            _returnsInFlight++;
            die.PlayReturnToBag(false, target, () => _returnsInFlight--);
        }

        _allDice.Clear();
        _rolledDice.Clear();
        _heldDice.Clear();
        _cockedDice.Clear();
        _rerolling = false;
        RefreshRollState();
    }
    
    public void ReportDiceCollision(DiceBehaviour diceBehaviour)
    {
        _collidingDice.Add(diceBehaviour);
    }

    private void ApplyEffects(List<ScoredDie> scoredDice)
    {
        // we will be splitting the list up into smaller bits, but its already sorted which means
        // the smaller lists will be sorted too
        List<ActiveEffect> active = CollectEffects(scoredDice);

        // 1. value remaps first, so consequent effects use the new value of dice
        foreach (ActiveEffect a in active)
        {
            if (a.Effect.Definition is not IEffectValueRemap remap) continue;

            // Self = only the carrier is affected, AllDice = every die is affected
            if (a.Effect.Definition.EffectScope == EffectScope.Self)
            {
                _effectManager.ApplyEffect(a.Effect, scoredDice, _allBreakdownLines,
                    () => remap.RemapValue(a.Carrier, a.Carrier, a.Effect, _scoringContext));
            }
            else
            {
                _effectManager.ApplyEffect(a.Effect, scoredDice, _allBreakdownLines, () =>
                {
                    foreach (ScoredDie target in scoredDice)
                        remap.RemapValue(target, a.Carrier, a.Effect, _scoringContext);
                });
            }
        }

        // 2. whole-roll effects
        foreach (ActiveEffect a in active)
        {
            if (a.Effect.Definition is IEffectWholeRollEffect whole)
                _effectManager.ApplyEffect(a.Effect, scoredDice, _allBreakdownLines,
                    () => whole.ModifyRoll(scoredDice, a.Carrier, a.Effect, _scoringContext));
        }

        // 3: flat bonuses
        foreach (ActiveEffect a in active)
        {
            if (a.Effect.Definition is not IEffectFlatBonus flat) continue;

            int bonus = flat.GetBonus(scoredDice, a.Carrier, a.Effect, _scoringContext);
            if (bonus != 0)
                _allBreakdownLines.Add(new BreakdownLine(a.Effect.Definition.Name, bonus, string.Empty));
        }
    }

    // make a big list of each arcana in play and sort it by arcana number
    private List<ActiveEffect> CollectEffects(List<ScoredDie> scoredDice)
    {
        List<ActiveEffect> active = new List<ActiveEffect>();

        foreach (ScoredDie die in scoredDice)
        {
            foreach (EffectInstance effect in die.die.Instance.Effects)
            {
                if ((effect.Definition.EffectContext & _scoringContext.Context) == 0)
                    continue;
                
                active.Add(new ActiveEffect { Carrier = die, Effect = effect });
            }
        }
        
        // only works if there is at most 1 of each arcana in play at a time
        active.Sort((a, b) => a.Effect.Definition.ArcanaNumber.CompareTo(b.Effect.Definition.ArcanaNumber));
        return active;
    }

    private void SetPaperUI(RollResult rollResult)
    {
        RollResult uiRollResult = new RollResult(rollResult.validRoll, rollResult.value, rollResult.diceResults, rollResult.ScoredDice, rollResult.BreakdownLines);
        _paperUI.SetDiceScore(uiRollResult);
    }

    private ScoringContext BuildContext()
    {
        if (_gameStateManager.Phase == GameStateManager.GamePhase.Tutorial)
            _scoringContext = new ScoringContext(EffectContext.None, _diceBag.DiceInBag, _allDice.Count, _revolverSystem.TotalBullets);
        
        if (_gameStateManager.Phase == GameStateManager.GamePhase.Game)
            _scoringContext = new ScoringContext(EffectContext.Game, _diceBag.DiceInBag, _allDice.Count, _revolverSystem.TotalBullets);
        
        if (_gameStateManager.Phase == GameStateManager.GamePhase.Shop)
            _scoringContext = new ScoringContext(EffectContext.Shop, _diceBag.DiceInBag, _allDice.Count, _revolverSystem.TotalBullets);

        return  _scoringContext;
    }

    private bool IsRollValid()
    {
        if (_rollState != RollState.Finished || _allDice.Count == 0)
            return false;

        // Return true if either you have at least the required amount of dice,
        // or if you dont have any more dice to throw
        return _allDice.Count >= diceLimit || _diceBag.DiceInBag == 0;
    }
    
    private void ApplyLocks()
    {
        foreach (DiceBehaviour die in _allDice)
        {
            if (die == null) continue;
            
            bool settledOrLocked = die.State == DiceBehaviour.DieState.Settled
                                   || die.State == DiceBehaviour.DieState.Locked;
            die.SetLocked(_allLocked || (_rerolling && settledOrLocked));
        }
    }
    
    private void RefreshRollState()
    {
        _cockedDice.Clear();
        
        foreach (DieState state in _rolledDice)
            if (state.cocked) _cockedDice.Add(state.die);

        RollState next;
        if (_heldDice.Count > 0)
            next = RollState.Holding;
        else if (_rolledDice.Count < _allDice.Count)
            next = RollState.Rolling;
        else
            next = _cockedDice.Count > 0 ? RollState.ContainsCockedDice : RollState.Finished;

        // show bag if tutorial and multiple dice held
        if (_gameStateManager.Phase == GameStateManager.GamePhase.Tutorial)
            TutorialChecks();
        
        SetRollState(next);
        ApplyLocks();
    }

    #region Tutorial
    private Coroutine _multipleDiceCountdownRoutine;

    private void TutorialChecks()
    {
        if (_tutorialManager.DoTutorial && !_tutorialManager.PickupTutorialDone)
            _tutorialManager.PickupTutorial();

        if (_tutorialManager.DoTutorial && _tutorialManager.PickupTutorialDone && _heldDice.Count > 0 && !_startedMultipleDiceTutorialCountdown)
            StartMultipleDiceCountdown();

        if (_tutorialManager.DoTutorial && _heldDice.Count > 1 && !_tutorialManager.BagTutorialDone)
        {
            CancelMultipleDiceCountdown();
            _tutorialManager.BagTutorial();
        }
    }

    private void StartMultipleDiceCountdown()
    {
        Debug.Log("StartMultipleDiceCountdown");
        _startedMultipleDiceTutorialCountdown = true;

        if (_multipleDiceCountdownRoutine != null)
            StopCoroutine(_multipleDiceCountdownRoutine);

        _multipleDiceCountdownRoutine = StartCoroutine(MultipleDiceCountdown());
    }

    private void CancelMultipleDiceCountdown()
    {
        Debug.Log("CancelMultipleDiceCountdown");
        if (_multipleDiceCountdownRoutine != null)
        {
            StopCoroutine(_multipleDiceCountdownRoutine);
            _multipleDiceCountdownRoutine = null;
        }
    }

    private IEnumerator MultipleDiceCountdown()
    {
        yield return new WaitForSeconds(10f);
        _multipleDiceCountdownRoutine = null;
        _tutorialManager.PickupMultipleTutorial();
    }
    #endregion
    
    private void SetRollState(RollState state)
    {
        
        if (_rollState == state) return;
        
        // Debug.Log("Roll validity: " +  state);
        
        RollState previousState = _rollState;
        _rollState = state;

        Debug.Log(_rollState.ToString());
        switch (state)
        {
            case RollState.Rolling:
                _cameraManager.ReportCamSwitchBlock(CameraManager.BlockCameraMovement.DiceManager);
                
                break;
            case RollState.Holding:
                _cameraManager.ReportCamSwitchBlock(CameraManager.BlockCameraMovement.DiceManager);
                break;
            case RollState.Finished:
                _rerolling = false;
                _cameraManager.ReportCamSwitchUnblock(CameraManager.BlockCameraMovement.DiceManager);
                if (_gameStateManager.Phase == GameStateManager.GamePhase.Shop)
                {
                    SetAllLocked(true);
                    _rollResult = CalculateRoll();
                    _shopManager.SetStartingMoney(_rollResult.value);
                }
                else if (_gameStateManager.Phase == GameStateManager.GamePhase.Game) // when finished rolling sets the total here
                {
                    _rollResult = CalculateRoll();
                    _targetManager.SubmitDiceTotal(_rollResult.value);
                    SetPaperUI(_rollResult);
                }
                else if (_gameStateManager.Phase == GameStateManager.GamePhase.Tutorial)
                {
                    Debug.Log("Tutorial");
                }
                break;
            case RollState.ContainsCockedDice:
                _rerolling = true;
                _cameraManager.ReportCamSwitchBlock(CameraManager.BlockCameraMovement.DiceManager);
                if (GameStateManager.Instance.Phase == GameStateManager.GamePhase.Game)
                {
                    DialogueManager.Instance.SwitchDialogueData("--- Dealer ---");
                    DialogueManager.Instance.SetDialogueType(1);
                }
                foreach (DiceBehaviour die in _cockedDice)
                    die.SetOutline(DiceBehaviour.OutlineSetting.Cocked);
                
                break;
        }
    }
}
