using System;
using UnityEngine;
using TMPro;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEditor;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;
using Random = UnityEngine.Random;

public class DealerDialogue : MonoBehaviour
{
    public Dialogue dialogueData;
    
    private DialogueManager _dialogueUI;
    private int _dialogueIndex;
    private int _lineStartFrame;
    private bool _isTyping, _isDialogueActive;
    public bool dialogActive => _isDialogueActive;

    private List<string> newChoices;
    private List<int> newDialogueIndex;
    private List<bool> newSkipChoiceIndex;
    [SerializeField] private AudioClip[] talkSound;
    
    [Header("Random Pitch")]
    [Range(0f, 3f)]
    [SerializeField] private float minPitch = 0.8f;
    [Range(0f, 3f)]
    [SerializeField] private float maxPitch = 1.2f;

    [Header("Random Volume")]
    [Range(0f, 3f)]
    [SerializeField] private float minVolume = 0.8f;
    [Range(0f, 3f)]
    [SerializeField] private float maxVolume = 1f;

    [Header("Punctuation Pauses")]
    [SerializeField] private float commaPause = 0.15f;
    [SerializeField] private float periodPause = 0.3f;

    private AudioSource _audioSource;

    private MouseInteractor _mouseInteractor;
    
    
    // currently just to check if the scene is the game scene so writer can still test
    // remove all if statements and this line when we dont need it anymore
    private bool isGameScene;
    
    private void Awake()
    {
        newChoices = new List<string>();
        newDialogueIndex = new List<int>();
        newSkipChoiceIndex = new List<bool>();
        _audioSource = GetComponent<AudioSource>();
        _mouseInteractor = FindAnyObjectByType<MouseInteractor>();
        if (SceneManager.GetActiveScene().name == "GameScene")
        {
            Debug.Log("is Game scene");
            isGameScene = true;
        }
        else
        {
            Debug.Log("isnt game scene");
            isGameScene = false;
        }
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
    
    
    // maybe better to make this a switch statement and use an enum but that is for later
    public void SetDialogueType(int index, bool write)
    {
        Debug.Log("set the type and write is: " + write);
        if (write)
        {
            dialogueData.getToDialogueType = index;
            StartDialogue();
        }
    }
    
    public void CancelDialogue()
    {
        StopAllCoroutines();
        _isDialogueActive = false;
        _isTyping = false;
        _dialogueUI.SetUpArrowBlinking(false);
        if (isGameScene)
        {
            AnimationManager.Instance.SetBoolAnimationState("Talking", false);
        }
    }

    void StartDialogue()
    {
        _dialogueUI.StopOtherDialogues(this); //stops any other speaker still typing

        _isDialogueActive = true;
        _dialogueIndex = dialogueData.getToDialogueType;
        _dialogueUI.ClearChoices();
        
        // _dialogueUI.SetDealerInfo(dialogueData.dialogueName);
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
            if (isGameScene)
            {
                AnimationManager.Instance.SetBoolAnimationState("Talking", false);
            }
            if (!TryDisplayChoices() && !ShouldAutoProgress())
            {
                _dialogueUI.SetUpArrowBlinking(true);
            }
            return;
        }

        _dialogueUI.SetUpArrowBlinking(false);

        // clear all choices
        _dialogueUI.ClearChoices();
        
        // check endDialogueLines
        if (dialogueData.endDialogueLines.Count > _dialogueIndex && dialogueData.endDialogueLines[_dialogueIndex])
        {
            EndDialogue();
            return;
        }

        // check if choice and display
        if (TryDisplayChoices())
            return;
        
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
        if (isGameScene)
        {
            AnimationManager.Instance.SetBoolAnimationState("Talking", _isTyping);
        }
        
        
        int sound = 0;
        bool insideParanthesis = false;
        string currentText = "";

        // types out one letter at the time fron the dialogueIndex
        foreach (char letter in dialogueData.dialogueLines[_dialogueIndex])
        {
            currentText += letter;
            _dialogueUI.SetDialogueText(currentText);

            if (letter == '(')
                insideParanthesis = true;
            else if (letter == ')')
                insideParanthesis = false;

            if (isGameScene && !insideParanthesis && char.IsLetterOrDigit(letter))
            {
                if (sound % 3 == 0)
                {
                    float volume = Random.Range(minVolume, maxVolume);
                    IPlayRandomAudioClip.PlayRandomAudioClipOneShot(talkSound, _audioSource, volume, minPitch, maxPitch);
                }
                sound++;

            }
            // waits a little before typing the next letter
            float waitTime = dialogueData.typingSpeed;
            if (letter == ',' || letter == '/' || letter == '=')
                waitTime += commaPause;
            else if (letter == '.' || letter == '!' || letter == '?')
                waitTime += periodPause;

            yield return new WaitForSeconds(waitTime);
        }
        _isTyping = false;
        if (isGameScene)
        {
            AnimationManager.Instance.SetBoolAnimationState("Talking", _isTyping);
        }

        if (TryDisplayChoices())
            yield break;

        // if autoProgresslines length is bigger than dialogueIndex and if the index is ticked as autoProgress
        if (ShouldAutoProgress())
        {   
            // waits a bit before auto progressing
            yield return new WaitForSeconds(dialogueData.autoProgressDelay);
            NextLine();
        }
        else
        {
            _dialogueUI.SetUpArrowBlinking(true);
        }
    }
    
