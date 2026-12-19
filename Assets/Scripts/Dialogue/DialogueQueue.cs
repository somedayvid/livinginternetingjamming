using System.Collections;
using UnityEngine;
using System.Collections.Generic;
using System;

public class DialogueQueue : MonoBehaviour
{
    private List<StringSpeaker> spek;

    public void AddDialogueToQueue(DialogueChain dc)
    {
        spek = new List<StringSpeaker>();
        for(int i = 0; i < dc.speakerDialogue.Count; i++)
        {
            print(dc.speakerDialogue[i]);
            spek.Add(new StringSpeaker(dc.speakerList[i], dc.speakerDialogue[i]));
        }
    }

    public StringSpeaker DequeueStringSpeaker()
    {
        try
        {
            StringSpeaker toReturn = spek[0];
            spek.RemoveAt(0);
            print(toReturn);
            return toReturn;
        }
        catch(ArgumentOutOfRangeException e)
        {
            print("theres no more idiot!");
            return null;
        }
    }

    //private StringSpeaker Pop()
    //{
    //    StringSpeaker 
    //    return 
    //}
}
