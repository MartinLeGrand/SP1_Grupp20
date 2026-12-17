using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;

public class InteractibleUnityEvent : MonoBehaviour, IInteractable
{
    [SerializeField] private UnityEvent onInteract;
    [SerializeField] private UnityEvent onSecondaryInteract;
    
    [SerializeField] private CameraManager.ELookDirection lookDirectionToInteract;
    
    private CameraManager _cameraManager;
    
    private Outline _outline;

    private void Awake()
    {
        if (TryGetComponent(out Outline outline))
        {
            _outline = outline;
        }
            
        
        _cameraManager = FindFirstObjectByType<CameraManager>();
    }

    void IInteractable.OnInteract(InputAction.CallbackContext context)
    {
        if (context.started)
            onInteract.Invoke();
    }

    void IInteractable.OnSecondaryInteract(InputAction.CallbackContext context)
    {
        if (context.started)
            onSecondaryInteract.Invoke();
    }
    
    void IInteractable.OnBecomeCurrentInteractable(bool isInteractable)
    {
        if (_outline != null)
            _outline.enabled = isInteractable;
    }

    bool IInteractable.CanInteract()
    {
        if (_cameraManager.LookDirection == lookDirectionToInteract)
            return true;
        return false;
    }
    
    Vector3 IInteractable.ComparisonOffset() => new Vector3();
}