    void DisplayChoices(DialogueChoice choice)
    {
        if (choice.randomChoice)
        {
            // the total of times it adds a button with a maximum of 3
            // TotalFalse makes sure only those who should be able to get an answer from get added
            int max = Math.Min(3, TotalFalse(choice));
            for (int i = 0; i < max; i++)
            {
                int rand;
                do
                { 
                    rand = Random.Range(0, choice.choices.Count); 
                } while(choice.skipChoiceIndex[rand]); // rerolls the index number as long as skipChoiceIndex is true
                
                // gets the next dialogue index
                int nextIndex = choice.nextDialogueIndexes[rand];
                
                // adds them all to a new list
                newChoices.Add(choice.choices[rand]);
                newDialogueIndex.Add(nextIndex);
                newSkipChoiceIndex.Add(choice.skipChoiceIndex[rand]);
                
                // removes them from the old list
                choice.choices.RemoveAt(rand);
                choice.nextDialogueIndexes.RemoveAt(rand);
                choice.skipChoiceIndex.RemoveAt(rand);
                int option = i;
                // creates a button with a onClick event
                _dialogueUI.CreateChoiceButton(newChoices[i], () => ChooseOptions(nextIndex, choice.randomChoice, option, choice, max));
            }
        }
        else
        {   
            // writes out all the buttons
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
        // clears the UI
        _dialogueUI.ClearChoices();
        // if randomChoice was true goes in here
        if (random)
        {
            AddBackToList(option, choice, total);
        }
        
        DisplayCurrentLine();
    }

    void AddBackToList(int option, DialogueChoice choice, int total)
    {   
        for (int i = 0; i < total; i++)
        {
            // adds them back to old list
            choice.choices.Add(newChoices[i]);
            choice.nextDialogueIndexes.Add(newDialogueIndex[i]);
            // if i is equal to the option you choose, it makes skipChoiceIndex to true
            if (i == option)
            {
                choice.skipChoiceIndex.Add(true);
            }
            else
            {
                choice.skipChoiceIndex.Add(newSkipChoiceIndex[i]);
            }
        }
        // clears the lists just in case
        newChoices.Clear();
        newDialogueIndex.Clear();
        newSkipChoiceIndex.Clear();
    }
    int TotalFalse(DialogueChoice choice)
    {
        int total = 0;
        // goes through the skip choice index list
        for (int i = 0; i < choice.skipChoiceIndex.Count; i++)
        {   
            // if the bool of that index is false then add it to total
            if (!choice.skipChoiceIndex[i])
            {
                total++;
            }
        }
        

        return total;
    }

    private bool ShouldAutoProgress()
    {
        bool inDialoguePhase = isGameScene && GameStateManager.Instance != null && GameStateManager.Instance.Phase == GameStateManager.GamePhase.Dialogue;
        bool inShopPhase = isGameScene && GameStateManager.Instance != null && GameStateManager.Instance.Phase == GameStateManager.GamePhase.Shop;
        //never auto-skip during dialogue phase
        if (inDialoguePhase || inShopPhase) return false;

        return dialogueData.autoProgressLines.Count > _dialogueIndex && dialogueData.autoProgressLines[_dialogueIndex];
    }

    private bool TryDisplayChoices()
    {
        foreach (DialogueChoice dialogueChoice in dialogueData.choices)
        {
            if (dialogueChoice.dialogueIndex == _dialogueIndex)
            {
                _dialogueUI.ClearChoices();
                DisplayChoices(dialogueChoice);
                return true;
            }
        }
        return false;
    }

    private void Update()
    {
        if (!_isDialogueActive) return;
        if (ShouldAutoProgress()) return;
        if (Time.frameCount == _lineStartFrame) return;
        if (_dialogueUI.choiceContainer.childCount > 0) return;

        bool inDialoguePhase = isGameScene && GameStateManager.Instance.Phase == GameStateManager.GamePhase.Dialogue;
        if (!inDialoguePhase && _mouseInteractor != null && _mouseInteractor.IsInteracting) return;

        if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
        {
            NextLine();
        }
    }

    void DisplayCurrentLine()
    {
        _lineStartFrame = Time.frameCount;
        _dialogueUI.SetUpArrowBlinking(false);
        StopAllCoroutines();
        StartCoroutine(TypeLine());
    }

    private bool cooldownPassed = true;
    
    public void EndDialogue()
    {
        StopAllCoroutines();
        StartCoroutine(Cooldown());
        cooldownPassed = false;

        _isDialogueActive = false;
        _isTyping = false;

        if (isGameScene)
        {
            AnimationManager.Instance.SetBoolAnimationState("Talking", false);
        }
        _dialogueUI.ClearChoices();
        _dialogueUI.SetDialogueText("");
        _dialogueUI.ShowDialogue(false);
        if (isGameScene)
        {
            _dialogueUI.FinishedDialogue();
        }
        
    }

    IEnumerator Cooldown()
    {
        yield return new WaitForSeconds(0.2f);
        Debug.Log("cooldown passed");
        cooldownPassed = true;
    }
    
    #if UNITY_EDITOR
    private void OnDisable()
    {
        if (Utility.ApplicationIsAboutToExitPlayMode() == false)
        {
            Debug.Log("exiting playmode");
            
            foreach (DialogueChoice choice in dialogueData.choices)
            {
                for (int i = 0; i < newChoices.Count; i++)
                {
                    choice.choices.Add(newChoices[i]);
                    choice.nextDialogueIndexes.Add(newDialogueIndex[i]);
                }
                newChoices.Clear();
                newDialogueIndex.Clear();
                newSkipChoiceIndex.Clear();
            }
            
            
        }
    }
    #endif
}

public static class Utility
{
    
    public static bool ApplicationIsAboutToExitPlayMode()
    {
        // checks if we are inside the unity editor
#if UNITY_EDITOR
        return EditorApplication.isPlayingOrWillChangePlaymode && Application.isPlaying;
#else
            return false;
#endif
    }
}
