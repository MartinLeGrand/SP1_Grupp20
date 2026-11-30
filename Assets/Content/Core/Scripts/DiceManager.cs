using System.Collections.Generic;
using UnityEngine;

public class DiceManager : MonoBehaviour
{   
    private struct DieState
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

    public enum RollState
    {
        Rolling,
        Finished,
        ContainsCockedDice,
        Locked
    }

    
    private List<DieState> _rolledDice = new List<DieState>();
    
    List<GameObject> _allDice = new List<GameObject>();
    List<GameObject> _cockedDice = new List<GameObject>();
    
    private DiceBehaviour _diceBehaviour;
    private TargetManager _targetManager;
    
    
    [SerializeField] private int diceLimit = 5;
    public int DiceLimit => diceLimit;
    public int DiceInPlay => _allDice.Count;
    public bool HasRoomForDie => _allDice.Count < diceLimit;
    
    
    private RollState _rollState;
    // ReadOnly RollState for reading outside of this script
    public RollState State => _rollState;

    void Awake()
    {
        _targetManager = FindFirstObjectByType<TargetManager>();
    }

    public void CountTotal()
    {
        int total = 0;
        foreach (GameObject die in _allDice)
        {
            _diceBehaviour = die.GetComponent<DiceBehaviour>();
            total += _diceBehaviour.ReadTopFace().value;
        }
        _targetManager.SubmitDiceTotal(total);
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

    public int GetDiceAmount()
    {
        return _allDice.Count;
    }
    
    private void RefreshRollState()
    {
        _cockedDice.Clear();
        
        foreach (DieState state in _rolledDice)
            if (state.cocked) _cockedDice.Add(state.die);

        RollState next;
        if (_rolledDice.Count < _allDice.Count)
            next = RollState.Rolling;
        else
            next = _cockedDice.Count > 0 ? RollState.ContainsCockedDice : RollState.Finished;

        SetRollState(next);
    }
    
    private void SetRollState(RollState state)
    {

        if (_rollState == state) return;
        
        // Debug.Log("Roll validity: " +  state);
        
        RollState previousState = _rollState;
        _rollState = state;

        switch (state)
        {
            case  RollState.Rolling:
                
                break;
            case RollState.Finished:
                
                break;
            case RollState.ContainsCockedDice:
                foreach (GameObject cockedDie in _cockedDice)
                {
                    cockedDie.TryGetComponent(out DiceBehaviour behaviour);
                    behaviour.SetOutline(DiceBehaviour.OutlineSetting.Cocked);
                }
                break;
        }
    }
}
