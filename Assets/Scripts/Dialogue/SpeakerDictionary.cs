using NUnit.Framework;
using UnityEngine;
using System.Collections.Generic;

public class SpeakerDictionary : MonoBehaviour
{
    public List<CharacterDialogueSpecifics> specificsList;

    private Dictionary<Speaker, CharacterDialogueSpecifics> speakerSpecificPairs;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        speakerSpecificPairs = new Dictionary<Speaker, CharacterDialogueSpecifics>();

        foreach(CharacterDialogueSpecifics cds in specificsList)
        {
            speakerSpecificPairs.Add(cds.characterIdentifier, cds);
        }
    }

    public CharacterDialogueSpecifics GetSpeaker(Speaker speaker)
    {
        return speakerSpecificPairs[speaker];
    }
}
