using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;
using Debug = UnityEngine.Debug;
 
[RequireComponent(typeof(Rigidbody))]
 
public class DiceBehaviour : MonoBehaviour, IInteractable, IHoldTarget, IDropReceiver, ITooltipPageProvider
{
    [Serializable]
    public struct DieFaces
    {
        public int value;
        public Vector3 localNormal;
    }
 
    [Serializable]
    public struct DieResult
    {
        public int value;
        public float dot;
        
        public DieResult(int value, float dot)
        {
            this.value = value;
            this.dot = dot;
        }
    }
    
    public enum DieState
    {
        Held,
        Rolling,
        Settled,
        NeedsReroll,
        Locked,
        Returning
    }
 
    public enum OutlineSetting
    {
        None,
        Interact,
        Cocked
    }
 
    [Header("THIS DIE")] 
    [Tooltip("This is the die that gets put in the bag when this die is dropped on top of it.")]
    [NonSerialized] public DieInstance Instance;
 
    [Tooltip("This definition is only used for when this die is manually placed into the world. It has no other uses.")]
    [SerializeField] private DieDefinition definition;
    
    [Header("References")]
    [SerializeField] private PhysicsMaterial diceMaterial;
    [SerializeField] private PhysicsMaterial tableMaterial;
    
    [Header("Variables")]
    [SerializeField]
    private DieFaces[] faces = new DieFaces[]
    {
        new DieFaces {value = 1, localNormal = Vector3.up},
        new DieFaces {value = 6, localNormal = Vector3.down},
        new DieFaces {value = 2, localNormal = Vector3.right},
        new DieFaces {value = 5, localNormal = Vector3.left},
        new DieFaces {value = 3, localNormal = Vector3.forward},
        new DieFaces {value = 4, localNormal = Vector3.back}
    };
 
    [Header("Dice Behaviour")] 
    [Tooltip("The tolerance for when a die counts as cocked. Measured in degrees that the top face is away from facing straight up.")]
    [SerializeField] private float maxTiltDegrees = 5f;
    
    [Tooltip("If the die settles above this world height, it will count as cocked. Useful for dice that land on top of each other.")]
    [SerializeField] private float heightSettleLimit = 0.07f;
 
    [SerializeField] private Color interactOutlineColor = Color.deepSkyBlue;
    [SerializeField] private Color errorOutlineColor = Color.darkRed;
    
    [Header("Bag Return Animation")]
    [SerializeField] private float quickReturnDuration = 0.15f;
    [SerializeField] private float longReturnDuration = 0.6f;
    [Tooltip("How far below the bag's spawn point the quick animation ends.")]
    [SerializeField] private float quickReturnDepth = 0.1f;
    [Tooltip("Final scale as a multiplier of the starting scale.")]
    [SerializeField] private float returnEndScale = 0.2f;
    
    [Header("Bag Return Animation Curves")]
    [SerializeField] private AnimationCurve xzPositionCurve;
    [SerializeField] private AnimationCurve yPositionCurve;
    [SerializeField] private AnimationCurve scaleCurve;
    
    [Header("Audio")]
    [SerializeField] private AudioClip[] collisionAudioDieOnDie;
    [SerializeField] private AudioClip[] collisionAudioDieOnTable;
    [SerializeField] private AudioClip[] throwAudioClips;
    
    [Range(0f, 3f)]
    [SerializeField] private float minPitch =  0.5f;
    [Range(0f, 3f)]
    [SerializeField] private float maxPitch = 1f;
    
    [Tooltip("This speed maps to the volume below, at minImpactSpeed the audio will be minVolume, at maxImpactSpeed the audio will be maxVolume.")]
    [Range(0f, 0.5f)]
    [SerializeField] private float minImpactSpeed = 0.5f;
    [Tooltip("This speed maps to the volume below, at minImpactSpeed the audio will be minVolume, at maxImpactSpeed the audio will be maxVolume.")]
    [Range(0f, 10f)]
    [SerializeField] private float maxImpactSpeed = 8f;
    
