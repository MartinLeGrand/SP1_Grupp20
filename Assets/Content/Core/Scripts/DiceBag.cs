using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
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
    
    [SerializeField] private float holdTimeToInteract = 0.5f;
    
    [SerializeField] private List<DieDefinition> dice;
    
    [Header("References")]
    [SerializeField] private Outline _outline;
    
    [Header("Audio")]
    [SerializeField] AudioClip[] diceIntoBagSounds;
    [SerializeField] AudioClip[] diceOutOfBagSounds;

    // Other GameObjects in the scene
    private PickupScript _pickupScript;
    private DiceManager _diceManager;
    private GameStateManager _gameStateManager;
    private CheatingManager _cheatingManager;
    private TutorialManager _tutorialManager;
    private CameraManager _cameraManager;

    
    // Other components on the dice
    private GameObject _diceSpawnPoint;
    private AudioSource _audioSource;
    
    private int _tutorialDiceReceived = 0;
    private float _timeSinceInteract = 0;
    private bool _interacted = false;
    private bool _checkForInteract = false;

    private bool _isInteractable = false;
    
    public int DiceInBag => dice.Count;

    
    void Awake()
    {
        _diceSpawnPoint = GameObject.Find("DiceSpawnPoint");
        
        _audioSource = GetComponent<AudioSource>();
        
        
        //Make DAMN sure there is never another one of these fuckass scripts in the world or ill bite your face off
        _pickupScript = FindFirstObjectByType<PickupScript>();
        _diceManager = FindFirstObjectByType<DiceManager>();
        _gameStateManager = FindFirstObjectByType<GameStateManager>();
        _cheatingManager = FindFirstObjectByType<CheatingManager>();
        _tutorialManager = FindFirstObjectByType<TutorialManager>();
        _cameraManager = FindFirstObjectByType<CameraManager>();
    }

    private void Update()
    {
        InteractCheck();
    }

    void IInteractable.OnInteract(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            _interacted = false;
            _checkForInteract = true;
            _timeSinceInteract = 0f;
        }
        else if (context.canceled)
        {
            _interacted = false;
            _checkForInteract = false;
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
        _isInteractable = isInteractable;
        if (_outline != null)
            _outline.enabled = isInteractable;
    }

    bool IInteractable.CanInteract()
    {
        if (_cameraManager.LookDirection == CameraManager.ELookDirection.Up) return false;
        return !_diceManager.InteractionLocked;
    }

    bool IDropReceiver.WillingToReceiveDrop(GameObject gameObject)
    {
        if (gameObject.TryGetComponent<DiceBehaviour>(out var die))
        {
            if (die.IsFresh || die.Definition == null)
                return false;
            if (die.IsCocked)
                return false;
            
            return true;
        }
        // dropped item was not a die, so we dont want it
        return false;
    }
    
    bool IDropReceiver.ReceiveDrop(GameObject gameObject)
    {
        gameObject.TryGetComponent<DiceBehaviour>(out var die);
        
        // if (die.IsFresh || die.Definition == null)
        //     return false;
        // if (die.IsCocked)
        //     return false;
        
        // Cheating manager makes sure cheating is only possible in Game Phase, so this is safe
        _cheatingManager.ReportCheat(CheatingManager.CheatType.ReturnedToBag);
        AddDie(die.Definition);
        Destroy(die.gameObject);

        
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
    public void AddDie(DieDefinition definition)
    {
        IPlayRandomAudioClip.PlayRandomAudioClipOneShot(diceIntoBagSounds, _audioSource, 1, 1, 1);
        if (definition != null)
            dice.Add(definition);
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
        
        DieDefinition definition = dice[diceToDraw];

        if (definition == null)
            return BagDrawReturn.Error;
        
        dice.RemoveAt(diceToDraw);
        
        GameObject die = Instantiate(definition.prefab, _diceSpawnPoint.transform.position, _diceSpawnPoint.transform.rotation);

        if (die.TryGetComponent<DiceBehaviour>(out var diceBehaviour))
        {
            diceBehaviour.Definition = definition;
            diceBehaviour.SetDieFresh(true);
        }

        _pickupScript.Pickup(die);
        
        // ShuffleBag();

        return BagDrawReturn.Drawn;
    }

    public void ShuffleBag()
    {
        // This method was stolen from a comment on the Unity forums, it's stored in Assets/Content/Core/Tools/ListFunctions.cs
        dice.Shuffle();
    }

    private void InteractCheck()
    {
        if (_checkForInteract && !_interacted)
        {
            if (_isInteractable)
            {
                _timeSinceInteract += Time.deltaTime;
                Debug.Log("Interact time" +  _timeSinceInteract.ToString("F2"));
                if (_timeSinceInteract >= holdTimeToInteract)
                {
                    _interacted = true;
                    BagInteract();
                }
            }
            else if (!_isInteractable)
                _timeSinceInteract -= Time.deltaTime;
        }
    }
    
    private void BagInteract()
    {
        switch (_gameStateManager.Phase)
        {
            case GameStateManager.GamePhase.Game:
            DrawMaxLegalDice();
            break;
            case GameStateManager.GamePhase.Shop:
            while (DiceInBag > 0)
            {
                if (DrawDieFromBag(true) != BagDrawReturn.Drawn)
                    break;
            }
            break;
        }
    }
    
    private void HandleDrawResult(BagDrawReturn result)
    {
        switch (result)
        {
            case BagDrawReturn.Drawn:
                IPlayRandomAudioClip.PlayRandomAudioClipOneShot(diceOutOfBagSounds, _audioSource, 1, 1, 1);
                break;
            case BagDrawReturn.AtLimit:  /* reject sound, shake, UI hint */ 
                
                break;
            case BagDrawReturn.BagEmpty: /* empty-bag feedback */ 
                
                break;
            case BagDrawReturn.Error: /* only happens if die prefab is set up wrong */    
                dice.RemoveAll(d => d == null || d.prefab == null);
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
}
