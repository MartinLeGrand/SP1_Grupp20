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
            DialogueManager.Instance.EndDialogue();
            DialogueManager.Instance.SwitchDialogueData("TutorialManager");
            DialogueManager.Instance.SetDialogueType(10);
        }
    }

    public void PickupTutorial()
    {
        if (PickupTutorialDone) return;
        PickupTutorialDone = true;
        Debug.Log("PickupTutorial");
        // pickup tutorial dialogue
        DialogueManager.Instance.EndDialogue();
        DialogueManager.Instance.SwitchDialogueData("TutorialManager");
        DialogueManager.Instance.SetDialogueType(0);
    }

    public void PickupMultipleTutorial()
    {
        if (PickupMultipleTutorialDone) return;
        PickupMultipleTutorialDone = true;
        Debug.Log("PickupMultipleTutorial");
        // pickup multiple tutorial dialogue
        DialogueManager.Instance.EndDialogue();
        DialogueManager.Instance.SwitchDialogueData("TutorialManager");
        StartCoroutine(Wait(1));
    }

    public void BagTutorial()
    {
        if (BagTutorialDone) return;
        BagTutorialDone = true;
        Debug.Log("BagTutorial");
        _bagVisibility.SetVisibility(true);
        // bag tutorial dialogue
        DialogueManager.Instance.EndDialogue();
        DialogueManager.Instance.SwitchDialogueData("TutorialManager");
        StartCoroutine(Wait(2));
    }

    public void GameTutorial()
    {
        if  (GameTutorialDone) return;
        GameTutorialDone = true;
        Debug.Log("GameTutorial");
        // game tutorial dialogue
        DialogueManager.Instance.EndDialogue();
        DialogueManager.Instance.SwitchDialogueData("TutorialManager");
        StartCoroutine(Wait(3));
    }
    
    public void PlateTutorial()
    {
        if (PlateTutorialDone) return;
        PlateTutorialDone =  true;
        Debug.Log("DoPlateTutorial");
        _plateVisibility.SetVisibility(true);
        // plate tutorial dialogue
        DialogueManager.Instance.EndDialogue();
        DialogueManager.Instance.SwitchDialogueData("TutorialManager");
        StartCoroutine(Wait(8));
    }

    public void ShopTutorial()
    {
        if (ShopTutorialDone) return;
        ShopTutorialDone = true;
        Debug.Log("ShopTutorial");
        // shop tutorial dialogue
        DialogueManager.Instance.EndDialogue();
        DialogueManager.Instance.SwitchDialogueData("TutorialManager");
        StartCoroutine(Wait(7));
    }

    public void TarotTutorial()
    {
        if (TarotTutorialDone) return;
        TarotTutorialDone = true;
        Debug.Log("TarotTutorial");
        // tarot tutorial dialogue
        DialogueManager.Instance.EndDialogue();
        DialogueManager.Instance.SwitchDialogueData("TutorialManager");
        StartCoroutine(Wait(9));
    }

    public void HitTargetTutorial()
    {
        if (HitTargetAtFirstTutorialDone) return;
        HitTargetAtFirstTutorialDone = true;
        Debug.Log("HitTargetTutorial");
        // hit target tutorial dialogue
        DialogueManager.Instance.EndDialogue();
        DialogueManager.Instance.SwitchDialogueData("TutorialManager");
        StartCoroutine(Wait(6));
    }

    public void MissTargetTutorial()
    {
        if (HitTargetAtFirstTutorialDone) return;
        HitTargetAtFirstTutorialDone = true;
        Debug.Log("MissTargetTutorial");
        // hit target tutorial dialogue
        DialogueManager.Instance.EndDialogue();
        DialogueManager.Instance.SwitchDialogueData("TutorialManager");
        StartCoroutine(Wait(4));
    }
    
    public void LeaveTutorial()
    {
        _gameStateManager.SetPhase(GameStateManager.GamePhase.Game);
    }
    
    // this was ment to hopefully fix that some tutorial dialog for some reason does not show if stuff goes a bit to fast
    // could probably fix it by looking dice interactions (and submit) when the tutorial dialog is showing but i am not about to spend 2 hours due to my not being able to think
    // also not removing for it to come back to haunt me in 5-10 years when i check back on the god awful shit code i have done around 00.00 in university
    // if you read this. check up on your poor programmer that is being kept in the basement.
    private IEnumerator Wait(int index)
    {
        yield return new WaitForSeconds(0.3f);
        DialogueManager.Instance.SetDialogueType(index);
    }
}