    [Tooltip("THIS IS NOT A RANDOM VOLUME, This changes the volume of the audio based on impact speed.")]
    [Range(0f, 1f)]
    [SerializeField] private float minVolume = 0.05f;
    [Tooltip("THIS IS NOT A RANDOM VOLUME, This changes the volume of the audio based on impact speed.")]
    [Range(0f, 2f)]
    [SerializeField] private float maxVolume = 1f;
    
    [SerializeField] private float minSoundInterval = 0.05f;
 
    [Header("Interaction rotation settings")]
    [SerializeField] private float torqueOnMove = 0.25f;
    [SerializeField] private float maxAngularSpeed = 12f;
    
    [Header("Layers")]
    [SerializeField] private string heldLayerName = "HeldDice";
    [SerializeField] private string lockedLayerName = "LockedDice";
 
    // Other GameObjects in the scene
    private MouseInteractor _mouseInteractor;
    private PickupScript _pickupScript;
    private DiceManager _diceManager;
    private DiceBag _diceBag;
    private CheatingManager _cheatingManager;
    private CameraManager _cameraManager;
    private GameStateManager _gameStateManager;
    
    // Other components on the dice
    private Outline _outline;
    private Rigidbody _rb;
    private BoxCollider _boxCollider;
    private AudioSource _audioSource;
    private MeshRenderer _meshRenderer;
    private ParticleSystem _particleSystem;
    
    // Private variables
    private int _topFaceValue = -1;
    private float _lastDieSoundTime = -10f;
    private int _defaultLayer;
    private int _heldLayer;
    private int _lockedLayer;
    private bool _countsAsReroll;
    
    private PhysicsMaterial _latestCollisionMaterial;
    private float _latestCollisionSpeed;
 
    private DieState _dieState = DieState.Rolling;
 
    // ReadOnly DieState for reading outside of this script
    public DieState State => _dieState;
    
    // We mark certain die as "fresh" so that we can stop the player from mixing them with normal die.
    // The point of this is to avoid wacky interactions where the player picks up a die from the table,
    // then a die from the bag, then tries to put both back in the bag.
    
    // IsFresh can be gotten by everyone, but set only by this script
    public bool IsFresh { get; private set; }
    // True from the moment the die lands cocked until it lands settled or starts a new roll
    public bool IsCocked { get; private set; }
 
    
    
    private void Awake()
    {
        _rb = GetComponent<Rigidbody>();
        _audioSource = GetComponent<AudioSource>();
        _outline = GetComponent<Outline>();
        _boxCollider = GetComponent<BoxCollider>();
        _meshRenderer = GetComponent<MeshRenderer>();
        _particleSystem = GetComponent<ParticleSystem>();
 
        
        //Make DAMN sure there is never another one of these fuckass scripts in the world or ill bite your face off
        _mouseInteractor = FindFirstObjectByType<MouseInteractor>();
        _pickupScript = FindFirstObjectByType<PickupScript>();
        _diceManager = FindFirstObjectByType<DiceManager>();
        _cheatingManager = FindFirstObjectByType<CheatingManager>();
        _cameraManager  = FindFirstObjectByType<CameraManager>();
        _diceBag = FindFirstObjectByType<DiceBag>();
        _gameStateManager = FindFirstObjectByType<GameStateManager>();
        
        // Collision layers saved
        _defaultLayer = gameObject.layer;
        _heldLayer = LayerMask.NameToLayer(heldLayerName);
        _lockedLayer = LayerMask.NameToLayer(lockedLayerName);
    }
 
    private void Start()
    {
        // if instance is null, set it with a new instance.
        if (Instance == null && definition == null)
            Debug.LogWarning("Die doesn't have an instance nor definition, you wont be able to put it back into the bag.");
        
        if (Instance == null && definition != null)
            Instance ??= new DieInstance(definition, new List<EffectInstance>());
        
        // Add itself to the dice manager list of dice
        _diceManager.AddDice(this);
        _particleSystem.Stop();
        
        if (Instance.Effects.Count > 0 && Instance.Effects[0] != null)
        {
            SetAffectedAppearance();
        }
    }
 
