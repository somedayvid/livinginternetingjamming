using System.Collections;
using UnityEngine;
using System.Collections.Generic;
using System;

public class DialogueQueue : MonoBehaviour
{
    private List<StringSpeaker> spek;

    public DialogueQueue Init(DialogueChain dc)
    {
        spek = new List<StringSpeaker>();
        for (int i = 0; i < dc.speakerDialogue.Count; i++)
        {
            spek.Add(new StringSpeaker(dc.speakerList[i], dc.speakerDialogue[i]));
        }
        return this;
    }

    public StringSpeaker DequeueStringSpeaker()
    {
        if (spek.Count > 0)
        {
            StringSpeaker toReturn = spek[0];
            spek.RemoveAt(0);
            return toReturn;
        }
        else return null;
    }
}
