using System;
using TMPro;
using UnityEngine;

public class PaperUI : MonoBehaviour
{
    public enum PaperState
    {
        Empty,
        Shop,
        Game
    }
    
    [SerializeField] private RevolverUI revolverUI;
    
    [SerializeField] private TextMeshProUGUI targetText;
    [SerializeField] private TextMeshProUGUI rollResultText;
    [SerializeField] private TextMeshProUGUI individualRolledText;

    [SerializeField] private GameObject gameUI;
    [SerializeField] private GameObject shopUI;
    
    private PaperState _state = PaperState.Empty;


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
                targetText.text = "";
                break;
        }
    }
    public void SetRevolverBullets(int bulletsInRevolver)
    {
        revolverUI.SetRevolverSprite(bulletsInRevolver);
    }

    public void SetTarget(string target)
    {
        
    }
    
    public void SetDiceScore(DiceManager.RollResult result)
    {
        rollResultText.text = result.value.ToString();
        individualRolledText.text = "(";
        foreach (DiceManager.DieState i in result.diceResults)
        {
            individualRolledText.text += i.value + " ";
        }
        individualRolledText.text += ")";
    }

}
