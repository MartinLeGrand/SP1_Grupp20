using System;
using UnityEngine;
using System.Collections.Generic;
using UnityEngine.Events;
using Random = UnityEngine.Random;
public class RevolverSystem : MonoBehaviour
{
    public static RevolverSystem Instance;
    
    private GameStateManager  _gameStateManager;
    private MusicManager _musicManager;
    private int _totalBullets;
    
    private AudioSource _audioSource;
    [Header("Audio")]
    public AudioClip[] blankClip;
    public AudioClip[] shotClip;
    
    [Header("Events")]
    public UnityEvent OnBlank;
    public UnityEvent OnShot;
    
    private PaperUI _paperUI;
    private bool _gotShot;
    private int _survived;
    private int _allTimeSurvived;
    
    public bool GotShot => _gotShot;
    public int TotalBullets => _totalBullets;
    public int SurvivedShots => _survived;
    public int AllTimeSurvivedShots => _allTimeSurvived;

    private ScoringContext _scoringContext;
    
    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject); // makes sure only once instance exists
        
        _audioSource = GetComponent<AudioSource>();
        _gameStateManager =  FindFirstObjectByType<GameStateManager>();
        _paperUI = FindFirstObjectByType<PaperUI>();
        _musicManager = FindFirstObjectByType<MusicManager>();
    }

    public void LoadRevolver() // loads the revolver with a shot
    {
        _totalBullets++;
        _totalBullets = Math.Min(6, _totalBullets);
        _paperUI.SetRevolverBullets(_totalBullets);
    }
    
    public bool Cheating()
    {
        bool shot = GetShotResult();
        LoadRevolver();
        return shot;
    }

    public void RemoveShot() // removes a shot from the revolver
    {
        _totalBullets--;
        _totalBullets = Math.Max(0, _totalBullets);
        _paperUI.SetRevolverBullets(_totalBullets);
        Debug.Log("total bullets: " + _totalBullets);
    }

    public bool GetShotResult()
    {
        int roll = Random.Range(0, 6);

        if (roll < _totalBullets)
        {
            Debug.Log("Lost Roulette");
            _gotShot = true;
            AnimationManager.Instance.SetBoolAnimationState("GotShot", _gotShot);
            return true;
        }
        _gotShot = false;
        AnimationManager.Instance.SetBoolAnimationState("GotShot", _gotShot);
        return false;
    }

    public void ResetSurvivedRound()
    {
        _survived = 0;
    }
    
    public void Shoot(bool shoot)
    {
        if (shoot)
        {
            OnShot.Invoke();
            IPlayRandomAudioClip.PlayRandomAudioClipOneShot(shotClip, _audioSource, 1,1,1);
            
            
            _gameStateManager.SetPhase(GameStateManager.GamePhase.Lose);
            DealerCheatAnimReturn.Instance.CheatAnimationDone();
            return;
        }
        OnBlank.Invoke();
        if (_totalBullets > 0)
        {
            _survived++;
            _allTimeSurvived++;
        }
        Debug.Log(_survived);
        IPlayRandomAudioClip.PlayRandomAudioClipOneShot(blankClip, _audioSource, 1,1,1);
        _musicManager.SetState(MusicManager.MusicState.Game);
    }
    
    // Shoot without return for debug ui
    public void DEBUGSHOOT() => Shoot(GetShotResult());
}
