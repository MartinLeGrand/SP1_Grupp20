using UnityEngine;
using System.Collections.Generic;
using UnityEngine.Serialization;

[CreateAssetMenu(fileName = "NewDialogue", menuName = "Dialogue")]
public class Dialogue : ScriptableObject
{
    public string dialogueName;
    public string[] dialogueLines;
    public List<bool> autoProgressLines;
    public List<bool> endDialogueLines; // mark where it ends
    public float autoProgressDelay = 1.5f;
    public float typingSpeed = 0.05f;

    public List<DialogueChoice> choices;
    
    [HideInInspector]
    public int getToDialogueType;

}

[System.Serializable]
public class DialogueChoice
{
    public int dialogueIndex; //Dialogue line where choice appear
    public List<string> choices; // player response options
    public List<int> nextDialogueIndexes; // where choice leads
    public List<bool> skipChoiceIndex; //
    public bool randomChoice; // if the choices are ment to be randomly generated
}