    private void FixedUpdate()
    {
        if (_dieState == DieState.Held)
            AddSpin();
        
        CheckIfLanded();
    }
    
    private void OnCollisionEnter(Collision collision)
    {
        float impactSpeed = collision.relativeVelocity.magnitude;
        if (impactSpeed < minImpactSpeed)
            return;
 
        if (Time.time - _lastDieSoundTime < minSoundInterval)
            return;
 
        PhysicsMaterial hitMaterial = collision.collider.sharedMaterial;
 
        if (hitMaterial == diceMaterial)
        {
            // Only the die with the higher instance ID plays the shared sound
            if (collision.gameObject.TryGetComponent(out DiceBehaviour otherDie)
                && GetInstanceID() < otherDie.GetInstanceID())
                return;
        }
        else if (hitMaterial != tableMaterial)
        {
            return; // something we don't make noise for
        }
        
        _lastDieSoundTime = Time.time;
        _latestCollisionMaterial = hitMaterial;
        _latestCollisionSpeed = Mathf.InverseLerp(minImpactSpeed, maxImpactSpeed, impactSpeed);
 
        _diceManager.ReportDiceCollision(this);
    }
    private void OnDestroy()
    {
        if (_diceManager == null) return;
        _diceManager.RemoveDice(this);
        _diceManager.RemoveRolledDie(this);
        _diceManager.RemoveHeldDie(this);
    }
    
    void IInteractable.OnInteract(InputAction.CallbackContext context)
    { 
        if (context.performed)
        {
            switch (State)
            {
                case DieState.Locked:
                    return;
                case DieState.NeedsReroll:
                    _diceManager.PickUpAllCockedDice();
                    return;
                default:
                    _pickupScript.Pickup(gameObject);
                    break;
            }
        }
 
        if (context.canceled)
        {
            _pickupScript.DropAll();
        }
    }
 
    void IInteractable.OnSecondaryInteract(InputAction.CallbackContext context)
    {
        if (_dieState == DieState.Locked) return;
        
        // because dice need to be interactable to drop cards on them, we have to check if the player
        // is holding a card and specifically not allow picking up the die. Since cards only exist
        // in the shop, this is needed so you cant pick up dice in the shop.
        if(_pickupScript.IsHoldingType<TarotCardObject>()) return;
        
        if (context.performed && _pickupScript.IsHolding)
        {
            _pickupScript.Pickup(gameObject);
        }
    }
 
    void IInteractable.OnBecomeCurrentInteractable(bool isNewInteractable)
    {
        SetOutline(isNewInteractable ? OutlineSetting.Interact : OutlineSetting.None);
    }
 
    bool IInteractable.CanInteract()
    {
        if (_cameraManager.LookDirection == CameraManager.ELookDirection.Up) return false;
        switch (_dieState)
        {
            case DieState.Held:
                return false;
            case DieState.Locked:
                return IsCardDropAvailable();
            case DieState.NeedsReroll:
                return true;
            case DieState.Rolling:
                return false;
            case DieState.Settled:
                if (_diceManager.State == DiceManager.RollState.Rolling)
                    return false;
                return true;
        }
        return false;
    }
    
    Vector3 IInteractable.ComparisonOffset() => new Vector3();
 
    void IHoldTarget.OnPickup()
    {
        _countsAsReroll = _dieState == DieState.Settled;
        _diceManager.AddHeldDie(this);
        SetDieState(DieState.Held);
    }
 
    void IHoldTarget.OnDrop()
    {
        if (TryDropOnReceiver())
            return;
 
        if (_countsAsReroll)
            _cheatingManager.ReportCheat(CheatingManager.CheatType.Reroll);
        _countsAsReroll = false;
        _diceManager.RemoveHeldDie(this);
        _rb.rotation = UnityEngine.Random.rotation;
        SetDieState(DieState.Rolling);
    }
    
