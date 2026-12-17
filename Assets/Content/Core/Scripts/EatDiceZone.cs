using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class EatDiceZone : MonoBehaviour, IDropReceiver, IInteractable
{
    private DiceManager _diceManager;
    private GameStateManager _gameStateManager;
    private CameraManager _cameraManager;
    private PickupScript _pickupScript;
    

    [SerializeField] private AudioClip[] eat1DieSounds;
    [SerializeField] private AudioClip[] eat2DieSounds;
    [SerializeField] private AudioClip[] eat3DieSounds;
    [SerializeField] private AudioClip[] eat4DieSounds;
    [SerializeField] private AudioClip[] eat5DieSounds;
    private AudioSource _audioSource;
    private Outline _outline;
    
    private int _diceAmountEaten;
    private static int _nomNomsRound;

    // public variable for other to see how many dice have been eaten this round
    public static int NomNomCount => _nomNomsRound;
    
    private void Awake()
    {
        _cameraManager = FindFirstObjectByType<CameraManager>();
        _diceManager = FindFirstObjectByType<DiceManager>();
        _gameStateManager = FindFirstObjectByType<GameStateManager>();
        _pickupScript = FindFirstObjectByType<PickupScript>();
        
        _audioSource = GetComponent<AudioSource>();
        _outline = GetComponent<Outline>();
    }

    private void LateUpdate()
    {
        switch (_diceAmountEaten)
        {
            case 0: 
                break;
            case 1:
                IPlayRandomAudioClip.PlayRandomAudioClip(eat1DieSounds, _audioSource, 1, 1, 1);
                break;
            case 2:
                IPlayRandomAudioClip.PlayRandomAudioClip(eat2DieSounds, _audioSource, 1, 1, 1);
                break;
            case 3:
                IPlayRandomAudioClip.PlayRandomAudioClip(eat3DieSounds, _audioSource, 1, 1, 1);
                break;
            case 4:
                IPlayRandomAudioClip.PlayRandomAudioClip(eat4DieSounds, _audioSource, 1, 1, 1);
                break;
            case 5:
                IPlayRandomAudioClip.PlayRandomAudioClip(eat5DieSounds, _audioSource, 1, 1, 1);
                break;
            default:
                IPlayRandomAudioClip.PlayRandomAudioClip(eat5DieSounds, _audioSource, 1, 1, 1);
                break;
        }

        _diceAmountEaten = 0;
    }

    // resets it for the next round
    public static void NomNomReset()
    {
        _nomNomsRound = 0;
    }
    
    // We only need the CanInteract from the IInteractable so everything else just returns immediately
    void IInteractable.OnInteract(InputAction.CallbackContext context){return;}
    void IInteractable.OnSecondaryInteract(InputAction.CallbackContext context){return;}

    void IInteractable.OnBecomeCurrentInteractable(bool isInteractable)
    {
        _outline.enabled = isInteractable;
    }

    bool IInteractable.CanInteract()
    {
        if (_cameraManager.LookDirection == CameraManager.ELookDirection.Up) return false;

        return IsDiceDropAvailable();
    }
    
    Vector3 IInteractable.ComparisonOffset() => new Vector3();

    bool IDropReceiver.WillingToReceiveDrop(GameObject droppedObject)
    {
        // && stops early, so CanEat only runs if a die was actually found
        return droppedObject.TryGetComponent<DiceBehaviour>(out var die) && CanEat(die);
    }
    
    bool IDropReceiver.ReceiveDrop(GameObject droppedObject)
    {
        droppedObject.TryGetComponent<DiceBehaviour>(out var die);

        _diceAmountEaten++;
        _nomNomsRound++;
        // On Destroy dice already remove themselves from the manager, so no need to do it here.
        Destroy(die.gameObject);
        
        Debug.Log("Die eaten");
        return true;
    }
    
    private bool CanEat(DiceBehaviour die)
    {
        return _gameStateManager.Phase == GameStateManager.GamePhase.Game
               && !die.IsFresh
               && !die.IsCocked
               && die.Instance != null;
    }


    private bool IsDiceDropAvailable()
    {
        // Passes CanEat itself (no parentheses), to be called for each held die
        return _pickupScript.IsHoldingAny<DiceBehaviour>(CanEat);
    }
    // OnDropReceived starts a counter, then the counter adds up all the dice for a frame, then next frame we count how many dice are dropped and do shit from there
}
