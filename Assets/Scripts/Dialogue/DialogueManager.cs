using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Events;

public enum Speaker
{
    DEFAULT,
    PLAYER,
    RECEPTIONIST,
}

public class DialogueManager : MonoBehaviour
{
    private DialogueQueue dq;
    private Dictionary<Speaker, DialogueController> speakerDialoguePairs;

    public event UnityAction currentDialogueFinished;
    //TODO maybe theres a callback here

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        dq = GetComponent<DialogueQueue>();

        EventBus.on_DialogueChainTriggered += CreateQueue;
        speakerDialoguePairs = new Dictionary<Speaker, DialogueController>();
    }

    private void CreateQueue(DialogueChain dc)
    {
        dq.AddDialogueToQueue(dc);
        NextLine();
    }

    private void NextLine()
    {
        StringSpeaker sp = null;
        if (IsChainFinished(sp = dq.DequeueStringSpeaker())) { EndDialogue(); return; }

        if (!speakerDialoguePairs.ContainsKey(sp.SpeakerChar))
        {
            DialogueController c = transform.AddComponent<DialogueController>();
            c.Init(SpeakerDictionary.GetSpeaker(sp.SpeakerChar));

            speakerDialoguePairs.Add(sp.SpeakerChar, c);
            c.LineComplete += NextLine;
        }
        print(speakerDialoguePairs[sp.SpeakerChar]);
        speakerDialoguePairs[sp.SpeakerChar].UpdateLine(sp.Line);
    }

    private bool IsChainFinished(StringSpeaker speaker)
    {
        if (speaker == null) return true;
        else return false;
    }

    private void EndDialogue()
    {
        print("I ended");
        speakerDialoguePairs = new Dictionary<Speaker, DialogueController>();
    }
}
