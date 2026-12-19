using System.Collections;
using UnityEngine;
using System.Collections.Generic;
using System;

public class DialogueQueue : MonoBehaviour
{
    private List<StringSpeaker> spek;

    public void AddDialogueToQueue(DialogueChain dc)
    {
        for(int i = 0; i < dc.speakerDialogue.Count; i++)
        {
            spek.Add(new StringSpeaker(dc.speakerList[i], dc.speakerDialogue[i]));
        }
    }

    public StringSpeaker DequeueStringSpeaker()
    {
        try
        {
            StringSpeaker toReturn = spek[0];
            spek.RemoveAt(0);
            return toReturn;
        }
        catch(IndexOutOfRangeException e)
        {
            print("theres no more idiot!");
            throw new Exception();
        }
    }

    //private StringSpeaker Pop()
    //{
    //    StringSpeaker 
    //    return 
    //}
}
