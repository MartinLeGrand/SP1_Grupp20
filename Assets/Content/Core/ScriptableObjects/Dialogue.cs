using UnityEngine;

[CreateAssetMenu(fileName = "NewDialogue", menuName = "Dialogue")]
public class Dialogue : ScriptableObject
{
    public string name;
    public string[] dialogueLines;
    public bool[] autoProgressLines;
    public bool[] endDialogueLines; // mark where it ends
    public float autoProgressDelay = 1.5f;
    public float typingSpeed = 0.05f;

    public DialogueChoice[] choices;

}

[System.Serializable]
public class DialogueChoice
{
    public int dialogueIndex; //Dialogue line where choice appear
    public string[] choices; // player response options
    public int[] nextDialogueIndexes; // where choice leads
}
