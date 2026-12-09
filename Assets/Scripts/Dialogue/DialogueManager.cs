using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class DialogueManager : MonoBehaviour
{
    [SerializeField] private TypewriterEffect dialogueText;
    [SerializeField] private TextMeshProUGUI speakerNameText;

    [SerializeField] private List<DialogueSequence> sequences;

    private DialogueSequence selectedSequence;
    private AudioSource audioSource;
    private bool skipWait = false;
    private bool isWaitingBetweenText = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        audioSource = GetComponent<AudioSource>();

        //RunDialogueBySequenceName("Test");
    }

    // Update is called once per frame
    void Update()
    {
        if (Mouse.current.leftButton.wasPressedThisFrame || Keyboard.current.spaceKey.wasPressedThisFrame
            || Keyboard.current.enterKey.wasPressedThisFrame)
        {
            if (dialogueText.IsTyping)
            {
                dialogueText.SkipToEnd();
            }
            else if (isWaitingBetweenText)
            {
                skipWait = true;
            }
        }
    }
    public bool RunDialogueBySequenceName(string sequenceName)
    {
        selectedSequence = null;

        selectedSequence = sequences.Find(seq => seq.sequenceName == sequenceName);
        if (selectedSequence == null)
            return false;

        StartCoroutine(RunSequence(selectedSequence));

        return true;
    }

    private IEnumerator RunSequence(DialogueSequence seq)
    {
        bool usingSeqData = seq.usingSequenceSpeakerData;
        if (usingSeqData)
            speakerNameText.text = seq.dialogueSpeakerName;

        for (int i = 0; i < seq.lines.Count; i++)
        {
            DialogueLine currentLine = seq.lines[i];

            // set up spaeker name
            if (!usingSeqData)
                speakerNameText.text = currentLine.speakerName;

            dialogueText.ShowText(currentLine.line);

            if (currentLine.audioClip != null)
                audioSource.PlayOneShot(currentLine.audioClip);

            while (dialogueText.IsTyping)
                yield return null;

            yield return StartCoroutine(WaitBetweenText(currentLine.delayBeforeNextLine));
            
        }
    }

    private IEnumerator WaitBetweenText(float duration)
    {
        if (duration <= 0)
            duration = 1f; //default

        isWaitingBetweenText = true;
        skipWait = false;

        float timer = 0f;

        while (timer < duration && !skipWait)
        {
            timer += Time.deltaTime;
            yield return null;
        }

        isWaitingBetweenText = false;
        skipWait = false;
    }

}
