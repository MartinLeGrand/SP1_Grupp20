using System;
using UnityEngine;
using UnityEngine.Events;

public class RoundManager : MonoBehaviour
{
    public enum RoundState
    {
        Start,
        Game,
        Submit,
        Incorrect,
        Correct
    }
    
    private int _round;
    private TargetManager _targetManager;
    private RevolverSystem  _revolverSystem;
    private DiceManager _diceManager;

    public void Awake()
    {
        _targetManager = FindFirstObjectByType<TargetManager>();
        _revolverSystem = FindFirstObjectByType<RevolverSystem>();
        _diceManager = FindFirstObjectByType<DiceManager>();
    }

    private void SetRound()
    {
        _targetManager.GenerateTarget(_round);
    }

    public void Cheated()
    {
        _revolverSystem.Cheating();
    }
    
    
    
}
