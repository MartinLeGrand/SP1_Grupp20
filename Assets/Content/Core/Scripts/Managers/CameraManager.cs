using System;
using UnityEngine;
using UnityEngine.InputSystem;
using Unity.Cinemachine;
using Unity.VisualScripting;

public class CameraManager : MonoBehaviour
{
    public enum ELookDirection
    {
        Up,
        Down
    }

    [SerializeField] private CinemachineBrain cinemachineBrain;
    [SerializeField] private CinemachineCamera _cameraTable;
    [SerializeField] private CinemachineCamera _cameraDealer;

    [Header("Priorities")]
    [SerializeField] private int activePriority = 10;
    [SerializeField] private int inactivePriority = 0;
    
    private DiceManager _diceManager;

    private ELookDirection _lookDirection = ELookDirection.Up;
    public ELookDirection LookDirection => _lookDirection;

    private void Update()
    {
        //Debug.Log("LookDirection: " + LookDirection);
    }

    private void Awake()
    {
        _diceManager = FindFirstObjectByType<DiceManager>();
    }

    private void Start()
    {
        ApplyLookDirection(_lookDirection);
    }

    public void OnLookUp(InputAction.CallbackContext context)
    {
        if (context.performed)
            SetLookDirection(ELookDirection.Up);
    }

    public void OnLookDown(InputAction.CallbackContext context)
    {
        if (context.performed)
            SetLookDirection(ELookDirection.Down);
    }

    public void OnLookToggled(InputAction.CallbackContext context)
    {
        if (context.performed)
            SetLookDirection(_lookDirection == ELookDirection.Up
                ? ELookDirection.Down
                : ELookDirection.Up);
    }
    
    private void SetLookDirection(ELookDirection direction)
    {
        if (_lookDirection == direction)
            return;

        if (_diceManager.State != DiceManager.RollState.Finished)
            return;
        
        _lookDirection = direction;
        ApplyLookDirection(direction);
    }

    private void ApplyLookDirection(ELookDirection direction)
    {
        if (_cameraTable != null)
            _cameraTable.Priority = direction == ELookDirection.Down ? activePriority : inactivePriority;

        if (_cameraDealer != null)
            _cameraDealer.Priority = direction == ELookDirection.Up ? activePriority : inactivePriority;
    }
}