using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "NewDialogue", menuName = "Dialogue/Dialogue Sequence")]
public class DialogueSequence : ScriptableObject
{
    [SerializeField] public string sequenceName;

    [SerializeField] public string dialogueSpeakerName;
    [SerializeField] public Sprite portrait;

    // checking this will ignore the speakerName/portrait in DialogueLine
    [SerializeField] public bool usingSequenceSpeakerData;

    [SerializeField] public List<DialogueLine> lines;

}