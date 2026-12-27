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
    BOSS,
    FAT_CAT,
    BUFF_CAT,
    CREEPY_CAT,
    TALL_CAT,
    ZOOTED_CAT,
    ROBO_RECEPTIONIST,
    HOST,
    CORRUPTED_BOSS,
}

public class DialogueManager : MonoBehaviour
{
    private List<Dictionary<Speaker, DialogueController>> speakerDialoguePairsList;

    public event UnityAction currentDialogueFinished;

    private List<DialogueQueue> dqs;

    private StringSpeaker sp = null;
    private StringSpeaker previousSp = null;

    //TODO maybe theres a callback here
    private void OnEnable()
    {
        EventBus.on_DialogueChainTriggered += CreateQueue;
        EventBus.on_PlayerReachedDestination += NextLine;
        EventBus.on_InProgressActionCancelled += Cancel;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        dqs = new List<DialogueQueue>();
        speakerDialoguePairsList = new List<Dictionary<Speaker, DialogueController>>();
    }

    private void CreateQueue(DialogueChain dc)
    {
        DialogueQueue dq = transform.AddComponent<DialogueQueue>();
        dqs.Add(dq.Init(dc));

        speakerDialoguePairsList.Add(new Dictionary<Speaker, DialogueController>());
    }

    private void LineEnded()
    {
        //AudioManager.Get().StopTalk();
        sp = null;
        NextLine();
    }

    private void Cancel()
    {
        EndDialogue();
    }

    private void NextLine()
    {
        if (dqs.Count > 1)
        {
            EndDialogue();
        }

        foreach (Speaker speaker in speakerDialoguePairsList[0].Keys)
        {
            speakerDialoguePairsList[0][speaker].Reset();
        }

        sp = null;

        if (IsChainFinished(sp = dqs[0].DequeueStringSpeaker())) 
        {
            StartCoroutine("EndDialogue", 2.5f);
            if (previousSp != null)
            {
                EventBus.do_SpeakerAction("Idle", SpeakerDictionary.GetSpeaker(previousSp.SpeakerChar).anim);
            }
            previousSp = null;
            return;
        }

        if(sp?.SpeakerChar != previousSp?.SpeakerChar)
        {
            if(sp.SpeakerChar == Speaker.BOSS && (sp.Line == "DON'T CALL ME BALD!! YOU'RE NOT THE BOSS OF MY SCALP!!" || sp.Line == "CLOSE YOUR DAMN EYES!"))
            {
                EventBus.do_SpeakerAction("Yell", SpeakerDictionary.GetSpeaker(sp.SpeakerChar).anim);
            }
            else
            {
                if(previousSp != null){ print(previousSp.SpeakerChar + " " + sp.SpeakerChar); EventBus.do_SpeakerAction("Idle", SpeakerDictionary.GetSpeaker(previousSp.SpeakerChar).anim); }
                EventBus.do_SpeakerAction("Talk", SpeakerDictionary.GetSpeaker(sp.SpeakerChar).anim);
            }
        }

        if (!speakerDialoguePairsList[0].ContainsKey(sp.SpeakerChar))
        {
            DialogueController c = transform.AddComponent<DialogueController>();
            c.Init(SpeakerDictionary.GetSpeaker(sp.SpeakerChar));

            speakerDialoguePairsList[0].Add(sp.SpeakerChar, c);
            c.LineComplete += LineEnded;
        }

        //AudioManager.Get().PlayTalk();
        previousSp = sp;
        speakerDialoguePairsList[0][sp.SpeakerChar].UpdateLine(sp.Line);
    }

    private bool IsChainFinished(StringSpeaker speaker)
    {
        if (speaker == null) return true;
        else return false;
    }

    private IEnumerator WaitToEndDialogue(float hangTime)
    {        
        yield return new WaitForSeconds(hangTime);
        EndDialogue();
    }

    private void EndDialogue()
    {
        foreach (Speaker speaker in speakerDialoguePairsList[0].Keys)
        {
            Destroy(speakerDialoguePairsList[0][speaker]);
        }
        speakerDialoguePairsList.RemoveAt(0);
        Destroy(dqs[0]);
        dqs.RemoveAt(0);
        EventBus.do_PlayerLock(false);
        StartCoroutine("DialogueDoneTrigger");
    }

    private IEnumerator DialogueDoneTrigger()
    {
        yield return new WaitForSeconds(0.35f);
        EventBus.do_DialogueFinished();
    }

    private void OnDisable()
    {
        EventBus.on_DialogueChainTriggered -= CreateQueue;
        EventBus.on_PlayerReachedDestination -= NextLine;
        EventBus.on_InProgressActionCancelled -= Cancel;
    }
}
