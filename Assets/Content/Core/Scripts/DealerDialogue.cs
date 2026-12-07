using System;
using UnityEngine;
using TMPro;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using Random = UnityEngine.Random;

public class DealerDialogue : MonoBehaviour
{
    public Dialogue dialogueData;
    
    private DialogueManager _dialogueUI;
    private int _dialogueIndex;
    private bool _isTyping, _isDialogueActive;

    private List<string> newChoices;
    private List<int> newDialogueIndex;

    private void Awake()
    {
        newChoices = new List<string>();
        newDialogueIndex = new List<int>();
        
    }

    private void Start()
    {
        _dialogueUI = DialogueManager.Instance;
        dialogueData.getToDialogueType = 0;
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

    public void SetDialogueType(int index)
    {
        dialogueData.getToDialogueType = index;
    }
    
    void StartDialogue()
    {
        _isDialogueActive = true;
        _dialogueIndex = dialogueData.getToDialogueType;
        
        _dialogueUI.SetDealerInfo(dialogueData.dialogueName);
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
        if (dialogueData.endDialogueLines.Count > _dialogueIndex && dialogueData.endDialogueLines[_dialogueIndex])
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
        if (dialogueData.autoProgressLines.Count > _dialogueIndex && dialogueData.autoProgressLines[_dialogueIndex])
        {   
            // waits a bit before auto progressing
            yield return new WaitForSeconds(dialogueData.autoProgressDelay);
            NextLine();
        }
    }

    void DisplayChoices(DialogueChoice choice)
    {
        foreach (var VARIABLE in choice.choices)
        {
            Debug.Log(VARIABLE);
        }
        
        if (choice.randomChoice)
        {
            int max = Math.Min(3, choice.choices.Count);
            for (int i = 0; i < max; i++)
            {
                
                int rand = Random.Range(0, choice.choices.Count);
                int nextIndex = choice.nextDialogueIndexes[rand];
                
                newChoices.Add(choice.choices[rand]);
                newDialogueIndex.Add(nextIndex);
                
                choice.choices.RemoveAt(rand);
                choice.nextDialogueIndexes.RemoveAt(rand);
                
                _dialogueUI.CreateChoiceButton(newChoices[i], () => ChooseOptions(nextIndex, choice.randomChoice, i, choice));
            }
        }
        else
        {
            for (int i = 0; i < choice.choices.Count; i++)
            {
                int nextIndex = choice.nextDialogueIndexes[i];
                _dialogueUI.CreateChoiceButton(choice.choices[i], () => ChooseOptions(nextIndex, choice.randomChoice, i, choice));
            }
        }
    }

    void ChooseOptions(int nextIndex, bool random, int option, DialogueChoice choice)
    {
        
        _dialogueIndex = nextIndex;
        _dialogueUI.ClearChoices();
        if (random)
        {
            AddBackToList(option, choice);
        }
        
        DisplayCurrentLine();
    }

    void AddBackToList(int option, DialogueChoice choice)
    {   
        int max = Math.Min(3, choice.choices.Count);
        for (int i = 0; i < max; i++)
        {
            if (i == option) return;
            choice.choices.Add(newChoices[i]);
            choice.nextDialogueIndexes.Add(newDialogueIndex[i]);
        }
        newChoices.Clear();
        newDialogueIndex.Clear();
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
        _dialogueUI.ClearChoices();
        _dialogueUI.SetDialogueText("");
        _dialogueUI.ShowDialogue(false);
    }
    
}
