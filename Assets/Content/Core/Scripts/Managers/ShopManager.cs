using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

public class ShopManager : MonoBehaviour
{
    private GameStateManager _gameStateManager;
    private DiceManager _diceManager;
    private PickupScript _pickupScript;
    private PaperUI _paperUI;
    private RevolverSystem _revolverSystem;
    private TutorialManager _tutorialManager;
    
    private AudioSource _audioSource;
    
    [SerializeField] private List<ShopDie> _shopDice;

    [SerializeField] private GameObject shop; 
    
    [SerializeField] private int dieBuyLimit = 3;

    [SerializeField] private int costToRemoveBullet = 10;
    
    [SerializeField] private int amountOfDiceThrownInShop = 10;
    
    [SerializeField] private TarotShop tarotShop;
    
    [SerializeField] private int cheapThreshold = 1;
    [SerializeField] AudioClip[] cheapBuySounds;
    [SerializeField] private int normalThreshold = 15;
    [SerializeField] AudioClip[] normalBuySounds;
    [SerializeField] private int expensiveThreshold = 30;
    [SerializeField] AudioClip[] expensiveBuySounds;

    [Header("Random Pitch")]
    [Range(0f, 3f)]
    [SerializeField] private float minPitch = 0.8f;
    [Range(0f, 3f)]
    [SerializeField] private float maxPitch = 1.2f;

    [Header("Random Volume")]
    [Range(0f, 3f)]
    [SerializeField] private float minVolume = 0.8f;
    [Range(0f, 3f)]
    [SerializeField] private float maxVolume = 1f;


    private int _diceBought = 0;
    
    private bool _startingMoneyDecided = false;
    public bool CanBuy => _startingMoneyDecided;
    public int MaxDiceThrownInShop => amountOfDiceThrownInShop;
    
    private bool diceLimitReached => _diceBought >= dieBuyLimit;
    
    private int _money = 0;
    
    private void Awake()
    {
        _gameStateManager = FindFirstObjectByType<GameStateManager>();
        _diceManager = FindFirstObjectByType<DiceManager>();
        _pickupScript = FindFirstObjectByType<PickupScript>();
        _paperUI = FindFirstObjectByType<PaperUI>();
        _revolverSystem =  FindFirstObjectByType<RevolverSystem>();
        _tutorialManager = FindFirstObjectByType<TutorialManager>();
        
        _audioSource = GetComponent<AudioSource>();
    }

    void Start()
    {
        shop.SetActive(false);
    }
    
    public bool TrySpend(int cost, bool isDie)
    {
        if (cost <= _money)
        {
            if (isDie)
            {
                if (diceLimitReached) return false;

                _diceBought++;
                
                _paperUI.OnDieBought(_diceBought);
            }
            SetMoney(_money -= cost);
            Debug.Log(_money);
            
            SpendSFX(cost);
            return true;
        }
        return false;
    }

    public void RemoveBullet()
    {
        if (TrySpend(costToRemoveBullet, false))
            _revolverSystem.RemoveShot();
    }
    
    public void SetStartingMoney(int money)
    {
        if (_startingMoneyDecided)
        {
            Debug.LogWarning("Tried to set starting money twice in one shop phase!");
            return;
        }
        SetMoney(money);
        _startingMoneyDecided = true;
    }

    private void SpendSFX(int cost)
    {
        float volume = UnityEngine.Random.Range(minVolume, maxVolume);
        if (cost >= cheapThreshold)
            IPlayRandomAudioClip.PlayRandomAudioClipOneShot(cheapBuySounds, _audioSource, volume, minPitch, maxPitch);
        
        if (cost >= normalThreshold)
            IPlayRandomAudioClip.PlayRandomAudioClipOneShot(normalBuySounds, _audioSource, volume, minPitch, maxPitch);


        if (cost >= expensiveThreshold)
            IPlayRandomAudioClip.PlayRandomAudioClipOneShot(expensiveBuySounds, _audioSource, volume, minPitch, maxPitch);
    }
    
    private void SetMoney(int money)
    {
        _money = money;
        Debug.Log("Current money:" + _money);
        _paperUI.SetMoney(_money);
    }

    public void EnterShop()
    {
        shop.SetActive(true);
        foreach (ShopDie die in _shopDice)
        {
            die.ResetDie();
        }
        SetMoney(0);
        _startingMoneyDecided = false;
        _diceBought = 0;
        _diceManager.SetAllLocked(false);
        
        _pickupScript.DropAll();
        _diceManager.ReturnAllDiceToBag();

        if (_tutorialManager.DoTutorial && !_tutorialManager.ShopTutorialDone)
        {
            tarotShop.ShowShop(false);
            _tutorialManager.ShopTutorial();
        }
        else
        {
            if (_tutorialManager.DoTutorial && !_tutorialManager.TarotTutorialDone)
            {
                _tutorialManager.TarotTutorial();
            }
            tarotShop.ShowShop(true);
            tarotShop.Restock();
        }
    }
    
    public void LeaveShop()
    {
        if (_gameStateManager.Phase != GameStateManager.GamePhase.Shop) return;
        if (_diceManager.State != DiceManager.RollState.Finished) return;
        if (!_startingMoneyDecided) return;
        if (tarotShop.CheckForForgottenCards()) return;
        shop.SetActive(false);
        _diceManager.ReturnAllDiceToBag();
        _diceManager.SetAllLocked(false);
        _startingMoneyDecided = false;
        _diceBought = 0;
        _paperUI.UncheckAllDiceBought();

        // Game state set to Game after Shop until Dialogue is implemented and is
        // able to direct the player onto Game by itself
        
        //_gameStateManager.SetPhase(GameStateManager.GamePhase.Dialogue);
        AnimationManager.Instance.SetTriggerAnimationState("Shop");
        _gameStateManager.SetPhase(GameStateManager.GamePhase.Dialogue);
    }
}