    bool IDropReceiver.WillingToReceiveDrop(GameObject droppedObject)
    {
        if (droppedObject.TryGetComponent<TarotCardObject>(out var card))
        {
            if (_gameStateManager.Phase != GameStateManager.GamePhase.Shop)
                return false;
            
            if (!card.Bought)
                return false;
            
            // 1 effect limit until we get better way to see what effects are on a die
            if (Instance.Effects.Count >= 1)
                return false;
            
            return true;
        }
        // dropped item was not a card, so we dont want it
        return false;
    }
    
    bool IDropReceiver.ReceiveDrop(GameObject droppedObject)
    {
        if (!droppedObject.TryGetComponent<TarotCardObject>(out var card))
            return false;
 
        // Instance can be null for a die placed in the world without a definition (see Start)
        if (Instance == null)
            return false;
 
        // Create a per-die runtime copy of the effect and store it on the die's persistent data
        Instance.Effects.Add(new EffectInstance(card.Effect));
        
        SetAffectedAppearance();
        
        // card is going to set itself to invisible, so it can next in the next shopping
        // spree change its card and become visible again
        // Destroy(card.gameObject);
 
        return true;
    }
 
    
    public DieResult ReadTopFace()
    {
        float maxDot = float.MinValue;
        int currentTopFaceValue = -1;
        foreach (var face in faces)
        {
            Vector3 worldNormal = transform.TransformDirection(face.localNormal);
            float dot = Vector3.Dot(worldNormal, Vector3.up);
            if (dot > maxDot)
            {
                maxDot = dot;
                currentTopFaceValue = face.value;
            }
        }
 
        return new DieResult(currentTopFaceValue, maxDot);
    }
 
    // Om tärningen är fresh när den landar så är det inte heller fusk
    public void SetDieFresh(bool fresh)
    {
        IsFresh = fresh;
    }
 
    public void SetLocked(bool locked)
    {
        if (locked && _dieState == DieState.Settled)
            SetDieState(DieState.Locked);
        else if (!locked && _dieState == DieState.Locked)
            SetDieState(DieState.Settled);
    }
 
    public void SetOutline(OutlineSetting outline)
    {
        if (_outline == null)
            return;
        
        switch (outline)
        {
            case OutlineSetting.None:
                if (_dieState == DieState.NeedsReroll)
                {
                    SetOutline(OutlineSetting.Cocked);
                    break;
                }
                _outline.enabled = false;
                break;
            case OutlineSetting.Interact:
                _outline.OutlineColor = interactOutlineColor;
                _outline.enabled = true;
                break;
            case OutlineSetting.Cocked:
                _outline.OutlineColor = errorOutlineColor;
                _outline.enabled = true;
                break;
        }
    }
    
    // Doesn't touch DiceManager or the bag; the caller does that, so it can batch the updates.
    public void PlayReturnToBag(bool quick, Vector3 bagTarget, Action onFinished = null)
    {
        if (_dieState == DieState.Returning) return;
 
        _countsAsReroll = false;
        SetDieState(DieState.Returning);
 
        // zero velocities BEFORE going kinematic (Unity warns otherwise)
        _rb.linearVelocity = Vector3.zero;
        _rb.angularVelocity = Vector3.zero;
        _rb.isKinematic = true;
 
        // Nothing can hit, raycast or knock into it anymore
        _boxCollider.enabled = false;
 
        StartCoroutine(quick
            ? ReturnQuickRoutine(bagTarget, onFinished)
            : ReturnLongRoutine(bagTarget, onFinished));
    }
 
    private IEnumerator ReturnQuickRoutine(Vector3 bagTarget, Action onFinished)
    {
        Vector3 startPos = transform.position;
        Vector3 endPos = bagTarget + Vector3.down * quickReturnDepth;
        Vector3 startScale = transform.localScale;
        Vector3 endScale = startScale * returnEndScale;
 
        for (float t = 0f; t < 1f; t += Time.deltaTime / Mathf.Max(quickReturnDuration, 0.01f))
        {
            float e = Mathf.SmoothStep(0f, 1f, t);
            transform.position = Vector3.Lerp(startPos, endPos, e);
            transform.localScale = Vector3.Lerp(startScale, endScale, e);
            yield return null;
        }
 
        FinishReturn(onFinished);
    }
 
