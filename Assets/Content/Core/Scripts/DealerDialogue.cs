using System;
using UnityEngine;
using TMPro;
using System.Collections;
using System.Collections.Generic;
using Random = UnityEngine.Random;

public class DealerDialogue : MonoBehaviour
{
    public Dialogue dialogueData;
    
    private DialogueManager _dialogueUI;
    private int _dialogueIndex;
    private bool _isTyping, _isDialogueActive;

    private void Start()
    {
        _dialogueUI = DialogueManager.Instance;
    }

    public void DialogActive()
    {
        if (_isDialogueActive)
        {
            NextLine();
        }
        else
        {
            StartDialogue();
        }
    }

    void StartDialogue()
    {
        _isDialogueActive = true;
        _dialogueIndex = 0;
        
        _dialogueUI.SetDealerInfo(dialogueData.name);
        _dialogueUI.ShowDialogue(true);
        
        // Type dialogue line
        DisplayCurrentLine();
    }

    void NextLine()
    {
        if (_isTyping)
        {   
            // skips typing animations and just shows the full line
            StopAllCoroutines();
            _dialogueUI.SetDialogueText(dialogueData.dialogueLines[_dialogueIndex]);
            _isTyping = false;
        }
        
        // clear all choices
        _dialogueUI.ClearChoices();
        
        // check endDialogueLines
        if (dialogueData.endDialogueLines.Length > _dialogueIndex && dialogueData.endDialogueLines[_dialogueIndex])
        {
            EndDialogue();
            return;
        }
        
        // check if choice and display
        foreach (DialogueChoice dialogueChoice in dialogueData.choices)
        {
            if (dialogueChoice.dialogueIndex == _dialogueIndex)
            {
                DisplayChoices(dialogueChoice);
                return;
            }
        }
        
        if (++_dialogueIndex < dialogueData.dialogueLines.Length)
        {   
            // if another line exist, type next line
            DisplayCurrentLine();
        }
        else
        {
            EndDialogue();
        }
    }
    
    IEnumerator TypeLine()
    {
        _isTyping = true;
        _dialogueUI.SetDialogueText("");
        
        // types out one letter at the time fron the dialogueIndex
        foreach (char letter in dialogueData.dialogueLines[_dialogueIndex])
        {
            _dialogueUI.SetDialogueText(_dialogueUI.dialogueText.text += letter);
            // waits a little before typing the next letter
            yield return new WaitForSeconds(dialogueData.typingSpeed);
        }
        _isTyping = false;
        
        // if autoProgresslines length is bigger than dialogueIndex and if the index is ticked as autoProgress
        if (dialogueData.autoProgressLines.Length > _dialogueIndex && dialogueData.autoProgressLines[_dialogueIndex])
        {   
            // waits a bit before auto progressing
            yield return new WaitForSeconds(dialogueData.autoProgressDelay);
            NextLine();
        }
    }

    void DisplayChoices(DialogueChoice choice)
    {   
        for (int i = 0; i < choice.choices.Length; i++)
        {
            int nextIndex = choice.nextDialogueIndexes[i];
            _dialogueUI.CreateChoiceButton(choice.choices[i], () => ChooseOptions(nextIndex));
        }
    }

    void ChooseOptions(int nextIndex)
    {
        _dialogueIndex = nextIndex;
        _dialogueUI.ClearChoices();
        DisplayCurrentLine();
    }

    void DisplayCurrentLine()
    {
        StopAllCoroutines();
        StartCoroutine(TypeLine());
    }
    
    public void EndDialogue()
    {
        StopAllCoroutines();
        _isDialogueActive = false;
        _dialogueUI.SetDialogueText("");
        _dialogueUI.ShowDialogue(false);
    }
    
}
