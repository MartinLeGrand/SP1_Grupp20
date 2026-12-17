using System;
using UnityEngine;

public class TutorialManager : MonoBehaviour
{
    
    [SerializeField] ToggleVisibility _bagVisibility;
    [SerializeField] ToggleVisibility _paperVisibility;
    [SerializeField] ToggleVisibility _submitVisibility;
    [SerializeField] ToggleVisibility _plateVisibility;
    
    private GameStateManager _gameStateManager;
    
    public bool DoTutorial = false;
    public int TutorialPhase = 0;
    public bool PickupTutorialDone = false;
    public bool PickupMultipleTutorialDone = false;
    public bool BagTutorialDone = false;
    public bool GameTutorialDone = false;
    public bool PlateTutorialDone = false;
    public bool TarotTutorialDone = false;
    public bool ShopTutorialDone = false;
    
    private void Awake()
    {
        _gameStateManager = FindAnyObjectByType<GameStateManager>();
    }

    #region ShowHide

    public void ShowBag(bool show)
    {
        _bagVisibility.SetVisibility(show);
    }

    public void ShowPaper(bool show)
    {
        _paperVisibility.SetVisibility(show);
    }

    public void ShowSubmit(bool show)
    {
        _submitVisibility.SetVisibility(show);
    }

    public void ShowPlate(bool show)
    {
        _plateVisibility.SetVisibility(show);
    }
    #endregion

    public void WelcomePlayer(bool tutorial)
    {
        DoTutorial = tutorial;
        if (tutorial)
        {
            PickupTutorial();
        }
        else
        {
            // generic welcome dialogue.
        }
    }

    public void PickupTutorial()
    {
        if (PickupTutorialDone) return;
        PickupTutorialDone = true;
        Debug.Log("PickupTutorial");
        // pickup tutorial dialogue
    }

    public void PickupMultipleTutorial()
    {
        if (PickupMultipleTutorialDone) return;
        PickupMultipleTutorialDone = true;
        Debug.Log("PickupMultipleTutorial");
        // pickup multiple tutorial dialogue
    }

    public void BagTutorial()
    {
        if (BagTutorialDone) return;
        BagTutorialDone = true;
        Debug.Log("BagTutorial");
        _bagVisibility.SetVisibility(true);
        // bag tutorial dialogue
    }

    public void GameTutorial()
    {
        if  (GameTutorialDone) return;
        GameTutorialDone = true;
        Debug.Log("GameTutorial");
        // game tutorial dialogue
    }
    
    public void PlateTutorial()
    {
        if (PlateTutorialDone) return;
        PlateTutorialDone =  true;
        Debug.Log("DoPlateTutorial");
        _plateVisibility.SetVisibility(true);
        // plate tutorial dialogue
    }

    public void ShopTutorial()
    {
        if (ShopTutorialDone) return;
        ShopTutorialDone = true;
        Debug.Log("ShopTutorial");
        // shop tutorial dialogue
    }

    public void TarotTutorial()
    {
        if (TarotTutorialDone) return;
        TarotTutorialDone = true;
        Debug.Log("TarotTutorial");
        // tarot tutorial dialogue
    }
    
    public void LeaveTutorial()
    {
        _gameStateManager.SetPhase(GameStateManager.GamePhase.Game);
    }
}
