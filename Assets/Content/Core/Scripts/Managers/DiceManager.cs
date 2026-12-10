using System;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

public class DiceManager : MonoBehaviour
{   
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
    public bool InteractionLocked => _rerolling || _allLocked || _returnsInFlight > 0;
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
    private PickupScript _pickupScript;
    private CameraManager _cameraManager;
    
    private bool _rerolling;   // set by ContainsCockedDice, cleared by Finished
    private bool _allLocked;   // dealer check, etc.
    private int _returnsInFlight;
    private RollState _rollState = RollState.Finished;
    private List<DieState> _rolledDice = new List<DieState>();
    private List<DiceBehaviour> _allDice = new List<DiceBehaviour>();
    private List<DiceBehaviour> _cockedDice = new List<DiceBehaviour>();
    private List<DiceBehaviour> _heldDice = new List<DiceBehaviour>();
    

    void Awake()
    {
        _shopManager = FindFirstObjectByType<ShopManager>();
        _gameStateManager = FindFirstObjectByType<GameStateManager>();
        _targetManager = FindFirstObjectByType<TargetManager>();
        _tutorialManager =  FindFirstObjectByType<TutorialManager>();
        _pickupScript = FindFirstObjectByType<PickupScript>();
        _diceBag = FindFirstObjectByType<DiceBag>();
        _paperUI = FindFirstObjectByType<PaperUI>();
        _cameraManager  = FindFirstObjectByType<CameraManager>();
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
            if (die.Definition != null)
                _diceBag.AddDie(die.Definition);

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
                _cameraManager.ReportCamSwitchBlock(CameraManager.BlockCameraMovement.DiceManager);
                foreach (DiceBehaviour die in _cockedDice)
                    die.SetOutline(DiceBehaviour.OutlineSetting.Cocked);
                
                break;
        }
    }
}
