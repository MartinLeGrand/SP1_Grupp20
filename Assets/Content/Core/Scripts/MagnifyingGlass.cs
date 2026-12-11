using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class MagnifyingGlass : MonoBehaviour, IInteractable, IHoldTarget
{
    [SerializeField] private GameObject magnifyingGlassDock;

    [Header("Return Settings")]
    [Tooltip("Higher = snappier return")]
    [SerializeField] private float returnSpeed = 6f;
    [SerializeField] private float snapDistance = 0.01f;

    private Outline _outline;
    private Rigidbody _rigidbody;

    private PickupScript _pickupScript;
    private MouseInteractor _mouseInteractor;
    private CameraManager _cameraManager;
    
    [SerializeField] private RadialProgress magnifyingGlassRadialProgress;
    [SerializeField] private GameObject raycastOrigin;

    private bool _returningToDock = false;

    private TooltipMagnifyingGlass _currentTooltip;

    // Used if no dock is assigned: return to where the glass started
    private Vector3 _startPosition;

    private Vector3 HomePosition => magnifyingGlassDock != null ? magnifyingGlassDock.transform.position : _startPosition;

    private void Awake()
    {
        _outline = GetComponent<Outline>();
        _rigidbody = GetComponent<Rigidbody>();
        
        _pickupScript = FindFirstObjectByType<PickupScript>();
        _mouseInteractor = FindFirstObjectByType<MouseInteractor>();
        _cameraManager = FindFirstObjectByType<CameraManager>();

        _startPosition = transform.position;
    }
    private void OnDisable()
    {
        if (_mouseInteractor != null)
            _mouseInteractor.ResumeInteraction(gameObject);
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
        if (_cameraManager.LookDirection == CameraManager.ELookDirection.Up)
            return false;
        
        if (_returningToDock)
            return false;
        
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
        ReturnToDock();
    }


    public void ReturnToDock()
    {
        if (_returningToDock) return;

        _returningToDock = true;

        // Kill leftover momentum from being held so it doesn't fight the return
        _rigidbody.linearVelocity = Vector3.zero;
    }
    
    private Vector3 GetSphereCastCentre()
    {
        Physics.Raycast(raycastOrigin.transform.position, Vector3.down, out RaycastHit hit);
        
        return hit.point;
    }

    private void SetTooltipFrame()
    {
        TooltipMagnifyingGlass tooltip = GetTargetTooltip();

        if (tooltip == null)
        {
            RemoveTooltip();
            return;
        }

        if (tooltip == _currentTooltip)
        {
            ShowSameTooltip();
            return;
        }
        
        
        
        _currentTooltip = tooltip;
    }

    private void RemoveTooltip()
    {
        Debug.LogError("RemoveTooltip Not Implemented");
    }

    private void ShowSameTooltip()
    {
        Debug.LogError("ShowSameTooltip Not Implemented");
    }
    
    
    private TooltipMagnifyingGlass GetTargetTooltip()
    {
        float closestDistance = float.MaxValue;
        TooltipMagnifyingGlass tooltip = null;
        
        Vector3 centre = GetSphereCastCentre();
        
        RaycastHit[] raycastHits = Physics.SphereCastAll(centre, 10, new Vector3(0,0,0));
        
        foreach (RaycastHit hit in raycastHits)
        {
            if (!hit.collider.gameObject.TryGetComponent(out TooltipMagnifyingGlass component)) continue;
            
            float testDistance = Vector3.Distance(centre, component.transform.position);
            if (testDistance < closestDistance)
            {
                closestDistance = testDistance;
                tooltip = component;
            }
        }
        return tooltip;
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

    private void FinishReturn()
    {
        _rigidbody.position = HomePosition;

        // Zero the velocity again so it doesn't drift off through the table
        _rigidbody.linearVelocity = Vector3.zero;

        _returningToDock = false;
    }
}