using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Serialization;
using UnityEngine.XR;
using Random = UnityEngine.Random;

public class DiceBag : MonoBehaviour, IInteractable, IDropReceiver
{
    public enum BagDrawReturn
    {
        Drawn,
        BagEmpty,
        AtLimit,
        Error,
        Locked
    }
    
    [SerializeField] private List<DieInstance> dice;
    
    [FormerlySerializedAs("_outline")]
    [Header("References")]
    [SerializeField] private Outline outline;

    [Header("Audio")] [SerializeField] private int maxSoundsPlayingPerFrame = 6;
    [SerializeField] private AudioClip[] diceIntoBagSounds;
    [SerializeField] private AudioClip[] diceOutOfBagSounds;

    // Other GameObjects in the scene
    private PickupScript _pickupScript;
    private DiceManager _diceManager;
    private GameStateManager _gameStateManager;
    private CheatingManager _cheatingManager;
    private TutorialManager _tutorialManager;
    private CameraManager _cameraManager;
    private ShopManager _shopManager;

    
    // Other components on the dice
    private GameObject _diceSpawnPoint;
    private AudioSource _audioSource;
    private TextMeshPro _pickupText;
    private ToggleVisibility _toggleVisibility;
    
    private int _tutorialDiceReceived = 0;
    private bool _holdingInteract = false;

    private int _dicePulledThisFrame = 0;
    private int _diceStowedThisFrame = 0;

    
    public int DiceInBag => dice.Count;

    public Vector3 ReturnTarget => _diceSpawnPoint.transform.position;
    
    // used by the tarot shop to check if tarots are owned
    public IReadOnlyList<DieInstance> Dice => dice;
    
    void Awake()
    {
        _diceSpawnPoint = GameObject.Find("DiceSpawnPoint");
        
        _audioSource = GetComponent<AudioSource>();
        _toggleVisibility = GetComponent<ToggleVisibility>();
        _pickupText = GetComponentInChildren<TextMeshPro>();
        
        
        //Make DAMN sure there is never another one of these fuckass scripts in the world or ill bite your face off
        _pickupScript = FindFirstObjectByType<PickupScript>();
        _diceManager = FindFirstObjectByType<DiceManager>();
        _gameStateManager = FindFirstObjectByType<GameStateManager>();
        _cheatingManager = FindFirstObjectByType<CheatingManager>();
        _tutorialManager = FindFirstObjectByType<TutorialManager>();
        _cameraManager = FindFirstObjectByType<CameraManager>();
        _shopManager =  FindFirstObjectByType<ShopManager>();
    }

    private void Start()
    {
        _pickupText.SetText(DiceInBag.ToString());
    }

    private void LateUpdate()
    {
        if (_dicePulledThisFrame > 0)
        {
            int soundsToPlay = Mathf.Min(_dicePulledThisFrame, maxSoundsPlayingPerFrame);
            for (int i = 0; i < soundsToPlay; i++)
            {
                IPlayRandomAudioClip.PlayRandomAudioClipOneShot(diceOutOfBagSounds, _audioSource, 1, 1, 1);
            }
        }

        if (_diceStowedThisFrame > 0)
        {
            int soundsToPlay = Mathf.Min(_diceStowedThisFrame, maxSoundsPlayingPerFrame);
            for (int i = 0; i < soundsToPlay; i++)
            {
                IPlayRandomAudioClip.PlayRandomAudioClipOneShot(diceIntoBagSounds, _audioSource, 1, 1, 1);
            }
        }
        
        _dicePulledThisFrame = 0;
        _diceStowedThisFrame = 0;
    }

    void IInteractable.OnInteract(InputAction.CallbackContext context)
    {
        if (context.performed)
            _holdingInteract = true;

        if (context.canceled)
        {
            _holdingInteract = false;
            _pickupScript.DropAll();
        }
    }
    
    void IInteractable.OnSecondaryInteract(InputAction.CallbackContext context)
    {
        if (context.performed && _pickupScript.IsHolding)
            HandleDrawResult(DrawDieFromBag(false));
    }
    
    void IInteractable.OnBecomeCurrentInteractable(bool isInteractable)
    {
        if (outline != null)
            outline.enabled = isInteractable;
        
        if (_holdingInteract && !isInteractable)
            BagInteract();
    }

    bool IInteractable.CanInteract()
    {
        if (_cameraManager.LookDirection == CameraManager.ELookDirection.Up || _diceManager.InteractionLocked) return false;
        return true;
    }

    Vector3 IInteractable.ComparisonOffset() => new Vector3();

