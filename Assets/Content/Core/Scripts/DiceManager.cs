using System;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

public class DiceManager : MonoBehaviour
{   
    public struct DieState
    {
        public GameObject die;
        public int value;
        public bool cocked;

        public DieState(GameObject die, bool cocked, int value)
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

        public RollResult(bool validRoll, int value, List<DieState>  diceResults)
        {
            this.validRoll = validRoll;
            this.value = value;
            this.diceResults = diceResults;
        }
    }

    public enum RollState
    {
        Rolling,
        Holding,
        Finished,
        ContainsCockedDice
    }

    [SerializeField] private int diceLimit = 5;
    public bool InteractionLocked => _rerolling || _allLocked;
    public int DiceLimit => diceLimit;
    public int DiceInPlay => _allDice.Count;
    public bool HasRoomForDie => _allDice.Count < diceLimit;
    public RollState State => _rollState;
    
    private DiceBehaviour _diceBehaviour;
    private DiceBag _diceBag;
    private TargetManager _targetManager;
    private GameStateManager _gameStateManager;
    private ShopManager _shopManager;
    private TutorialManager _tutorialManager;
    private PaperUI _paperUI;
    
    private bool _rerolling;   // set by ContainsCockedDice, cleared by Finished
    private bool _allLocked;   // dealer check, etc.
    private RollState _rollState = RollState.Finished;
    private List<DieState> _rolledDice = new List<DieState>();
    private List<GameObject> _allDice = new List<GameObject>();
    private List<GameObject> _cockedDice = new List<GameObject>();
    private List<GameObject> _heldDice = new List<GameObject>();

    void Awake()
    {
        _shopManager = FindFirstObjectByType<ShopManager>();
        _gameStateManager = FindFirstObjectByType<GameStateManager>();
        _targetManager = FindFirstObjectByType<TargetManager>();
        _tutorialManager =  FindFirstObjectByType<TutorialManager>();
        _diceBag = FindFirstObjectByType<DiceBag>();
        _paperUI = FindFirstObjectByType<PaperUI>();
    }
    
    // CountTotal should include dice value, plus if the dice state is valid

    public RollResult CountTotal()
    {
        int total = 0;
        
        foreach (DieState die in _rolledDice)
        {
            total += die.value;
        }
        
        // Return roll as a new list for safety
        _paperUI.SetDiceScore(new RollResult(IsRollValid(), total, new List<DieState>(_rolledDice)));
        
        return new RollResult(IsRollValid(), total, new List<DieState>(_rolledDice));
    }
    
    public void AddDice(GameObject die)
    {
        _allDice.Add(die);
        RefreshRollState();
    }

    public void RemoveDice(GameObject die)
    {
        _allDice.Remove(die);
        RefreshRollState();
    }

    public void AddRolledDie(GameObject die, bool cocked, int value)
    {
        _rolledDice.RemoveAll(s => s.die == die);   // at most one entry per die
        _rolledDice.Add(new DieState(die, cocked, value));
        RefreshRollState();
    }

    public void RemoveRolledDie(GameObject die)
    {
        int removed = _rolledDice.RemoveAll(state => state.die == die);

        if (_cockedDice.Contains(die))
            _cockedDice.Remove(die);
        
        if (removed > 0)
            RefreshRollState();
    }

    public void AddHeldDie(GameObject die)
    {
        //if (_heldDice.Contains(die)) return;
        _heldDice.Add(die);
        RefreshRollState();
    }

    public void RemoveHeldDie(GameObject die)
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
        foreach (GameObject die in new List<GameObject>(_allDice))
        {
            if (die == null) continue;
            if (die.TryGetComponent(out DiceBehaviour b) && b.Definition != null)
                _diceBag.AddDie(b.Definition);
            Destroy(die);
        }

        // Destroy is deferred to end of frame, so clear state now
        _allDice.Clear();
        _rolledDice.Clear();
        _cockedDice.Clear();
        _rerolling = false;
        RefreshRollState();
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
        foreach (GameObject die in _allDice)
        {
            if (die == null || !die.TryGetComponent(out DiceBehaviour d)) continue;
            
            bool settledOrLocked = d.State == DiceBehaviour.DieState.Settled
                                   || d.State == DiceBehaviour.DieState.Locked;
            d.SetLocked(_allLocked || (_rerolling && settledOrLocked));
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
        if (_gameStateManager.Phase == GameStateManager.GamePhase.Tutorial && _heldDice.Count > 1)
            _tutorialManager.MultipleDiceHeld();
        
        SetRollState(next);
        ApplyLocks();
    }
    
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
                
                break;
            case RollState.Holding:
                
                break;
            case RollState.Finished:
                _rerolling = false;
                if (_gameStateManager.Phase == GameStateManager.GamePhase.Shop)
                {
                    SetAllLocked(true);
                    _shopManager.SetStartingMoney(CountTotal().value);
                }
                else if (_gameStateManager.Phase == GameStateManager.GamePhase.Game) // when finished rolling sets the total here
                {
                    _targetManager.SubmitDiceTotal(CountTotal().value);
                }
                else if (_gameStateManager.Phase == GameStateManager.GamePhase.Tutorial)
                {
                    Debug.Log("Tutorial");
                }
                break;
            case RollState.ContainsCockedDice:
                _rerolling = true;
                foreach (GameObject die in _cockedDice)
                    if (die.TryGetComponent(out DiceBehaviour b))
                        b.SetOutline(DiceBehaviour.OutlineSetting.Cocked);
                
                break;
        }
    }
}
