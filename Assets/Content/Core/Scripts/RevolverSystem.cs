using System;
using UnityEngine;
using System.Collections.Generic;
using UnityEngine.Events;
using Random = UnityEngine.Random;
public class RevolverSystem : MonoBehaviour
{
    
    private GameStateManager  _gameStateManager;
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

    private void Awake()
    {
        _audioSource = FindFirstObjectByType<AudioSource>();
        _gameStateManager =  FindFirstObjectByType<GameStateManager>();
        _paperUI = FindFirstObjectByType<PaperUI>();
    }

    public void LoadRevolver() // loads the revolver with a shot
    {
        totalBullets++;
        totalBullets = Math.Min(6, totalBullets);
        _paperUI.SetRevolverBullets(totalBullets);
        Debug.Log("total bullets: " + totalBullets);
    }

    public void Cheating() // shoots then loads
    {
        Shoot();
        LoadRevolver(); 
    }

    public void RemoveShot() // removes a shot from the revolver
    {
        totalBullets--;
        totalBullets = Math.Max(0, totalBullets);
        _paperUI.SetRevolverBullets(totalBullets);
        Debug.Log("total bullets: " + totalBullets);
    }

    public bool Shoot()
    {
        int shooting = 0;
        if (totalBullets != 0) // if total bullet count is not 0 it randomly rolls
        {
            shooting = Random.Range(totalBullets, 7); // rolls between X and 6, X is amout of bullets
            Debug.Log("shooting number: " + shooting);
        }
        
        if (shooting == 6) // if you get shooting gets 6,  invokes the onshot event 
        {
            OnShot.Invoke();
            IPlayRandomAudioClip.PlayRandomAudioClip(shotClip, _audioSource, 1,1,1);
            Debug.Log("You got shot");
            Application.Quit();
            return true;
        }
        else // if miss invokes the OnBlank Event
        {
            OnBlank.Invoke();
            IPlayRandomAudioClip.PlayRandomAudioClip(blankClip, _audioSource, 1,1,1);
            Debug.Log("It was a blank");
            return false;
        }
       
    }
}
