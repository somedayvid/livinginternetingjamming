using NUnit.Framework;
using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "DialogueChain", menuName = "Scriptable Objects/DialogueChain")]
public class DialogueChain : ScriptableObject
{
    // public 
    //try doing soemthing custom in the inspector here coudl be cool
    public List<Speaker> speakerList;
    public List<string> speakerDialogue;
}
