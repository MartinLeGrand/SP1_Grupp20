using System;
using UnityEngine;
using UnityEngine.InputSystem;
using Unity.Cinemachine;
using Unity.VisualScripting;

public class CameraManager : MonoBehaviour
{
    public static CameraManager Instance;
    
    public enum ELookDirection
    {
        Up,
        Down
    }
    
    [Flags]
    public enum BlockCameraMovement
    {
        None = 0,
        DiceManager = 1,
        Dealer = 2,
        Menu = 3
    }

    [SerializeField] private CinemachineBrain cinemachineBrain;
    [SerializeField] private CinemachineCamera _cameraTable;
    [SerializeField] private CinemachineCamera _cameraDealer;

    [Header("Priorities")]
    [SerializeField] private int activePriority = 10;
    [SerializeField] private int inactivePriority = 0;
    
    private DiceManager _diceManager;
    
    private BlockCameraMovement _lookBlockReasons;

    private ELookDirection _lookDirection = ELookDirection.Up;
    public ELookDirection LookDirection => _lookDirection;

    public void ReportCamSwitchBlock(BlockCameraMovement reason)
    {
        if (reason == BlockCameraMovement.None) return;
        
        _lookBlockReasons |= reason;
    }

    public void ReportCamSwitchUnblock(BlockCameraMovement reason)
    {
        if (reason == BlockCameraMovement.None) return;
        _lookBlockReasons &= ~reason;
    }

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject); // makes sure only once instance exists
        _diceManager = FindFirstObjectByType<DiceManager>();
    }

    private void Start()
    {
        ApplyLookDirection(_lookDirection);
    }

    public void OnLookUp(InputAction.CallbackContext context)
    {
        if (context.performed)
            SetLookDirection(ELookDirection.Up, false);
    }

    public void OnLookDown(InputAction.CallbackContext context)
    {
        if (context.performed)
            SetLookDirection(ELookDirection.Down, false);
    }

    public void OnLookToggled(InputAction.CallbackContext context)
    {
        if (context.performed)
            SetLookDirection(_lookDirection == ELookDirection.Up
                ? ELookDirection.Down
                : ELookDirection.Up
                , false);
    }
    
    
    public void SetLookDirection(ELookDirection direction, bool force = false)
    {
        if (!force && _lookBlockReasons != BlockCameraMovement.None) return;
        
        if (_lookDirection == direction) return;

        _lookDirection = direction;
        ApplyLookDirection(direction);
    }

    public void LookUp(bool force)
    {
        SetLookDirection(ELookDirection.Up, force);
    }

    public void LookDown(bool force)
    {
        SetLookDirection(ELookDirection.Down, force);
    }
    
    private void ApplyLookDirection(ELookDirection direction)
    {
        if (_cameraTable != null)
            _cameraTable.Priority = direction == ELookDirection.Down ? activePriority : inactivePriority;

        if (_cameraDealer != null)
            _cameraDealer.Priority = direction == ELookDirection.Up ? activePriority : inactivePriority;
    }
}