    bool IDropReceiver.WillingToReceiveDrop(GameObject gameObject)
    {
        if (gameObject.TryGetComponent<DiceBehaviour>(out var die))
        {
            if (die.State == DiceBehaviour.DieState.Returning) return false;
            if (die.IsFresh || die.Instance == null) return false;
            if (die.IsCocked) return false;
            
            return true;
        }
        return false;
    }
    
    bool IDropReceiver.ReceiveDrop(GameObject gameObject)
    {
        gameObject.TryGetComponent<DiceBehaviour>(out var die);
        
        _cheatingManager.ReportCheat(CheatingManager.CheatType.ReturnedToBag);
        
        AddDie(die.Instance);
        _diceManager.DetachDie(die);
        die.PlayReturnToBag(true, ReturnTarget);

        if (_gameStateManager.Phase == GameStateManager.GamePhase.Tutorial)
        {
            _tutorialDiceReceived++;
            if (_tutorialDiceReceived >= 4)
            {
                _tutorialManager.LeaveTutorial();
            }
        }
        
        return true;
    }
    
    // Will be used later in the shop
    public void AddDie(DieInstance instance)
    {
        if (instance != null)
        {
            dice.Add(instance);
            _diceStowedThisFrame++;
            _pickupText.SetText(DiceInBag.ToString());
        }
    }

    public BagDrawReturn DrawDieFromBag(bool overRideDiceLimit)
    {
        if (dice.Count == 0)
            return BagDrawReturn.BagEmpty;
        
        if (_diceManager.InteractionLocked)
            return BagDrawReturn.Locked;
        
        if (!_diceManager.HasRoomForDie && !overRideDiceLimit)
            return BagDrawReturn.AtLimit;
        
        int diceToDraw = Random.Range(0, dice.Count);
        
        DieInstance instance = dice[diceToDraw];

        if (instance == null)
            return BagDrawReturn.Error;

        if (instance.DieDefinition == null)
            return BagDrawReturn.Error;
        
        dice.RemoveAt(diceToDraw);
        
        GameObject die = Instantiate(instance.DieDefinition.prefab, _diceSpawnPoint.transform.position, _diceSpawnPoint.transform.rotation);
        if (die.TryGetComponent<DiceBehaviour>(out var diceBehaviour))
        {
            diceBehaviour.Instance = instance;
            diceBehaviour.SetDieFresh(true);
        }

        _pickupScript.Pickup(die);
        
        // ShuffleBag();
        _pickupText.SetText(DiceInBag.ToString());

        return BagDrawReturn.Drawn;
    }

    public void ShuffleBag()
    {
        // This method was stolen from a comment on the Unity forums, it's stored in Assets/Content/Core/Tools/ListFunctions.cs
        dice.Shuffle();
    }
    
    private void BagInteract()
    {
        switch (_gameStateManager.Phase)
        {
            case GameStateManager.GamePhase.Game:
            case GameStateManager.GamePhase.Shop:
                DrawMaxLegalDice(); // DiceLimit now handles the difference between the phases
                break;
        }
    }
    
    private void HandleDrawResult(BagDrawReturn result)
    {
        switch (result)
        {
            case BagDrawReturn.Drawn:
                _dicePulledThisFrame++;
                break;
            case BagDrawReturn.AtLimit:  /* reject sound, shake, UI hint */ 
                
                break;
            case BagDrawReturn.BagEmpty: /* empty-bag feedback */ 
                
                break;
            case BagDrawReturn.Error: /* only happens if die prefab is set up wrong */    
                dice.RemoveAll(d => d == null || d.DieDefinition == null || d.DieDefinition.prefab == null);
                Debug.LogWarning("Bag contained invalid die. All invalid dice removed from bag, check DieDefinitions!", this); 
                
                break;
        }
    }
    
    private void DrawMaxLegalDice()
    {
        int roomLeft = _diceManager.DiceLimit - _diceManager.DiceInPlay;
        int drawCount = Mathf.Min(roomLeft, DiceInBag);

        if (drawCount <= 0)
        {
            HandleDrawResult(DiceInBag == 0 ? BagDrawReturn.BagEmpty : BagDrawReturn.AtLimit);
            return;
        }

        for (int i = 0; i < drawCount; i++)
        {
            BagDrawReturn result = DrawDieFromBag(false);

            if (result != BagDrawReturn.Drawn)
            {
                HandleDrawResult(result);
                break;
            }

            // Only the first die in a multi-draw reports Drawn
            if (i == 0)
                HandleDrawResult(result);
        }
    }

    private void BagReturnAnimation(bool quick)
    {
        
    }
}
