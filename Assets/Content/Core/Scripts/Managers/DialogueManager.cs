using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class DialogueManager : MonoBehaviour
{
    public static DialogueManager Instance { get; private set; } // singleton instance
    
    public GameObject dialoguePanel;
    public TMP_Text dialogueText, nameText;
    public Transform choiceContainer;
    public GameObject choiceButtonPrefab;
    [SerializeField] private TextMeshProUGUI upArrow;
    [SerializeField] private float arrowBlinkSpeed = 0.5f;

    private Coroutine _arrowBlinkCoroutine;

    private DealerDialogue _DialogueData;
    private GameObject[] founds;

    private Dealer retrigger = new Dealer(14);

    // not happy doing this but need access to end dialogue function and only think i can think of to do at this time of the day
    private DealerDialogue _dealerDialogue;
    
    private struct Dealer
    {
        public List<bool> trigger;
        
        public enum DealerDialogueReaction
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

        public Dealer(int test)
        {
            trigger = new List<bool>();
            for (int i = 0; i < test; i++)
            {
                trigger.Add(true);
            }
        }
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
        founds = GameObject.FindGameObjectsWithTag("Dialogue"); // looks for object with the tag Dialogue
        _dealerDialogue = FindAnyObjectByType<DealerDialogue>();
        foreach (GameObject found in founds)
        {
            if (found.name == "--- Dealer ---") // checks if the name is the correct one then uses its component in a variable
            {
                _DialogueData = found.GetComponent<DealerDialogue>();
            }
        }
    }

    public void SwitchDialogueData(string name)
    {
        // Does the same thing as above but as a function that can get accesed
        foreach (GameObject found in founds)
        {
            if (found.name == name)
            {   
                _DialogueData = found.GetComponent<DealerDialogue>();
                Debug.Log("active: " + _DialogueData.dialogueData.name);
            }
        }
    }

    public void StopOtherDialogues(DealerDialogue activeDialogue)
    {
        foreach (GameObject found in founds)
        {
            if (found == null) continue;

            if (found.TryGetComponent<DealerDialogue>(out var dialogue) && dialogue != activeDialogue)
            {
                dialogue.CancelDialogue();
            }
        }
    }

    // to sue for dialogue reactions
    public void SetDialogueType(int index)
    {   
        Debug.Log("active: " + _DialogueData.dialogueData.name);
        // if the dialogueData is the dealer dialogue
        if (_DialogueData.dialogueData.name == "DealerDialogue")
        {   
            // undertale dialogue looking ass code, not happy but only way i though of being able to add reactions when all dialogue lines are on the same list.
            switch (index)
            {
                case 0:  
                    // first input is to show which index the reaction comes from and the second if it should be triggered
                    // depending if we want something to not be retriggered so set "retrigger.trigger[index] = false;"
                    _DialogueData.SetDialogueType((int)Dealer.DealerDialogueReaction.Choice, retrigger.trigger[index]);
                    break;
                case 1:
                    _DialogueData.SetDialogueType((int)Dealer.DealerDialogueReaction.Crooked, retrigger.trigger[index]);
                    retrigger.trigger[index] = false;
                    break;
                case 2:
                    _DialogueData.SetDialogueType((int)Dealer.DealerDialogueReaction.CameraUp, retrigger.trigger[index]);
                    break;
                case 3:
                    _DialogueData.SetDialogueType((int)Dealer.DealerDialogueReaction.CameraDown, retrigger.trigger[index]);
                    break;
                case 4:
                    _DialogueData.SetDialogueType((int)Dealer.DealerDialogueReaction.LowValue, retrigger.trigger[index]);
                    retrigger.trigger[index] = false;
                    break;
                case 5:
                    _DialogueData.SetDialogueType((int)Dealer.DealerDialogueReaction.TutorialSub, retrigger.trigger[index]);
                    break;
                case 6:
                    _DialogueData.SetDialogueType((int)Dealer.DealerDialogueReaction.Repeat, retrigger.trigger[index]);
                    break;
                case 7:
                    _DialogueData.SetDialogueType((int)Dealer.DealerDialogueReaction.FirstThrowWin, retrigger.trigger[index]);
                    break;
                case 8:
                    _DialogueData.SetDialogueType((int)Dealer.DealerDialogueReaction.None, retrigger.trigger[index]);
                    retrigger.trigger[index] = false;
                    break;
                case 9:
                    _DialogueData.SetDialogueType((int)Dealer.DealerDialogueReaction.One, retrigger.trigger[index]);
                    retrigger.trigger[index] = false;
                    break;
                case 10:
                    _DialogueData.SetDialogueType((int)Dealer.DealerDialogueReaction.Two, retrigger.trigger[index]);
                    retrigger.trigger[index] = false;
                    break;
                case 11:
                    _DialogueData.SetDialogueType((int)Dealer.DealerDialogueReaction.Three, retrigger.trigger[index]);
                    retrigger.trigger[index] = false;
                    break;
                case 12:
                    _DialogueData.SetDialogueType((int)Dealer.DealerDialogueReaction.Four, retrigger.trigger[index]);
                    retrigger.trigger[index] = false;
                    break;
                case 13:
                    _DialogueData.SetDialogueType((int)Dealer.DealerDialogueReaction.Six, retrigger.trigger[index]);
                    retrigger.trigger[index] = false;
                    break;
                default:
                    Debug.LogError("case: " + index + " does not exist for: " + _DialogueData.dialogueData.name);
                    break;
                
            }
        }
        else if (_DialogueData.dialogueData.name == "ShopkeeperDialogue")// anything else, aka just the shopkeeper dialogue
        {
            switch (index)
            {
                case 0:
                    _DialogueData.SetDialogueType((int)ShopkeeperDialogueReaction.Choice,true);
                    break;
                case 1:
                    _DialogueData.SetDialogueType((int)ShopkeeperDialogueReaction.ClearWithCheat, true);
                    break;
                case 2:
                    _DialogueData.SetDialogueType((int)ShopkeeperDialogueReaction.ClearWithoutCheating, true);
                    break;
                case 3:
                    _DialogueData.SetDialogueType((int)ShopkeeperDialogueReaction.ManyBullets, true);
                    break;
                case 4:
                    _DialogueData.SetDialogueType((int)ShopkeeperDialogueReaction.Intro, true);
                    break;
                case 5:
                    _DialogueData.SetDialogueType((int)ShopkeeperDialogueReaction.Pondering, true);
                    break;
                case 6:
                    _DialogueData.SetDialogueType((int)ShopkeeperDialogueReaction.Free, true);
                    break;
                case 7:
                    _DialogueData.SetDialogueType((int)ShopkeeperDialogueReaction.Low, true);
                    break;
                case 8:
                    _DialogueData.SetDialogueType((int)ShopkeeperDialogueReaction.High, true);
                    break;
                case 9:
                    _DialogueData.SetDialogueType((int)ShopkeeperDialogueReaction.Highest, true);
                    break;
                case 10:
                    _DialogueData.SetDialogueType((int)ShopkeeperDialogueReaction.Gun, true);
                    break;
                case 11:
                    _DialogueData.SetDialogueType((int)ShopkeeperDialogueReaction.GuranteWin, true);
                    break;
                default:
                    Debug.LogError("case: " + index + " does not exist for: " + _DialogueData.dialogueData.name);
                    break;

            }
        }
        else
        {
            
            StartCoroutine(Cooldown());
            switch (index)
            {
                case 0:
                    _DialogueData.SetDialogueType(1,true); // intro - check
                    break;
                case 1:
                    _DialogueData.SetDialogueType(6,true); // pick up multiple tutorial - check
                    break;
                case 2:
                    _DialogueData.SetDialogueType(11,true); // put away to start - check
                    break;
                case 3:
                    _DialogueData.SetDialogueType(14,true); // game explanation - check
                    break;
                case 4:
                    _DialogueData.SetDialogueType(22,true); // fail
                    break;
                case 5:
                    _DialogueData.SetDialogueType(28,true); // after cheating first time - check
                    break;
                case 6:
                    _DialogueData.SetDialogueType(33,true); // success
                    break;
                case 7:
                    _DialogueData.SetDialogueType(44,true); // shop intro - check
                    break;
                case 8:
                    _DialogueData.SetDialogueType(53,true); // plate tutorial - check
                    break;
                case 9:
                    _DialogueData.SetDialogueType(64,true); // shop second time - check
                    break;
                case 10:
                    _DialogueData.SetDialogueType(72,true); // no tutorial - check
                    break;
                
            }
            

        }
    }

    IEnumerator Cooldown()
    {
        yield return new WaitForSeconds(0.5f);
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

        bool hasText = text != "";
        upArrow.gameObject.SetActive(hasText);
        if (!hasText)
            SetUpArrowBlinking(false);
    }

    public void SetUpArrowBlinking(bool blink)
    {
        if (_arrowBlinkCoroutine != null)
        {
            StopCoroutine(_arrowBlinkCoroutine);
            _arrowBlinkCoroutine = null;
        }

        if (upArrow == null) 
            return;

        if (blink)
        {
            _arrowBlinkCoroutine = StartCoroutine(BlinkUpArrow());
        }
        else
        {
            upArrow.enabled = true;
        }
    }

    private IEnumerator BlinkUpArrow()
    {
        upArrow.enabled = true;
        while (true)
        {
            yield return new WaitForSeconds(arrowBlinkSpeed);
            upArrow.enabled = !upArrow.enabled;
        }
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

    public void EndDialogue()
    {
        if (_DialogueData != null)
            _dealerDialogue.EndDialogue();
    }
}