    private IEnumerator ReturnLongRoutine(Vector3 bagTarget, Action onFinished)
    {
        Vector3 startPos = transform.position;
        Vector3 startScale = transform.localScale;
        Vector3 endScale = startScale * returnEndScale;
 
        for (float t = 0f; t < 1f; t += Time.deltaTime / Mathf.Max(longReturnDuration, 0.01f))
        {
            float xz = EvalCurve(xzPositionCurve, t);
            float y  = EvalCurve(yPositionCurve, t);
 
            // Unclamped so animation curves can overshoot
            transform.position = new Vector3(
                Mathf.LerpUnclamped(startPos.x, bagTarget.x, xz),
                Mathf.LerpUnclamped(startPos.y, bagTarget.y, y),
                Mathf.LerpUnclamped(startPos.z, bagTarget.z, xz));
            transform.localScale = Vector3.LerpUnclamped(startScale, endScale, EvalCurve(scaleCurve, t));
 
            yield return null;
        }
 
        FinishReturn(onFinished);
    }
 
    // Curves are treated as 0 -> 1 progress over normalized time. Falls back to linear if unset.
    private static float EvalCurve(AnimationCurve curve, float t)
        => curve == null || curve.length == 0 ? t : curve.Evaluate(t);
 
    private void FinishReturn(Action onFinished)
    {
        onFinished?.Invoke();
        Destroy(gameObject);
    }
 
    // sätt alltid _dieState igenom den här funktionen, aldrig direkt
    private void SetDieState(DieState state)
    {
        if (_dieState == state) return;
        
        DieState previousState = _dieState;
        _dieState = state;
        
        switch (state)
        {
            case DieState.Held:
                SetLayerRecursive(gameObject, _heldLayer);
                _diceManager.RemoveRolledDie(this);
                SetOutline(OutlineSetting.None);
                break;
            case DieState.Locked:
                SetOutline(OutlineSetting.None);
                SetLayerRecursive(gameObject, _lockedLayer);
                break;
            case DieState.NeedsReroll:
                IsCocked = true;
                _diceManager.AddRolledDie(this, true, _topFaceValue);
                SetOutline(OutlineSetting.Cocked);
                
                break;
            case DieState.Rolling:
                IsCocked = false;
                _diceManager.RemoveRolledDie(this);
                SetOutline(OutlineSetting.None);
                _rb.WakeUp();
                SetLayerRecursive(gameObject, _defaultLayer);
                
                break;
            case DieState.Settled:
                IsCocked = false;
                IsFresh = false;
                
                if (previousState == DieState.Locked)    // unlock: value unchanged, don't re-report
                {
                    SetLayerRecursive(gameObject, _defaultLayer);
                    break;
                }
                
                _diceManager.AddRolledDie(this, false, _topFaceValue);
                
                break;
            case DieState.Returning:
                IsCocked = false;
                SetOutline(OutlineSetting.None);
                break;
        }
    }
 
    private bool IsCardDropAvailable()
    {
        return _gameStateManager.Phase == GameStateManager.GamePhase.Shop &&
               _pickupScript.IsHoldingType<TarotCardObject>();
    }
    
    // Helper function to get random audio clip from an array
    public void PlayDieCollisionAudio()
    {
        AudioClip[] clips = _latestCollisionMaterial == diceMaterial ? collisionAudioDieOnDie : collisionAudioDieOnTable;
        
        float volume = Mathf.Lerp(minVolume, maxVolume, _latestCollisionSpeed);
        
        if (_audioSource != null)
            IPlayRandomAudioClip.PlayRandomAudioClipOneShot(clips, _audioSource, volume, minPitch, maxPitch);
    }
 
    private void SetAffectedAppearance()
    {
        _meshRenderer.material = Instance.DieDefinition.affectedMaterial;
        _particleSystem.Play();
    }
    
