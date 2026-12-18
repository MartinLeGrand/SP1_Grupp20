using System;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class MagnifyingGlass : MonoBehaviour, IInteractable, IHoldTarget
{
    [SerializeField] private GameObject magnifyingGlassDock;

    [SerializeField] private RadialProgress magnifyingGlassRadialProgress;
    [SerializeField] private GameObject raycastOrigin;
    [SerializeField] private TextMeshPro textMesh;

  

    [Header("Return Settings")]
    [Tooltip("Higher = snappier return")]
    [SerializeField] private float returnSpeed = 30f;
    [SerializeField] private float snapDistance = 0.01f;
    
    [Header("Tooltip Settings")]
    [Tooltip("Seconds the glass must stay on a new target before its text is shown")]
    [SerializeField] private float lookTargetRange = 0.15f;
    [SerializeField] private float tooltipShowDelay = 0.75f;
    [Tooltip("Layers the lens ray can hit")]
    [SerializeField] private LayerMask lensRayMask = ~0;

    [Header("Tooltip Placement")]
    [Tooltip("World-space distance from the glass centre to the text edge")]
    [SerializeField] private float textSideOffset = 1.5f;
    [Tooltip("Viewport fraction (0-1) kept free at each screen edge")]
    [SerializeField] private float screenMargin = 0.03f;


    //Audio for Magnifying Glass
    [SerializeField] private AudioSource audioSource;

    [Header("Audio Settings")]
    [SerializeField] private AudioClip[] pickupMagnifyingGlassSounds;
    [SerializeField] private AudioClip[] dropMagnifyingGlassSounds;
    [SerializeField] private AudioClip[] MagicSFXMagnifyingGlassSounds;

    [Header("Random Pitch For Pickup, Drop")]
    [Range(0f, 3f)]
    [SerializeField] private float minPitch = 0.9f;
    [Range(0f, 3f)]
    [SerializeField] private float maxPitch = 1.1f;

    [Header("Random Volume For Pickup, Drop")]
    [Range(0f, 3f)]
    [SerializeField] private float minVolume = 0.8f;
    [Range(0f, 3f)]
    [SerializeField] private float maxVolume = 1f;

    [Header("Magic SFX Random Pitch")]
    [Range(0f, 3f)]
    [SerializeField] private float SFXminPitch = 0.95f;
    [Range(0f, 3f)]
    [SerializeField] private float SFXmaxPitch = 1.05f;

    [Header("Magic SFX Random Volume")]
    [Range(0f, 3f)]
    [SerializeField] private float SFXminVolume = 0.90f;
    [Range(0f, 3f)]
    [SerializeField] private float SFXmaxVolume = 1f;

    private bool _hasTarget;
    private bool _tooltipVisible;
    private float _tooltipTimer;

    private Outline _outline;
    private Rigidbody _rigidbody;

    private PickupScript _pickupScript;
    private MouseInteractor _mouseInteractor;
    private CameraManager _cameraManager;
    private Camera _cam;
    
    
    private bool _returningToDock = false;
    private bool _lookForTooltips = false;
    private bool _textOnLeft = true;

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
        
        _cam = Camera.main;

        _startPosition = transform.position;
        
        textMesh.SetText(string.Empty);
    }
    private void OnDisable()
    {
        if (_mouseInteractor != null)
            _mouseInteractor.ResumeInteraction(gameObject);
    }

    private void Update()
    {
        if (!_lookForTooltips) return;

        SetTooltipFrame();

        if (_tooltipVisible)
            UpdateTextPlacement();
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
    
    Vector3 IInteractable.ComparisonOffset() => new Vector3();

    void IHoldTarget.OnPickup()
    {
        float volume = UnityEngine.Random.Range(minVolume, maxVolume);
        IPlayRandomAudioClip.PlayRandomAudioClipOneShot(pickupMagnifyingGlassSounds, audioSource, volume, minPitch, maxPitch);
        _outline.enabled = false;
        _lookForTooltips = true;
        _mouseInteractor.FreezeHoldTargetHeight(true);
        _mouseInteractor.SuspendInteraction(gameObject);
    }

    void IHoldTarget.OnDrop()
    {
        _outline.enabled = false;
        _lookForTooltips = false;
        _mouseInteractor.FreezeHoldTargetHeight(false);
        _mouseInteractor.ResumeInteraction(gameObject);
        RemoveCurrentTooltip();
        ReturnToDock();
        float volume = UnityEngine.Random.Range(minVolume, maxVolume);
        IPlayRandomAudioClip.PlayRandomAudioClipOneShot(dropMagnifyingGlassSounds, audioSource, volume, minPitch, maxPitch);
    }


    private void ReturnToDock()
    {
        if (_returningToDock) return;

        _returningToDock = true;

        // Kill leftover momentum from being held so it doesn't fight the return
        _rigidbody.linearVelocity = Vector3.zero;
    }
    

    private void SetTooltipFrame()
    {
        TooltipMagnifyingGlass found = GetTargetTooltip();

        // Nothing in range
        if (found == null)
        {
            if (_hasTarget)
                RemoveCurrentTooltip();
            return;
        }

        // Same target as last frame
        if (_hasTarget && found == _currentTooltip)
        {
            ShowSameTooltip();
            return;
        }

        // Different target (or first target)
        float SFXvolume = UnityEngine.Random.Range(SFXminVolume, SFXmaxVolume);
        IPlayRandomAudioClip.PlayRandomAudioClipOneShot(MagicSFXMagnifyingGlassSounds, audioSource, SFXvolume, SFXminPitch, SFXmaxPitch);
        ShowNewTooltip(found);
    }

    private void RemoveCurrentTooltip()
    {
        _currentTooltip = null;
        _hasTarget = false;
        _tooltipVisible = false;
        _tooltipTimer = 0f;

        textMesh.SetText(string.Empty);
        SetRadialFill(0f);
    }
    
    private void ShowNewTooltip(TooltipMagnifyingGlass newTooltip)
    {
        _currentTooltip = newTooltip;
        _hasTarget = true;
        _tooltipVisible = false;
        _tooltipTimer = 0f;

        // Hide any old text and restart the loading indicator
        textMesh.SetText(string.Empty);
        SetRadialFill(0f);
    }

    private void ShowSameTooltip()
    {
        // Already shown, nothing left to do
        if (_tooltipVisible) return;

        _tooltipTimer += Time.deltaTime;
        SetRadialFill(Mathf.Clamp01(_tooltipTimer / tooltipShowDelay));

        if (_tooltipTimer >= tooltipShowDelay)
        {
            _tooltipVisible = true;
            textMesh.SetText(_currentTooltip.GetHoverText());
            textMesh.ForceMeshUpdate();
            SetRadialFill(1f);
        }
    }
    
    private void SetRadialFill(float fill)
    {
        if (magnifyingGlassRadialProgress != null)
            magnifyingGlassRadialProgress.SetRadialFill(fill);
    }
    
    private bool TryGetSphereCastCentre(out Vector3 centre)
    {
        Vector3 lensCentre = raycastOrigin.transform.position;

        // Direction of the line of sight: from the camera towards the lens
        Vector3 viewDirection = (lensCentre - _cam.transform.position).normalized;

        // Shows the ray in the Scene view while playing
        Debug.DrawRay(lensCentre, viewDirection * 5f, Color.red);

        // Start at the lens and carry on along the same line
        if (Physics.Raycast(lensCentre, viewDirection, out RaycastHit hit,
                Mathf.Infinity, lensRayMask))
        {
            centre = hit.point;
            return true;
        }

        centre = default;
        return false;
    }

    private TooltipMagnifyingGlass GetTargetTooltip()
    {
        float closestDistance = float.MaxValue;
        TooltipMagnifyingGlass tooltip = null;

        if (!TryGetSphereCastCentre(out Vector3 centre))
            return null;

        Collider[] hits = Physics.OverlapSphere(
            centre, lookTargetRange, ~0, QueryTriggerInteraction.Collide);
    
        foreach (Collider col in hits)
        {
            var component = col.GetComponentInParent<TooltipMagnifyingGlass>();
            if (component == null) continue;

            // Ask the tooltip for permission before it can become a target
            if (!component.ShowHover()) continue;

            float testDistance = Vector3.Distance(centre, component.transform.position);
            if (testDistance < closestDistance)
            {
                closestDistance = testDistance;
                tooltip = component;
            }
        }
        return tooltip;
    }

    private void FinishReturn()
    {
        _rigidbody.position = HomePosition;

        // Zero the velocity again so it doesn't drift off through the table
        _rigidbody.linearVelocity = Vector3.zero;

        _returningToDock = false;
    }
    
    private void UpdateTextPlacement()
    {
        if (_cam == null || raycastOrigin == null) return;

        Vector3 lensCentre = raycastOrigin.transform.position;
        Vector3 right = _cam.transform.right;

        // Text width in world units
        float textWidth = textMesh.textBounds.size.x * textMesh.transform.lossyScale.x;
        float reach = textSideOffset + textWidth;

        // How far past the screen edge the text would stick out on each side (0 = fits)
        float leftOverflow = Mathf.Max(0f,
            screenMargin - _cam.WorldToViewportPoint(lensCentre - right * reach).x);
        float rightOverflow = Mathf.Max(0f,
            _cam.WorldToViewportPoint(lensCentre + right * reach).x - (1f - screenMargin));

        // Only switch when the other side is clearly better (stops flicker)
        const float hysteresis = 0.01f;
        if (_textOnLeft && leftOverflow > rightOverflow + hysteresis) _textOnLeft = false;
        else if (!_textOnLeft && rightOverflow > leftOverflow + hysteresis) _textOnLeft = true;
        
        ApplyTextSide(lensCentre);
    }

    private void ApplyTextSide(Vector3 lensCentre)
    {
        // Text on the left -> right-aligned, text on the right -> left-aligned,
        // so the text always hugs the lens
        RectTransform rt = textMesh.rectTransform;
        rt.pivot = new Vector2(_textOnLeft ? 1f : 0f, rt.pivot.y);
        textMesh.horizontalAlignment = _textOnLeft
            ? HorizontalAlignmentOptions.Right
            : HorizontalAlignmentOptions.Left;

        Vector3 dir = _textOnLeft ? -_cam.transform.right : _cam.transform.right;
        Vector3 pos = lensCentre + dir * textSideOffset;
        pos.y = textMesh.transform.position.y; // keep the text's current height
        textMesh.transform.position = pos;
    }
}