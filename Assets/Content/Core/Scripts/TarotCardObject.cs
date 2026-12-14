using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class TarotCardObject : MonoBehaviour, IInteractable, IHoldTarget
{
    [SerializeField] private EffectDefinition tarotCardEffect;

    private MeshRenderer tarotCardRenderer;
    private Outline _outline;
    
    private PickupScript _pickupScript;
    private MouseInteractor _mouseInteractor;
    
    private void Awake()
    {
        _pickupScript = FindFirstObjectByType<PickupScript>();
        _mouseInteractor = FindFirstObjectByType<MouseInteractor>();
        
        _outline = GetComponent<Outline>();
        tarotCardRenderer = GetComponent<MeshRenderer>();
        
        tarotCardRenderer.material.mainTexture = tarotCardEffect.CardSprite;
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
        _mouseInteractor.SuspendInteraction(gameObject);
    }

    void IHoldTarget.OnDrop()
    {
        _outline.enabled = false;
        _mouseInteractor.FreezeHoldTargetHeight(false);
        _mouseInteractor.ResumeInteraction(gameObject);
    }
}