    // Called by TooltipMagnifyingGlass: one page for every card effect on this die
    void ITooltipPageProvider.AddTooltipPages(List<TooltipPage> pages)
    {
        if (Instance == null) return;
 
        foreach (EffectInstance effect in Instance.Effects)
        {
            EffectDefinition card = effect.Definition;
            pages.Add(new TooltipPage(card.CardSprite, card.MagnifyingGlassTooltip, isCard: true));
        }
    }
    
    private void AddSpin()
    {
        if (_dieState != DieState.Held || _rb.IsSleeping())
            return;
 
        Vector3 flatVelocity = new Vector3(_rb.linearVelocity.x, 0f, _rb.linearVelocity.z);
        float speed = flatVelocity.magnitude;
 
        if (speed < 0.01f)
            return;
 
        Vector3 velocityRight = Vector3.Cross(Vector3.up, flatVelocity / speed).normalized;
 
        // Scales linearly with horizontal speed (m/s)
        _rb.AddTorque(velocityRight * (speed * torqueOnMove), ForceMode.Force);
 
        // Cap maximum angular speed (rad/s)
        if (_rb.angularVelocity.sqrMagnitude > maxAngularSpeed * maxAngularSpeed)
        {
            _rb.angularVelocity = _rb.angularVelocity.normalized * maxAngularSpeed;
        }
    }
    
    private bool TryDropOnReceiver()
    {
        DropTargetReturn potentialDropTarget = _mouseInteractor.DropTargetValid(gameObject);
        
        // drop target is only willing if its the bag
        if (potentialDropTarget.dropTargetWilling)
            return potentialDropTarget.dropReceiver.ReceiveDrop(gameObject);
        
        // Vector3 origin = _mouseInteractor.transform.position + Vector3.up * 10f;
 
        // if (Physics.Raycast(origin, Vector3.down, out RaycastHit hit, Mathf.Infinity, LayerMask.GetMask("DropReceiver"), QueryTriggerInteraction.Collide))
        // {
        //     var receiver = hit.collider.GetComponentInParent<IDropReceiver>();
        //     return receiver != null && receiver.OnDropReceived(this);
        // }
 
        return false;
    }
 
    private void CheckIfLanded()
    {
        switch (_dieState)
        {
            // while dice is rolling, check if the rigid body falls asleep, and if it does,
            // EvaluateLanding.
            case DieState.Rolling:
                if (_rb.IsSleeping())
                    EvaluateLanding();
                break;
            
            // While the dice is settled or cocked, if the rigidbody wakes up,
            // set the state to rolling. We probably got knocked into.
            case DieState.Settled:
                if (!_rb.IsSleeping())
                    SetDieState(DieState.Rolling);
                break;
            case DieState.NeedsReroll:
                if (!_rb.IsSleeping())
                    SetDieState(DieState.Rolling);
                break;
            case DieState.Locked:
                if (!_rb.IsSleeping())
                    SetDieState(DieState.Rolling);
                break;
        }
    }
 
    private bool CheckIfCocked(float chosenFaceDot)
    {
        if (chosenFaceDot < Mathf.Cos(maxTiltDegrees * Mathf.Deg2Rad))
            return true;
        if (gameObject.transform.position.y > heightSettleLimit)
            return true;
        
        return false;
    }
 
    private bool EvaluateLanding()
    {
        DieResult result = ReadTopFace();
        _topFaceValue = result.value;
 
        if (CheckIfCocked(result.dot))
        {   
            SetDieState(DieState.NeedsReroll);
            return false;
        }
        SetDieState(DieState.Settled);
        return true;
    }
    
    // Helper function for setting the layers of objects under the die, so that the mouse doesn't collide with held dice
    private static void SetLayerRecursive(GameObject obj, int layer)
    {
        obj.layer = layer;
        foreach (Transform child in obj.transform)
            SetLayerRecursive(child.gameObject, layer);
    }
}
 
// welcome to the end of my pièce de résistance