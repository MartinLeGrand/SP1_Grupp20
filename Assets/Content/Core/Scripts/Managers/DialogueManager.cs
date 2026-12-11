using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class DialogueManager : MonoBehaviour
{
    public static DialogueManager Instance {get; private set;} // singleton instance
    
    public GameObject dialoguePanel;
    public TMP_Text dialogueText, nameText;
    public Transform choiceContainer;
    public GameObject choiceButtonPrefab;
    
    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject); // makes sure only once instance exists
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
        }
        CameraManager.Instance.ReportCamSwitchUnblock(CameraManager.BlockCameraMovement.Dealer);
    }
    
}
