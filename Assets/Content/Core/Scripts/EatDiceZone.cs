using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class EatDiceZone : MonoBehaviour, IDropReceiver, IInteractable
{
    private DiceManager _diceManager;
    private GameStateManager _gameStateManager;
    private CameraManager _cameraManager;
    

    [SerializeField] private AudioClip[] eat1DieSounds;
    [SerializeField] private AudioClip[] eat2DieSounds;
    [SerializeField] private AudioClip[] eat3DieSounds;
    [SerializeField] private AudioClip[] eat4DieSounds;
    [SerializeField] private AudioClip[] eat5DieSounds;
    private AudioSource _audioSource;
    
    private int _diceAmountEaten;

    private void Awake()
    {
        _cameraManager = FindFirstObjectByType<CameraManager>();
        _diceManager = FindFirstObjectByType<DiceManager>();
        _gameStateManager = FindFirstObjectByType<GameStateManager>();
        
        _audioSource = GetComponent<AudioSource>();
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

    // We only need the CanInteract from the IInteractable so everything else just returns immediately
    void IInteractable.OnInteract(InputAction.CallbackContext context){return;}
    void IInteractable.OnSecondaryInteract(InputAction.CallbackContext context){return;}
    void IInteractable.OnBecomeCurrentInteractable(bool isInteractable){return;}

    bool IInteractable.CanInteract()
    {
        return _cameraManager.LookDirection == CameraManager.ELookDirection.Down;}

    bool IDropReceiver.WillingToReceiveDrop(GameObject droppedObject)
    {
        if (droppedObject.TryGetComponent<DiceBehaviour>(out var die))
        {
            if (_gameStateManager.Phase != GameStateManager.GamePhase.Game)
                return false;
            
            if (die.IsFresh || die.IsCocked || die.Instance == null)
                return false;
            
            return true;
        }
        // dropped item was not a die, so we dont want it
        return false;
    }
    
    bool IDropReceiver.ReceiveDrop(GameObject droppedObject)
    {
        droppedObject.TryGetComponent<DiceBehaviour>(out var die);

        _diceAmountEaten++;
        
        // On Destroy dice already remove themselves from the manager, so no need to do it here.
        Destroy(die.gameObject);
        
        Debug.Log("Die eaten");
        return true;
    }
    // OnDropReceived starts a counter, then the counter adds up all the dice for a frame, then next frame we count how many dice are dropped and do shit from there
}
