using System;
using UnityEngine;
using System.Collections.Generic;
using System.Text;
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
    
    [Header("Shot Probability Curve")]
    [Tooltip("Inverse curve steepness (k). k = 1 gives (2^(bullets/6) - 1).")]
    [Min(0.01f)]
    public float inverseCurveSteepness = 1f;
    
    [SerializeField, TextArea(7, 8)]
    [Tooltip("Auto-updated preview of shot odds for 0 to 6 bullets.")]
    private string _shotProbabilityPreview;
    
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
        else Destroy(gameObject); // makes sure only one instance exists
        
        _audioSource = GetComponent<AudioSource>();
        _gameStateManager =  FindFirstObjectByType<GameStateManager>();
        _paperUI = FindFirstObjectByType<PaperUI>();
        _musicManager = FindFirstObjectByType<MusicManager>();
    }
    
    private void OnValidate()
    {
        inverseCurveSteepness = Mathf.Max(0.01f, inverseCurveSteepness);
        _shotProbabilityPreview = BuildProbabilityTable();
    }
    
    [ContextMenu("Log Shot Probabilities")]
    public void LogShotProbabilities()
    {
        Debug.Log(BuildProbabilityTable(), this);
    }

    private string BuildProbabilityTable()
    {
        var sb = new StringBuilder();
        sb.AppendLine($"Shot Probabilities (k = {inverseCurveSteepness:F2}):");

        for (int bullets = 0; bullets <= 6; bullets++)
        {
            float chance = GetShotChance(bullets);
            sb.AppendLine($"  {bullets}/6 bullets -> {chance:P2}");
        }

        return sb.ToString().TrimEnd();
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

    public float GetShotChance(int bullets)
    {
        int clampedBullets = Mathf.Clamp(bullets, 0, 6);
        if (clampedBullets == 0) return 0f;
        if (clampedBullets == 6) return 1f;

        float x = clampedBullets / 6f;
        float k = Mathf.Max(0.0001f, inverseCurveSteepness);

        float chance = (Mathf.Pow(1f + k, x) - 1f) / k;
        return Mathf.Clamp01(chance);
    }
    
    public bool GetShotResult()
    {
        float shotChance = GetShotChance(_totalBullets);
        bool hit = Random.value < shotChance;

        _gotShot = hit;

        AnimationManager.Instance.SetBoolAnimationState("GotShot", _gotShot);
        return _gotShot;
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
