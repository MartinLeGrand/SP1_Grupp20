using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class ShopDie : MonoBehaviour, IInteractable
{
    public DieDefinition Definition;

    [SerializeField] private Outline outline;
    [SerializeField] private Vector3 lerpVector = new Vector3(0, 5, 0);
    [SerializeField] private float lerpSpeed = 10f;

    [Header("Return-to-rest rotation")]
    [Tooltip("Constant return speed in degrees/second. Arrival time = remaining angle / speed, so it always finishes.")]
    [SerializeField] private float returnSpeedDegrees = 540f;
    [Tooltip("When the remaining angle is below this, snap to rest orientation instead of creeping.")]
    [SerializeField] private float snapAngleDegrees = 0.5f;
    
    [Header("Bag Return Animation")]
    [SerializeField] private AnimationCurve xzPositionCurve;
    [SerializeField] private AnimationCurve yPositionCurve;
    [SerializeField] private AnimationCurve scaleCurve;
    [Tooltip("Final scale as a multiplier of the starting scale.")]
    [SerializeField] private float returnEndScale = 0.2f;
    [SerializeField] private float longReturnDuration = 0.6f;

    private DiceBag _diceBag;
    private ShopManager _shopManager;
    private MouseInteractor _mouseInteractor;
    private CameraManager _cameraManager;
    private ToggleVisibility _toggleVisibility;
    
    private Rigidbody _mouseRigidbody;

    [SerializeField] private GameObject _dieVisual;
    [SerializeField] private Rigidbody _rigidbody;
    [SerializeField] private TextMeshPro _priceText;

    private bool _isInspected = false;
    private bool _bought = false;

    private Vector3 _startPosition;
    private Quaternion _startRotation;
    private Vector3 _targetPosition;
    private Vector3 _startScale;

    [Header("Interaction rotation settings")]
    [SerializeField] private float torqueOnMove = 0.25f;
    [SerializeField] private float maxAngularSpeed = 12f;

    private void Awake()
    {
        _diceBag = FindFirstObjectByType<DiceBag>();
        _shopManager = FindFirstObjectByType<ShopManager>();
        _mouseInteractor = FindFirstObjectByType<MouseInteractor>();
        _cameraManager = FindFirstObjectByType<CameraManager>();

        // Cache once instead of TryGetComponent every frame in AddSpin.
        if (_mouseInteractor != null)
            _mouseInteractor.TryGetComponent<Rigidbody>(out _mouseRigidbody);
        
        _toggleVisibility = GetComponent<ToggleVisibility>();
        
        _startPosition = _dieVisual.transform.position;
        _startRotation = _dieVisual.transform.rotation;
        _startScale = _dieVisual.transform.localScale;
        _targetPosition = _startPosition + lerpVector;
    }

    private void Start()
    {
        ResetDie();
    }
    
    private void Update()
    {
        FloatVisual();
    }

    private void FixedUpdate()
    {
        if (_rigidbody.isKinematic) return;

        if (_isInspected)
            AddSpin();
        else
            ReturnToRestRotation();
    }

    private void FloatVisual()
    {
        Vector3 toPos = _isInspected ? _targetPosition : _startPosition;
        _dieVisual.transform.position = Vector3.Lerp(_dieVisual.transform.position, toPos, lerpSpeed * Time.deltaTime);
    }

    void IInteractable.OnInteract(InputAction.CallbackContext context)
    {
        if (context.performed)
            Inspect(true);
        else if (context.canceled)
            Inspect(false);
    }

    void IInteractable.OnSecondaryInteract(InputAction.CallbackContext context)
    {
        if (context.performed)
            AttemptBuyDie();
    }

    bool IInteractable.CanInteract()
    {
        // Implement money implementation here?
        if (_cameraManager.LookDirection == CameraManager.ELookDirection.Up || _bought) return false;
        return true;
    }

    void IInteractable.OnBecomeCurrentInteractable(bool isInteractable)
    {
        if (outline != null)
            outline.enabled = isInteractable;
    }
    
    Vector3 IInteractable.ComparisonOffset() => new Vector3();

    private void AttemptBuyDie()
    {
        if (!_shopManager.CanBuy) return;                        // phase == Shop && money decided
        if (!_shopManager.TrySpend(Definition.price, true)) return;     // reject feedback here
        
        // Implement effects adding later.
        _diceBag.AddDie(new DieInstance(definition: Definition, effects: new List<EffectInstance>()));
        _bought = true;

        _priceText.text = String.Empty;
        // stolen from DiceBehaviour.cs
        _rigidbody.linearVelocity = Vector3.zero;
        _rigidbody.angularVelocity = Vector3.zero;
        _rigidbody.isKinematic = true;

        StartCoroutine(ReturnLongRoutine(_diceBag.ReturnTarget, null));
    }

    private void Inspect(bool active)
    {
        _isInspected = active;
    }

    // Stolen from the normal DiceBehaviour, but instead of using the speed of the die as rotational input,
    // we use the speed of the mouse interactor :)
    private void AddSpin()
    {
        if (_mouseRigidbody == null)
            return;

        Vector3 flatVelocity = new Vector3(_mouseRigidbody.linearVelocity.x, 0f, _mouseRigidbody.linearVelocity.z);
        float speed = flatVelocity.magnitude;

        if (speed < 0.01f)
            return;

        Vector3 velocityRight = Vector3.Cross(Vector3.up, flatVelocity / speed).normalized;

        // Scales linearly with horizontal speed (m/s)
        _rigidbody.AddTorque(velocityRight * (speed * torqueOnMove), ForceMode.Force);

        // Cap maximum angular speed (rad/s)
        if (_rigidbody.angularVelocity.sqrMagnitude > maxAngularSpeed * maxAngularSpeed)
        {
            _rigidbody.angularVelocity = _rigidbody.angularVelocity.normalized * maxAngularSpeed;
        }
    }

    private void ReturnToRestRotation()
    {
        // Remove leftover spin so the solver stops fighting the return motion.
        _rigidbody.angularVelocity = Vector3.zero;

        if (Quaternion.Angle(_rigidbody.rotation, _startRotation) <= snapAngleDegrees)
        {
            _rigidbody.MoveRotation(_startRotation);
            return;
        }

        // Constant ANGULAR SPEED (degrees per second), not a fraction of the
        // remaining gap like Lerp/Slerp. It always arrives, in
        // remainingAngle / returnSpeedDegrees seconds.
        Quaternion next = Quaternion.RotateTowards(
            _rigidbody.rotation,
            _startRotation,
            returnSpeedDegrees * Time.fixedDeltaTime);

        _rigidbody.MoveRotation(next);
    }
    
    private IEnumerator ReturnLongRoutine(Vector3 bagTarget, Action onFinished)
    {
        Vector3 startPos = _dieVisual.transform.position;
        Vector3 startScale = _dieVisual.transform.localScale;
        Vector3 endScale = startScale * returnEndScale;

        for (float t = 0f; t < 1f; t += Time.deltaTime / Mathf.Max(longReturnDuration, 0.01f))
        {
            float xz = EvalCurve(xzPositionCurve, t);
            float y  = EvalCurve(yPositionCurve, t);

            // Unclamped so animation curves can overshoot
            _dieVisual.transform.position = new Vector3(
                Mathf.LerpUnclamped(startPos.x, bagTarget.x, xz),
                Mathf.LerpUnclamped(startPos.y, bagTarget.y, y),
                Mathf.LerpUnclamped(startPos.z, bagTarget.z, xz));
            _dieVisual.transform.localScale = Vector3.LerpUnclamped(startScale, endScale, EvalCurve(scaleCurve, t));

            yield return null;
        }

        FinishReturn(onFinished);
    }
    
    private void FinishReturn(Action onFinished)
    {
        onFinished?.Invoke();
        _toggleVisibility.SetVisibility(false);
    }
    
    public void ResetDie()
    {
        StopAllCoroutines();
        _isInspected = false;
        _bought = false;
        _rigidbody.isKinematic = false;

        _priceText.text = Definition.price.ToString();
        _dieVisual.transform.position = _startPosition;
        _dieVisual.transform.rotation = _startRotation;
        _dieVisual.transform.localScale = _startScale;
        _toggleVisibility.SetVisibility(true);
    }
    
    private static float EvalCurve(AnimationCurve curve, float t)
        => curve == null || curve.length == 0 ? t : curve.Evaluate(t);
}
