using System;
using UnityEngine;
using System.Collections.Generic;
using UnityEngine.Events;
using Random = UnityEngine.Random;
public class RevolverSystem : MonoBehaviour
{
    
    private GameStateManager  _gameStateManager;
    private MusicManager _musicManager;
    [Header("ONLY PUBLIC FOR, WILL BECOME PRIVATE")]
    public int totalBullets;
    
    private AudioSource _audioSource;
    [Header("Audio")]
    public AudioClip[] blankClip;
    public AudioClip[] shotClip;
    
    [Header("Events")]
    public UnityEvent OnBlank;
    public UnityEvent OnShot;
    
    private PaperUI _paperUI;
    private bool _gotShot;
    public bool GotShot => _gotShot;
    
    private void Awake()
    {
        _audioSource = GetComponent<AudioSource>();
        _gameStateManager =  FindFirstObjectByType<GameStateManager>();
        _paperUI = FindFirstObjectByType<PaperUI>();
        _musicManager = FindFirstObjectByType<MusicManager>();
    }

    public void LoadRevolver() // loads the revolver with a shot
    {
        totalBullets++;
        totalBullets = Math.Min(6, totalBullets);
        _paperUI.SetRevolverBullets(totalBullets);
        Debug.Log("total bullets: " + totalBullets);
    }

    public bool Cheating()
    {
        bool shot = GetShotResult();
        LoadRevolver();
        return shot;
    }

    public void RemoveShot() // removes a shot from the revolver
    {
        totalBullets--;
        totalBullets = Math.Max(0, totalBullets);
        _paperUI.SetRevolverBullets(totalBullets);
        Debug.Log("total bullets: " + totalBullets);
    }

    public bool GetShotResult()
    {
        int roll = Random.Range(0, 6);

        if (roll < totalBullets)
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
        IPlayRandomAudioClip.PlayRandomAudioClipOneShot(blankClip, _audioSource, 1,1,1);
        _musicManager.SetState(MusicManager.MusicState.Game);
    }
    
    // Shoot without return for debug ui
    public void DEBUGSHOOT() => Shoot(GetShotResult());
}
