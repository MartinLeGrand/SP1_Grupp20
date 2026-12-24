using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
public class MouseInteractor : MonoBehaviour
{
    [Header("Interaction Settings")]
    public bool followMouse = true;
    [Tooltip("Which collision layers block the mouse and along with that the collision sphere?")]
    [SerializeField] private LayerMask mouseBlockLayer;
    [SerializeField] private List<GameObject> interactionCandidates;
    [SerializeField] private GameObject currentInteractable;
    [SerializeField] private Camera _camera;
    
    private Rigidbody _rigidbody;
    private PickupScript _pickupScript;
    private IInteractable _activeLeftInteractable;
    private IInteractable _activeRightInteractable;
    private IInteractable _currentInteractableComponent;
    
    private Vector3 _mouseWorldPosition;
    
    private readonly List<GameObject> _interactionSuspenders = new List<GameObject>();
    public bool IsInteractionSuspended => _interactionSuspenders.Count > 0;
    public bool IsInteracting => (!IsInteractionSuspended && currentInteractable != null) || _activeLeftInteractable != null;

    private bool _freezeHeight;

    void Awake()
    {
        _rigidbody = GetComponent<Rigidbody>();
        _pickupScript = GetComponent<PickupScript>();
    }

    void Update()
    {
        ApplyClosestCandidate();
    }

    void FixedUpdate()
    {
        SetInteractionSpherePosition();
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.TryGetComponent<IInteractable>(out var interactable))
        {
            interactionCandidates.Add(other.gameObject);
        }
    }
    private void OnTriggerExit(Collider other)
    {
        if (interactionCandidates.Contains(other.gameObject))
        {
            interactionCandidates.Remove(other.gameObject);
        }
    }
    
    public void OnLeftClick(InputAction.CallbackContext context)
    {
        if (context.started)
        {
            _activeLeftInteractable = null;

            if (!IsInteractionSuspended && currentInteractable != null &&
                currentInteractable.TryGetComponent<IInteractable>(out var interactable))
            {
                _activeLeftInteractable = interactable;
                _activeLeftInteractable.OnInteract(context);
            }
        }
        else if (context.canceled)
        {
            _activeLeftInteractable?.OnInteract(context);
            _activeLeftInteractable = null;
        }
        else 
        {
            _activeLeftInteractable?.OnInteract(context);
        }
    }

    public void OnRightClick(InputAction.CallbackContext context)
    {
        if (context.started)
        {
            _activeRightInteractable = null;

            // While something (the magnifying glass) suspends interaction,
            // right clicks go to that object instead of what is under the mouse
            GameObject target = IsInteractionSuspended
                ? _interactionSuspenders[_interactionSuspenders.Count - 1]
                : currentInteractable;

            if (target != null && target.TryGetComponent<IInteractable>(out var interactable))
            {
                _activeRightInteractable = interactable;
                _activeRightInteractable.OnSecondaryInteract(context);
            }
        }
        else if (context.performed)
        {
            _activeRightInteractable?.OnSecondaryInteract(context);
        }
        else if (context.canceled)
        {
            _activeRightInteractable?.OnSecondaryInteract(context);
            _activeRightInteractable = null;
        }
    }

    public void SuspendInteraction(GameObject owner)
    {
        _interactionSuspenders.Add(owner);
    }

    public void ResumeInteraction(GameObject owner)
    {
        _interactionSuspenders.Remove(owner);
    }

    public void FreezeHoldTargetHeight(bool freeze)
    {
        _freezeHeight = freeze;
    }

    public DropTargetReturn DropTargetValid(GameObject droppedObject)
    {
        // tried dropping on an object that doesnt exist
        if (IsInteractionSuspended || currentInteractable == null)
            return new DropTargetReturn(false, false, null);
        
        // if the object we are interacting with does exist, check if its a drop receiver 
        if (currentInteractable.TryGetComponent<IDropReceiver>(out var dropReceiver))
        {
            // check if its a willing drop receiver
            if (dropReceiver.WillingToReceiveDrop(droppedObject))
                return new DropTargetReturn(true, true, dropReceiver);
            
            // if its not willing
            return new DropTargetReturn(true, false, dropReceiver);
        }
        
        return new DropTargetReturn(false, false, null);
    }
    
    private Vector3 GetMouseWorldPosition()
    {
        RaycastHit hit;
        Ray ray = _camera.ScreenPointToRay(Input.mousePosition);

        if (Physics.Raycast(ray, out hit,  Mathf.Infinity, mouseBlockLayer))
        {
            _mouseWorldPosition = hit.point;
        }
        return _mouseWorldPosition;
    }
    
    private void SetInteractionSpherePosition()
    {
        Vector3 mouseWorldPosition = GetMouseWorldPosition();
        
        if (_freezeHeight)
            mouseWorldPosition.y = 0;
        
        _rigidbody.MovePosition(mouseWorldPosition);
    }

    private void ApplyClosestCandidate()
    {
        GameObject newCandidate = IsInteractionSuspended ? null : GetClosestInteractibleCandidate();

        // Nothing changed
        if (newCandidate == currentInteractable)
            return;

        // Turn off the old one (may be null or already destroyed)
        if (currentInteractable != null && _currentInteractableComponent != null)
            _currentInteractableComponent.OnBecomeCurrentInteractable(false);

        currentInteractable = newCandidate;
        _currentInteractableComponent = null;

        // Turn on the new one (newCandidate may be null, which is fine)
        if (newCandidate != null &&
            newCandidate.TryGetComponent<IInteractable>(out var interactable))
        {
            _currentInteractableComponent = interactable;
            interactable.OnBecomeCurrentInteractable(true);
        }
    }
    private GameObject GetClosestInteractibleCandidate()
    {
        float closestDistance = float.MaxValue;
        GameObject closestCandidate = null;

        // Clean out destroyed or disabled objects first
        interactionCandidates.RemoveAll(c => c == null || !c.activeInHierarchy);

        foreach (var candidate in interactionCandidates)
        {
            if (!candidate.TryGetComponent<IInteractable>(out var interactable)) continue;
            
            // held objects cant be interaction candidates
            if (_pickupScript.IsHeld(candidate)) continue;
            
            if (!interactable.CanInteract()) continue;

            // Skip anything that is currently hidden
            if (candidate.TryGetComponent(out ToggleVisibility toggleVisibility) && !toggleVisibility.isVisible)
                continue;

            float testDistance = Vector3.Distance(transform.position, candidate.transform.position + interactable.ComparisonOffset());
            if (testDistance < closestDistance)
            {
                closestDistance = testDistance;
                closestCandidate = candidate;
            }
        }
        return closestCandidate;
    }
}