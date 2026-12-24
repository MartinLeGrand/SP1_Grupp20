using System;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
 
public class TarotCardObject : MonoBehaviour, IInteractable, IHoldTarget
{
    [Header("References")]    
    [SerializeField] private GameObject tarotDock;
    [SerializeField] private MeshRenderer tarotCardRenderer;
    [SerializeField] private Outline _outline;
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private TextMeshPro priceText;
    [SerializeField] private TooltipMagnifyingGlass tooltip;
    
    [Header("Return Settings")]
    [Tooltip("Higher = snappier return")]
    [SerializeField] private float returnSpeed = 6f;
    [SerializeField] private float snapDistance = 0.0025f;
    
    [Header("Audio Settings")]
    [SerializeField] private AudioClip[] pickupCardSounds;
    [SerializeField] private AudioClip[] dropCardSounds;
    [SerializeField] private AudioClip[] acceptCardSounds;
    
    [Header("Random Pitch (for pickup, drop, and accept)")]
    [Range(0f, 3f)]
    [SerializeField] private float minPitch =  0.9f;
    [Range(0f, 3f)]
    [SerializeField] private float maxPitch = 1.1f;
    
    [Header("Random Volume (for pickup, drop, and accept)")]
    [Range(0f, 3f)]
    [SerializeField] private float minVolume = 0.8f;
    [Range(0f, 3f)]
    [SerializeField] private float maxVolume = 1f;
    
    
    private PickupScript _pickupScript;
    private MouseInteractor _mouseInteractor;
    private Rigidbody _rigidbody;
    private ToggleVisibility _toggleVisibility;
    private ShopManager _shopManager;
    private TarotShop _tarotShop;
 
    // Set by Stock() every time the shop is restocked
    private EffectDefinition _effect;
    private bool _bought;
    private bool _applied;
    
    private bool _returningToDock = false;
    
    // Used if no dock is assigned: return to where the glass started
    private Vector3 _startPosition;
    private Vector3 HomePosition => tarotDock != null ? tarotDock.transform.position : _startPosition;
    
    public bool Bought => _bought;
    public bool Unapplied => _bought && !_applied;
    
    public EffectDefinition Effect => _effect;
    public GameObject TarotDock => tarotDock;
    
    private void Awake()
    {
        _pickupScript = FindFirstObjectByType<PickupScript>();
        _mouseInteractor = FindFirstObjectByType<MouseInteractor>();
        _shopManager = FindFirstObjectByType<ShopManager>();
        _tarotShop = FindFirstObjectByType<TarotShop>();
        
        _rigidbody = GetComponent<Rigidbody>();
        _toggleVisibility = GetComponent<ToggleVisibility>();
 
        _startPosition = transform.position;
    }
    
    // Turns this slot into the given card, ready to be bought
    public void Stock(EffectDefinition effect)
    {
        _effect = effect;
        _bought = false;
        _applied = false;
        
        tooltip.SetTexts(effect.MagnifyingGlassTooltip, effect.LoreTooltip);
        tarotCardRenderer.material.mainTexture = effect.CardSprite.texture;
        
        // The card may still have been flying home when the shop was closed
        _returningToDock = false;
        _rigidbody.linearVelocity = Vector3.zero;
        _rigidbody.position = HomePosition;
        transform.position = HomePosition;
        
        _toggleVisibility.SetVisibility(true);
        SetPriceText(effect.Price.ToString());
    }
    
    // Empties the slot when there is no card left to offer
    public void Clear()
    {
        _effect = null;
        _bought = false;
        _toggleVisibility.SetVisibility(false);
        SetPriceText(string.Empty);
    }
    
    private void SetPriceText(string text)
    {
        if (priceText != null)
            priceText.text = text;
    }
    
    private void FixedUpdate()
    {
        if (!_returningToDock) return;
 
        // Frame-rate independent ease-out
        float t = 1f - Mathf.Exp(-returnSpeed * Time.fixedDeltaTime);
        Vector3 newPos = Vector3.Lerp(_rigidbody.position, HomePosition, t);
 
        _rigidbody.MovePosition(newPos);
 
        if (Vector3.Distance(newPos, HomePosition) <= snapDistance)
            FinishReturn();
    }
    
    void IInteractable.OnInteract(InputAction.CallbackContext context)
    {
        // You can only pick up a card after paying for it
        if (context.performed && _bought)
        {
            _pickupScript.Pickup(gameObject);
        }
 
        if (context.canceled)
        {
            _pickupScript.DropAll();
        }
    }
 
    void IInteractable.OnSecondaryInteract(InputAction.CallbackContext context)
    {
        if (context.performed)
            AttemptBuy();
    }
    
    Vector3 IInteractable.ComparisonOffset() => tarotCardRenderer.gameObject.transform.localPosition;
    
    private void AttemptBuy()
    {
        if (_bought || _effect == null) return;
        if (!_shopManager.CanBuy) return;   // starting money not rolled yet
        if (!_tarotShop.HasEmptyDie()) return;
        if (!_shopManager.TrySpend(_effect.Price, false)) return;   // false = not a die
        
        _bought = true;
        SetPriceText(string.Empty);
    }
 
    bool IInteractable.CanInteract()
    {
        return !_returningToDock;
    }
 
    void IInteractable.OnBecomeCurrentInteractable(bool isInteractable)
    {
        if (_outline != null)
            _outline.enabled = isInteractable;
    }
    
    void IHoldTarget.OnPickup()
    {
        _outline.enabled = false;
        _mouseInteractor.FreezeHoldTargetHeight(true);
        float volume = UnityEngine.Random.Range(minVolume, maxVolume);
        IPlayRandomAudioClip.PlayRandomAudioClipOneShot(pickupCardSounds, audioSource, volume, minPitch, maxPitch);
    }
 
    void IHoldTarget.OnDrop()
    {
        _outline.enabled = false;
        _mouseInteractor.FreezeHoldTargetHeight(false);
        float volume = UnityEngine.Random.Range(minVolume, maxVolume);
        IPlayRandomAudioClip.PlayRandomAudioClipOneShot(dropCardSounds, audioSource, volume, minPitch, maxPitch);
 
        // If something under the mouse accepted us, we're done (the die destroys the card).
        if (TryDropOnReceiver())
            return;
 
        ReturnToDock();
    }
    
    private bool TryDropOnReceiver()
    {
        DropTargetReturn target = _mouseInteractor.DropTargetValid(gameObject);
 
        if (target.dropTargetWilling)
        {
            float volume = UnityEngine.Random.Range(minVolume, maxVolume);
            IPlayRandomAudioClip.PlayRandomAudioClipOneShot(acceptCardSounds, audioSource, volume, minPitch, maxPitch);
 
            _toggleVisibility.SetVisibility(false);
 
            _applied = true;
            
            ReturnToDock();
            
            return target.dropReceiver.ReceiveDrop(gameObject);
        }
        
        return false;
    }
    
    private void ReturnToDock()
    {
        if (_returningToDock) return;
 
        _returningToDock = true;
 
        // Kill leftover momentum from being held so it doesn't fight the return
        _rigidbody.linearVelocity = Vector3.zero;
    }
    
    private void FinishReturn()
    {
        _rigidbody.position = HomePosition;
 
        // Zero the velocity again so it doesn't drift off through the table
        _rigidbody.linearVelocity = Vector3.zero;
 
        _returningToDock = false;
    }
}