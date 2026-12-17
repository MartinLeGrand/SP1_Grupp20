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
    public static TargetManager Instance;
    
    public struct Round
    {
        public int Target { get; private set; }
        public bool isBoss { get; private set; }

        public Round(int value, bool boss)
        {
            Target = value;
            isBoss = boss;
        }
    }
    
    private enum TargetType
    {
        High
    }
    private GameStateManager _gameStateManager;
    private DiceManager _diceManager;
    private RoundManager  _roundManager;
    private PaperUI _paperUI;

    public List<Round> blinds;

    [SerializeField]
    private int[] blind;
    [SerializeField][Range(1,3)]
    private float midBlindScale;
   [SerializeField][Range(1,3)]
    private float bossBlindScale;
    
    private List<int> _target = new List<int>();
    private int _diceTotal = 0;
    private TargetType _targetType;
    private int targetType;
    private int _round;
    private int _blindVersion;
    
    // i have ascended into godhood, you mortals would never get my variable names
    private bool _placeholderNameCuzIWantToKillMyselfRightNowHelpMeGod = false;
    private int _AAAAAAAAAAAAAAAAAAAAAAAAAAAAA;
    
    public void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject); // makes sure only once instance exists
        _roundManager = FindFirstObjectByType<RoundManager>();
        _paperUI = FindFirstObjectByType<PaperUI>();
        _gameStateManager = FindFirstObjectByType<GameStateManager>();
        _diceManager = FindFirstObjectByType<DiceManager>();
        blinds = new List<Round>();
    }
    public void SubmitDiceTotal(int total) // adds the dice total to the counter
    {
        _diceTotal = total;
        // crash if dont do this and this should not be here but this was the only thing i though of when having one brain cell left
        _AAAAAAAAAAAAAAAAAAAAAAAAAAAAA++;
        if (_AAAAAAAAAAAAAAAAAAAAAAAAAAAAA == 2)
        {
            if (_diceTotal >= blinds[_blindVersion].Target && TutorialManager.Instance.DoTutorial)
            {
                if (_placeholderNameCuzIWantToKillMyselfRightNowHelpMeGod) return;
                _placeholderNameCuzIWantToKillMyselfRightNowHelpMeGod = true;
                TutorialManager.Instance.HitTargetTutorial();
            }
            else if(TutorialManager.Instance.DoTutorial)
            {
                if (_placeholderNameCuzIWantToKillMyselfRightNowHelpMeGod) return;
                _placeholderNameCuzIWantToKillMyselfRightNowHelpMeGod = true;
                TutorialManager.Instance.MissTargetTutorial();
            }
        }
    }

    public void TargetGeneration()
    {
        GenerateTarget(_round);
    }
    
    public void GetToSubmitState()
    {
        if (_gameStateManager.Phase != GameStateManager.GamePhase.Game) return;
        if (_diceManager.State != DiceManager.RollState.Finished) return;
        _roundManager.SetPhase(RoundManager.RoundPhase.Submit);
    }

    public void GenerateNewBlind(int difficulty)
    {
        // using the method that is being used for balatro to calculate "blinds"
        // have some hard coded ones (we got 4, can add more)
        // and from there on they start scalling fast
        blinds.Clear();
        int target;
        bool isBoss;
        for (int i = 0; i <= 3; i++)
        {
            isBoss = false;
            if (difficulty <= blind.Length)
            {
                target = blind[difficulty-1];
            }
            else
            {
                target = (int)(blind[3] * Math.Pow(1.6f + Math.Pow(0.75 * (difficulty - 3), 1+0.2*(difficulty - 3)), difficulty - 3)); // the endless scalling balatro uses
            }
            
            if (i == 2) // boss blind
            {
                isBoss = true;
                target = (int)(target * bossBlindScale);
            }
            else if (i == 1) // middle blind
            {
                target = (int)(target * midBlindScale);
            }
            blinds.Add(new Round(target, isBoss));
            
        }
    }

    public void GenerateTarget(int round)
    {
        _blindVersion = 0;
        switch (round % 3)
        {
            case 1:
                _blindVersion = 0;
                AnimationManager.Instance.SetTriggerAnimationState("Game");
                break;
            case 2:
                _blindVersion = 1;
                AnimationManager.Instance.SetTriggerAnimationState("Game");
                break;
            case 0:
                _blindVersion = 2;
                AnimationManager.Instance.SetTriggerAnimationState("Game");
                break;
        }
        GetAboveValue(_blindVersion);
        
    }
    
    /*
    // Generate a random target type of, below, above, get, between
    public void GenerateTarget(int round) // only thing rounds does right now is up the chance to get on value target
    {   
        _round = round;
        _target.Clear();
        round = Math.Min(7, round);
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
    */
    public bool MeetsRequirements(int rollValue)
    {
        return rollValue >= blinds[_blindVersion].Target;
    }


    private void GetAboveValue(int blindVersion) // writes out the value needed
    {
        _paperUI.SetTarget(blinds[blindVersion].Target.ToString());
        _targetType = TargetType.High;
    }

    // Compares the total added by the dice, if they are the target sets round phase to
    public void CompareDiceTotalToTarget()
    {
        switch (_targetType)
        {
            case TargetType.High when _diceTotal >= blinds[_blindVersion].Target: // above target
                _roundManager.SetPhase(RoundManager.RoundPhase.Correct);
                break;
            default: // if none happes it goes here
                _roundManager.SetPhase(RoundManager.RoundPhase.Incorrect);
                break;
        }
    }
}
