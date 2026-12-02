using System;
using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Serialization;
using Random = UnityEngine.Random;

// Add this script to a UI object with a Text - TextMeshPro component
// It contains methods that can be called from UnityEvents to change the value of the counter.
public class TargetManager : MonoBehaviour
{
    private enum TargetType
    {
        High,
        Low,
        Between,
        On
    }
    
    [FormerlySerializedAs("_targetText")]
    [Tooltip("The Text component where the target value should be shown")]
    [SerializeField] private TMPro.TMP_Text targetText;
    [Tooltip("The Text component where the dice total value should be shown")]
    [SerializeField] private TMPro.TMP_Text diceTotalText;
    
    private RoundManager  _roundManager;
    private PaperUI _paperUI;
    
    private List<int> _target = new List<int>();
    private int _diceTotal = 0;
    private TargetType _targetType;
    private int targetType;
    
    public void Awake()
    {
        _roundManager = FindFirstObjectByType<RoundManager>();
        _paperUI = FindFirstObjectByType<PaperUI>();
    }
    public void SubmitDiceTotal(int total) // adds the dice total to the counter
    {
        _diceTotal = total;
        diceTotalText.text = "have: " + _diceTotal.ToString();
    }

    public void GetToSubmitState()
    {
        _roundManager.SetPhase(RoundManager.RoundPhase.Submit);
    }
    
    // Generate a random target type of, below, above, get, between
    public void GenerateTarget(int round) // only thing rounds does right now is up the chance to get on value target
    {   
        _target.Clear();
        round = Math.Min(5, round);
        int rollGot = Random.Range(1, 4);
        // rolls a random number between 1 and 10 and if its 10, sets the target type for on value
        if (Random.Range(round, 11) == 10)
        {
            GetOnValue(round);
        }
        // rolls a random number between 1 and 2 and if its 2 sets target type to above value
        else if (rollGot == 2)
        {
            GetAboveValue(round);
        }
        else if (rollGot == 3)
        {
            GetBetweenTargets(round);
        }
        // sets target type for below value
        else
        {
            GetBellowValue(round);
        }
    }

    private void GetOnValue(int round) // writes out the value needed
    {
        _target.Add(Random.Range(10,21));
        _paperUI.SetTarget("Exactly: " + _target[0]);
        targetText.text = "get: " + _target[0];
        _targetType = TargetType.On;
    }

    private void GetAboveValue(int round) // writes out the value needed
    {
        _target.Add(Random.Range(10,21));
        _paperUI.SetTarget("More than: " + _target[0]);
        targetText.text = "get above: " + _target[0].ToString();
        _targetType = TargetType.High;
    }

    private void GetBetweenTargets(int round) // writes out the value needed
    {   
        int firstTarget = Random.Range(10, 21);
        _target.Add(firstTarget);
        _target.Add(Random.Range(firstTarget + 2, firstTarget + 7));
        _paperUI.SetTarget("Between: " + _target[0] + " and " + _target[1]);
        targetText.text = "get between: " + _target[0].ToString() + " and " + _target[1].ToString();
        _targetType = TargetType.Between;
    }
    
    private void GetBellowValue(int round) // writes out the value needed
    {
        _target.Add(Random.Range(10,21));
        _paperUI.SetTarget("Less than: " + _target[0]);
        targetText.text = "get below: " + _target[0].ToString();
        _targetType = TargetType.Low;
    }

    // Compares the total added by the dice, if they are the target sets round phase to
    public void CompareDiceTotalToTarget()
    {
        switch (_targetType)
        {
            case TargetType.On when _diceTotal == _target[0]: // on target
            case TargetType.Between when _diceTotal > _target[0] &&  _diceTotal < _target[1]: // between targets
            case TargetType.High when _diceTotal > _target[0]: // above target
            case TargetType.Low when _diceTotal < _target[0]: // below target
                _roundManager.SetPhase(RoundManager.RoundPhase.Correct);
                break;
            default: // if none happes it goes here
                _roundManager.SetPhase(RoundManager.RoundPhase.Incorrect);
                break;
        }
    }
}
