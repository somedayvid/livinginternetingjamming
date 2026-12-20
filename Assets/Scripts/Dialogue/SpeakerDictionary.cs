using NUnit.Framework;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public static class SpeakerDictionary
{
    private static Dictionary<Speaker, CharacterDialogueSpecifics> speakerSpecificPairs = new Dictionary<Speaker, CharacterDialogueSpecifics>();

    public static void RegisterCharacter(CharacterDialogueSpecifics cds)
    {
        if (!speakerSpecificPairs.ContainsKey(cds.characterIdentifier))
        {
            speakerSpecificPairs.Add(cds.characterIdentifier, cds);
            Debug.Log(cds.characterIdentifier.ToString());
        }
    }

    //TODO have to deregister all potential speakers on scene transition and then reassign them at the start of the scene
    public static void DeregisterCharacter(CharacterDialogueSpecifics cds)
    {
        if (speakerSpecificPairs.ContainsKey(cds.characterIdentifier))
        {
            speakerSpecificPairs.Remove(cds.characterIdentifier);
        }
    }

    public static CharacterDialogueSpecifics GetSpeaker(Speaker speaker)
    {
        return speakerSpecificPairs[speaker];
    }
}
