
using System;
using UnityEngine;

[Serializable]
public class DialogueLine
{
    public string speakerName;
    public Sprite portrait;

    [TextArea]
    public string line;
    public AudioClip audioClip;
    public float delayBeforeNextLine;

}
