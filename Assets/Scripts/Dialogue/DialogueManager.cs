using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Events;
using System.Collections;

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
    private void OnEnable()
    {
        EventBus.on_DialogueChainTriggered += CreateQueue;
        EventBus.on_PlayerReachedDestination += NextLine;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        dq = GetComponent<DialogueQueue>();

        speakerDialoguePairs = new Dictionary<Speaker, DialogueController>();
    }

    private void CreateQueue(DialogueChain dc)
    {
        dq.AddDialogueToQueue(dc);
    }

    private void NextLine()
    {
        foreach(Speaker speaker in speakerDialoguePairs.Keys)
        {
            speakerDialoguePairs[speaker].Reset();
        }

        StringSpeaker sp = null;

        if (IsChainFinished(sp = dq.DequeueStringSpeaker())) 
        {
            StartCoroutine("EndDialogue");
            return;
        }

        if (!speakerDialoguePairs.ContainsKey(sp.SpeakerChar))
        {
            DialogueController c = transform.AddComponent<DialogueController>();
            c.Init(SpeakerDictionary.GetSpeaker(sp.SpeakerChar));

            speakerDialoguePairs.Add(sp.SpeakerChar, c);
            c.LineComplete += NextLine;
        }
        speakerDialoguePairs[sp.SpeakerChar].UpdateLine(sp.Line);
    }

    private bool IsChainFinished(StringSpeaker speaker)
    {
        if (speaker == null) return true;
        else return false;
    }

    private IEnumerator EndDialogue()
    {        
        yield return new WaitForSeconds(2.5f);
        foreach (Speaker speaker in speakerDialoguePairs.Keys)
        {
            speakerDialoguePairs[speaker].Reset();
        }
        speakerDialoguePairs = new Dictionary<Speaker, DialogueController>();
    }

    private void OnDisable()
    {
        EventBus.on_DialogueChainTriggered -= CreateQueue;
        EventBus.on_PlayerReachedDestination -= NextLine;
    }
}
