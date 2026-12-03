using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;


[RequireComponent(typeof(Outline))]
public class InteractibleUnityEvent : MonoBehaviour, IInteractable
{
    [SerializeField] private UnityEvent onInteract;
    [SerializeField] private UnityEvent onSecondaryInteract;
    
    private Outline _outline;

    private void Awake()
    {
        _outline = GetComponent<Outline>();
    }

    void IInteractable.OnInteract(InputAction.CallbackContext context)
    {
        onInteract.Invoke();
    }

    void IInteractable.OnSecondaryInteract(InputAction.CallbackContext context)
    {
        onSecondaryInteract.Invoke();
    }
    
    void IInteractable.OnBecomeCurrentInteractable(bool isInteractable)
    {
        if (_outline != null)
            _outline.enabled = isInteractable;
    }

    bool IInteractable.CanInteract()
    {
        return true;
    }
}
