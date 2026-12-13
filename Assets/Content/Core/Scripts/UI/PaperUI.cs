using System;
using System.Linq;
using TMPro;
using UnityEngine;

public class PaperUI : MonoBehaviour
{
    public enum PaperState
    {
        None,
        Empty,
        Shop,
        Game
    }
    
    [SerializeField] private RevolverUI revolverUI;
    
    [SerializeField] private TextMeshProUGUI targetText;
    [SerializeField] private TextMeshProUGUI rollResultText;
    [SerializeField] private TextMeshProUGUI individualRolledText;
    [SerializeField] private TextMeshProUGUI moneyText;

    [SerializeField] private GameObject gameUI;
    [SerializeField] private GameObject shopUI;
    
    private PaperState _state = PaperState.None;

    [SerializeField] private ShopDieUI[] _shopDieUis;

    private void Awake()
    {
        revolverUI.enabled = false;
        revolverUI.SetRevolverSprite(0);
    }

    public void SetPaperState(PaperState state)
    {
        if (_state == state) return;
        
        PaperState previousState = _state;
        _state = state;
        
        Debug.Log("New Paper State: " + _state);
        switch (state)
        {
            case PaperState.Empty:
                gameUI.SetActive(false);
                shopUI.SetActive(false);
                targetText.text = "";
                break;
            case PaperState.Shop:
                gameUI.SetActive(false);
                shopUI.SetActive(true);
                break;
            case PaperState.Game:
                gameUI.SetActive(true);
                shopUI.SetActive(false);
                
                rollResultText.text = "";
                individualRolledText.text = "";
                break;
        }
    }
    public void SetRevolverBullets(int bulletsInRevolver)
    {
        revolverUI.gameObject.SetActive(true);
        revolverUI.SetRevolverSprite(bulletsInRevolver);
    }

    #region Shop UI

    public void SetMoney(int money)
    {
        moneyText.text = money.ToString();
    }

    public void OnDieBought(int die)
    {
        _shopDieUis[die - 1].BuyDie(true);
    }

    public void UncheckAllDiceBought()
    {
        for (int i = 0; i < 3; i++)
        {
            _shopDieUis[i].BuyDie(false);
        }
    }
    #endregion
    
    #region Game UI
    public void SetTarget(string target)
    {
        targetText.text = target;
    }
    
    public void SetDiceScore(DiceManager.RollResult result)
    {
        rollResultText.text = result.value.ToString();

        if (result.ScoredDice == null || result.ScoredDice.Count == 0)
        {
            individualRolledText.text = "";
            return;
        }

        string parts = string.Join(", ", result.ScoredDice.Select(d => d.Contribution));
        individualRolledText.text = $"({parts})";
    }
    #endregion

}
