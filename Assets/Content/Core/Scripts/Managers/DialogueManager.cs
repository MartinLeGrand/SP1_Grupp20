using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class DialogueManager : MonoBehaviour
{
    public static DialogueManager Instance { get; private set; } // singleton instance
    
    public GameObject dialoguePanel;
    public TMP_Text dialogueText, nameText;
    public Transform choiceContainer;
    public GameObject choiceButtonPrefab;

    private DealerDialogue _dealerDialogue;

    private enum DealerDialogueReaction
    {
        Crooked = 95,
        CameraUp = 101,
        CameraDown = 107,
        LowValue = 113,
        TutorialSub = 119,
        Repeat = 126,
        FirstThrowWin = 134,
        None = 141,
        One = 152,
        Two = 158,
        Three = 163,
        Four = 168,
        Six = 175
    }

    private enum ShopkeeperDialogueReaction
    {
        
    }

    public void SetDialogueType(int index)
    {
        if (_dealerDialogue.dialogueData.name == "DealerDialogue")
        {
            switch (index)
            {
                case 1:
                    _dealerDialogue.SetDialogueType((int)DealerDialogueReaction.Crooked);
                    break;
                case 2:
                    _dealerDialogue.SetDialogueType((int)DealerDialogueReaction.CameraUp);
                    break;
                case 3:
                    _dealerDialogue.SetDialogueType((int)DealerDialogueReaction.CameraDown);
                    break;
                case 4:
                    _dealerDialogue.SetDialogueType((int)DealerDialogueReaction.LowValue);
                    break;
                case 5:
                    _dealerDialogue.SetDialogueType((int)DealerDialogueReaction.TutorialSub);
                    break;
                case 6:
                    _dealerDialogue.SetDialogueType((int)DealerDialogueReaction.Repeat);
                    break;
                case 7:
                    _dealerDialogue.SetDialogueType((int)DealerDialogueReaction.FirstThrowWin);
                    break;
                case 8:
                    _dealerDialogue.SetDialogueType((int)DealerDialogueReaction.None);
                    break;
                case 9:
                    _dealerDialogue.SetDialogueType((int)DealerDialogueReaction.One);
                    break;
                case 10:
                    _dealerDialogue.SetDialogueType((int)DealerDialogueReaction.Two);
                    break;
                case 11:
                    _dealerDialogue.SetDialogueType((int)DealerDialogueReaction.Three);
                    break;
                case 12:
                    _dealerDialogue.SetDialogueType((int)DealerDialogueReaction.Four);
                    break;
                case 13:
                    _dealerDialogue.SetDialogueType((int)DealerDialogueReaction.Six);
                    break;
                
            }
        }
        else
        {
            switch (index)
            {
                
            }
        }
    }
    
    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject); // makes sure only once instance exists
    }

    private void Start()
    {
        _dealerDialogue = FindFirstObjectByType<DealerDialogue>();
    }

    public void ShowDialogue(bool active)
    {
        dialoguePanel.SetActive(active); // deactivates or activates the panel
    }

    public void SetDealerInfo(string dealerName)
    {
        nameText.text = dealerName;
    }

    public void SetDialogueText(string text)
    {
        dialogueText.text = text;
    }

    public void ClearChoices()
    {
        foreach (Transform child in choiceContainer) Destroy(child.gameObject); // destroyes the buttons
    }

    public void CreateChoiceButton(string choiceText, UnityEngine.Events.UnityAction onClick)
    {
        GameObject choiceButton = Instantiate(choiceButtonPrefab, choiceContainer);
        choiceButton.GetComponentInChildren<TMP_Text>().text = choiceText;
        choiceButton.GetComponent<Button>().onClick.AddListener(onClick);
    }

    public void FinishedDialogue()
    {
        if (GameStateManager.Instance.Phase == GameStateManager.GamePhase.Dialogue)
        {
            GameStateManager.Instance.SetPhase(GameStateManager.GamePhase.Game);
            AnimationManager.Instance.SetTriggerAnimationState("Dialog");
            CameraManager.Instance.ReportCamSwitchUnblock(CameraManager.BlockCameraMovement.Dealer);
        }
    }
}