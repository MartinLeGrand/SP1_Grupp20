using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class TarotCardObject : MonoBehaviour, IInteractable, IHoldTarget
{
    
    [SerializeField] private EffectDefinition tarotCardEffect;
    [SerializeField] private GameObject tarotDock;
    
    [Header("Return Settings")]
    [Tooltip("Higher = snappier return")]
    [SerializeField] private float returnSpeed = 6f;
    [SerializeField] private float snapDistance = 0.0025f;
    
    [SerializeField] private MeshRenderer tarotCardRenderer;
    [SerializeField] private Outline _outline;
    private TooltipMagnifyingGlass _tooltip;
    
    private PickupScript _pickupScript;
    private MouseInteractor _mouseInteractor;
    private Rigidbody _rigidbody;

    private bool _bought = true;
    
    private bool _returningToDock = false;
    
    // Used if no dock is assigned: return to where the glass started
    private Vector3 _startPosition;
    private Vector3 HomePosition => tarotDock != null ? tarotDock.transform.position : _startPosition;
    
    public bool Bought => _bought;
    
    public EffectDefinition Effect => tarotCardEffect;
    
    private void Awake()
    {
        _pickupScript = FindFirstObjectByType<PickupScript>();
        _mouseInteractor = FindFirstObjectByType<MouseInteractor>();
        
        _tooltip = GetComponent<TooltipMagnifyingGlass>();
        _rigidbody = GetComponent<Rigidbody>();

        _tooltip.tooltipText = tarotCardEffect.MagnifyingGlassTooltip;
        tarotCardRenderer.material.mainTexture = tarotCardEffect.CardSprite;
        
        _startPosition = transform.position;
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
        if (context.performed)
        {
            _pickupScript.Pickup(gameObject);
        }

        if (context.canceled)
        {
            _pickupScript.DropAll();
        }
    }

    void IInteractable.OnSecondaryInteract(InputAction.CallbackContext context) { return; }

    bool IInteractable.CanInteract()
    {
        return true;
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
    }

    void IHoldTarget.OnDrop()
    {
        _outline.enabled = false;
        _mouseInteractor.FreezeHoldTargetHeight(false);

        // If something under the mouse accepted us, we're done (the die destroys the card).
        if (TryDropOnReceiver())
            return;

        ReturnToDock();
    }
    
    private bool TryDropOnReceiver()
    {
        DropTargetReturn target = _mouseInteractor.DropTargetValid(gameObject);

        if (target.dropTargetWilling)
            return target.dropReceiver.ReceiveDrop(gameObject);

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
