using System;
using System.Collections;
using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class TutorialManager : MonoBehaviour
{
    public static TutorialManager Instance;
    
    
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
    public bool HitTargetAtFirstTutorialDone = false;
    public bool MissedTargetAtFirstTutorialDone = false;
    
    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject); // makes sure only once instance exists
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
            DialogueManager.Instance.SwitchDialogueData("TutorialManager");
            DialogueManager.Instance.SetDialogueType(10);
        }
    }

    public void PickupTutorial()
    {
        if (PickupTutorialDone) return;
        Debug.Log("PickupTutorial");
        // pickup tutorial dialogue
        DialogueManager.Instance.SwitchDialogueData("TutorialManager");
        DialogueManager.Instance.SetDialogueType(0);
        PickupTutorialDone = true;
        Debug.Log("PickupTutorial DONE");
    }

    public void PickupMultipleTutorial()
    {
        if (PickupMultipleTutorialDone) return;
        Debug.Log("PickupMultipleTutorial");
        // pickup multiple tutorial dialogue
        DialogueManager.Instance.SwitchDialogueData("TutorialManager");
        DialogueManager.Instance.SetDialogueType(1);
        PickupMultipleTutorialDone = true;
        Debug.Log("PickupMultipleTutorial DONE");
    }

    public void BagTutorial()
    {
        if (BagTutorialDone) return;
        BagTutorialDone = true;
        Debug.Log("BagTutorial");
        _bagVisibility.SetVisibility(true);
        // bag tutorial dialogue
        DialogueManager.Instance.SwitchDialogueData("TutorialManager");
        DialogueManager.Instance.SetDialogueType(2);
    }

    public void GameTutorial()
    {
        if  (GameTutorialDone) return;
        GameTutorialDone = true;
        Debug.Log("GameTutorial");
        // game tutorial dialogue
        DialogueManager.Instance.SwitchDialogueData("TutorialManager");
        DialogueManager.Instance.SetDialogueType(3);
    }
    
    public void PlateTutorial()
    {
        if (PlateTutorialDone) return;
        PlateTutorialDone =  true;
        Debug.Log("DoPlateTutorial");
        _plateVisibility.SetVisibility(true);
        // plate tutorial dialogue
        DialogueManager.Instance.SwitchDialogueData("TutorialManager");
        DialogueManager.Instance.SetDialogueType(8);
    }

    public void ShopTutorial()
    {
        if (ShopTutorialDone) return;
        Debug.Log("ShopTutorial");
        // shop tutorial dialogue
        DialogueManager.Instance.SwitchDialogueData("TutorialManager");
        DialogueManager.Instance.SetDialogueType(7);
        ShopTutorialDone = true;
        Debug.Log("ShopTutorial DONE");
    }

    public void TarotTutorial()
    {
        if (TarotTutorialDone) return;
        TarotTutorialDone = true;
        Debug.Log("TarotTutorial");
        // tarot tutorial dialogue
        DialogueManager.Instance.SwitchDialogueData("TutorialManager");
        DialogueManager.Instance.SetDialogueType(9);
    }

    public void HitTargetTutorial()
    {
        if (HitTargetAtFirstTutorialDone) return;
        HitTargetAtFirstTutorialDone = true;
        Debug.Log("HitTargetTutorial");
        // hit target tutorial dialogue
        DialogueManager.Instance.SwitchDialogueData("TutorialManager");
        DialogueManager.Instance.SetDialogueType(6);
    }

    public void MissTargetTutorial()
    {
        if (HitTargetAtFirstTutorialDone) return;
        HitTargetAtFirstTutorialDone = true;
        Debug.Log("MissTargetTutorial");
        // hit target tutorial dialogue
        DialogueManager.Instance.SwitchDialogueData("TutorialManager");
        DialogueManager.Instance.SetDialogueType(4);
    }
    
    public void LeaveTutorial()
    {
        _gameStateManager.SetPhase(GameStateManager.GamePhase.Game);
    }
    
}
