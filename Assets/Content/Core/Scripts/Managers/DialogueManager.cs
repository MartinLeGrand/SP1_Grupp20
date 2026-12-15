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

    private DealerDialogue _DialogueData;
    private GameObject[] founds;

    private enum DealerDialogueReaction
    {
        Choice = 0,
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
        Choice = 0,
        ClearWithCheat = 160,
        ClearWithoutCheating = 170,
        ManyBullets = 180,
        Intro = 188,
        Pondering = 195,
        Free = 204,
        Low = 210,
        High = 215,
        Highest = 220,
        Gun = 227,
        GuranteWin = 235
    }
    
    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject); // makes sure only once instance exists
    }

    private void Start()
    {
        // such an abominaton of a fix im doing here to allow dialogue switching
        founds = GameObject.FindGameObjectsWithTag("Dialogue");
        foreach (GameObject found in founds)
        {
            if (found.name == "--- Dealer ---")
            {
                _DialogueData = found.GetComponent<DealerDialogue>();
            }
        }
    }

    public void SwitchDialogueData(string name)
    {
        foreach (GameObject found in founds)
        {
            if (found.name == name)
            {   
                Debug.Log("active: " + found.name);
                _DialogueData = found.GetComponent<DealerDialogue>();
            }
        }
    }
    
    // to sue for dialogue reactions
    public void SetDialogueType(int index)
    {   
        // if the dialogueData is the dealer dialogue
        if (_DialogueData.dialogueData.name == "DealerDialogue")
        {
            switch (index)
            {
                case 0:
                    _DialogueData.SetDialogueType((int)DealerDialogueReaction.Choice);
                    break;
                case 1:
                    _DialogueData.SetDialogueType((int)DealerDialogueReaction.Crooked);
                    break;
                case 2:
                    _DialogueData.SetDialogueType((int)DealerDialogueReaction.CameraUp);
                    break;
                case 3:
                    _DialogueData.SetDialogueType((int)DealerDialogueReaction.CameraDown);
                    break;
                case 4:
                    _DialogueData.SetDialogueType((int)DealerDialogueReaction.LowValue);
                    break;
                case 5:
                    _DialogueData.SetDialogueType((int)DealerDialogueReaction.TutorialSub);
                    break;
                case 6:
                    _DialogueData.SetDialogueType((int)DealerDialogueReaction.Repeat);
                    break;
                case 7:
                    _DialogueData.SetDialogueType((int)DealerDialogueReaction.FirstThrowWin);
                    break;
                case 8:
                    _DialogueData.SetDialogueType((int)DealerDialogueReaction.None);
                    break;
                case 9:
                    _DialogueData.SetDialogueType((int)DealerDialogueReaction.One);
                    break;
                case 10:
                    _DialogueData.SetDialogueType((int)DealerDialogueReaction.Two);
                    break;
                case 11:
                    _DialogueData.SetDialogueType((int)DealerDialogueReaction.Three);
                    break;
                case 12:
                    _DialogueData.SetDialogueType((int)DealerDialogueReaction.Four);
                    break;
                case 13:
                    _DialogueData.SetDialogueType((int)DealerDialogueReaction.Six);
                    break;
                
            }
        }
        else // anything else, aka just the shopkeeper dialogue
        {
            switch (index)
            {
                case 0:
                    _DialogueData.SetDialogueType((int)ShopkeeperDialogueReaction.Choice);
                    break;
                case 1:
                    _DialogueData.SetDialogueType((int)ShopkeeperDialogueReaction.ClearWithCheat);
                    break;
                case 2:
                    _DialogueData.SetDialogueType((int)ShopkeeperDialogueReaction.ClearWithoutCheating);
                    break;
                case 3:
                    _DialogueData.SetDialogueType((int)ShopkeeperDialogueReaction.ManyBullets);
                    break;
                case 4:
                    _DialogueData.SetDialogueType((int)ShopkeeperDialogueReaction.Intro);
                    break;
                case 5:
                    _DialogueData.SetDialogueType((int)ShopkeeperDialogueReaction.Pondering);
                    break;
                case 6:
                    _DialogueData.SetDialogueType((int)ShopkeeperDialogueReaction.Free);
                    break;
                case 7:
                    _DialogueData.SetDialogueType((int)ShopkeeperDialogueReaction.Low);
                    break;
                case 8:
                    _DialogueData.SetDialogueType((int)ShopkeeperDialogueReaction.High);
                    break;
                case 9:
                    _DialogueData.SetDialogueType((int)ShopkeeperDialogueReaction.Highest);
                    break;
                case 10:
                    _DialogueData.SetDialogueType((int)ShopkeeperDialogueReaction.Gun);
                    break;
                case 11:
                    _DialogueData.SetDialogueType((int)ShopkeeperDialogueReaction.GuranteWin);
                    break;

            }
        }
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