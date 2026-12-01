using System;
using UnityEngine;

public class ShopManager : MonoBehaviour
{
    private GameStateManager _gameStateManager;
    private DiceManager _diceManager;
    private PickupScript _pickupScript;

    
    private bool _startingMoneyDecided = false;
    public bool CanBuy => _startingMoneyDecided;
    
    private int _money = 0;
    
    
    
    private void Awake()
    {
        _gameStateManager = FindFirstObjectByType<GameStateManager>();
        _diceManager = FindFirstObjectByType<DiceManager>();
        _pickupScript = FindFirstObjectByType<PickupScript>();
    }

    public bool TrySpend(int cost)
    {
        if (cost < _money)
        {
            SetMoney(_money -= cost);
            Debug.Log(_money);
            return true;
        }
        return false;
    }
    
    public void SetStartingMoney(int money)
    {
        if (_startingMoneyDecided)
        {
            Debug.LogWarning("Tried to set starting money twice in one shop phase!");
            return;
        }
        SetMoney(money);
        _startingMoneyDecided = true;
    }

    private void SetMoney(int money)
    {
        _money = money;
        Debug.Log("Current money:" + _money);
    }

    public void EnterShop()
    {
        SetMoney(0);
        _startingMoneyDecided = false;
        _diceManager.SetAllLocked(false);
        
        _pickupScript.DropAll();
        _diceManager.ReturnAllDiceToBag();
    }
    
    public void LeaveShop()
    {
        if (_diceManager.State != DiceManager.RollState.Finished) return;
        _diceManager.ReturnAllDiceToBag();
        _diceManager.SetAllLocked(false);
        _startingMoneyDecided = false;
        _gameStateManager.SetPhase(GameStateManager.GamePhase.Dialogue);
    }
}
