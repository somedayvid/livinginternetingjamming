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
    private SpeakerDictionary sd;
    private Dictionary<Speaker, DialogueController> speakerDialoguePairs;

    public event UnityAction currentDialogueFinished;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        dq = GetComponent<DialogueQueue>();

        EventBus.on_DialogueChainTriggered += CreateQueue;
    }

    private void CreateQueue(DialogueChain dc)
    {
        dq.AddDialogueToQueue(dc);
        NextLine();
    }

    private void NextLine()
    {
        StringSpeaker sp = dq.DequeueStringSpeaker();

        if (speakerDialoguePairs.ContainsKey(sp.SpeakerChar))
        {
            speakerDialoguePairs[sp.SpeakerChar].UpdateLine(sp.Line);
        }
        else 
        {
            DialogueController c = new DialogueController(sd.GetSpeaker(sp.SpeakerChar));
            c.LineComplete += NextLine;
        }
    }
}
