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
    private List<bool> newSkipChoiceIndex;

    private void Awake()
    {
        newChoices = new List<string>();
        newDialogueIndex = new List<int>();
        newSkipChoiceIndex = new List<bool>();
    }

    private void Start()
    {
        _dialogueUI = DialogueManager.Instance;
        dialogueData.getToDialogueType = 0;
        
        foreach (DialogueChoice dialogueChoice in dialogueData.choices)
        {
            dialogueChoice.skipChoiceIndex = new List<bool>();
            dialogueChoice.skipChoiceIndex.Clear();
            for (int i = 0; i < dialogueChoice.choices.Count; i++)
            {
                dialogueChoice.skipChoiceIndex.Add(false);
            }
        }
        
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
    
    
    // maybe better to make this a switch statement and use a enum but that is for later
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
            
            int max = Math.Min(3, TotalFalse(choice));
            for (int i = 0; i < max; i++)
            {
                Debug.Log(i);
                int rand;
                do
                { 
                    rand = Random.Range(0, choice.choices.Count); 
                } while(choice.skipChoiceIndex[rand]);
                
                int nextIndex = choice.nextDialogueIndexes[rand];
                
                newChoices.Add(choice.choices[rand]);
                newDialogueIndex.Add(nextIndex);
                newSkipChoiceIndex.Add(choice.skipChoiceIndex[rand]);
                
                choice.choices.RemoveAt(rand);
                choice.nextDialogueIndexes.RemoveAt(rand);
                choice.skipChoiceIndex.RemoveAt(rand);
                
                _dialogueUI.CreateChoiceButton(newChoices[i], () => ChooseOptions(nextIndex, choice.randomChoice, i, choice, max));
            }
        }
        else
        {
            for (int i = 0; i < choice.choices.Count; i++)
            {
                int nextIndex = choice.nextDialogueIndexes[i];
                _dialogueUI.CreateChoiceButton(choice.choices[i], () => ChooseOptions(nextIndex, choice.randomChoice, i, choice, 0));
            }
        }
    }

    void ChooseOptions(int nextIndex, bool random, int option, DialogueChoice choice, int total)
    {
        
        _dialogueIndex = nextIndex;
        _dialogueUI.ClearChoices();
        if (random)
        {
            AddBackToList(option, choice, total);
        }
        
        DisplayCurrentLine();
    }

    void AddBackToList(int option, DialogueChoice choice, int total)
    {   
        Debug.Log(option);
        for (int i = 0; i < total; i++)
        {
            Debug.Log(i);
            choice.choices.Add(newChoices[i]);
            choice.nextDialogueIndexes.Add(newDialogueIndex[i]);
            if (i == option)
            {
                choice.skipChoiceIndex.Add(true);
            }
            else
            {
                choice.skipChoiceIndex.Add(newSkipChoiceIndex[i]);
            }
        }
        newChoices.Clear();
        newDialogueIndex.Clear();
        newSkipChoiceIndex.Clear();
    }
    
    int TotalFalse(DialogueChoice choice)
    {
        int total = 0;
        
        for (int i = 0; i < choice.skipChoiceIndex.Count; i++)
        {
            if (!choice.skipChoiceIndex[i])
            {
                total++;
            }
        }
        

        return total;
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
