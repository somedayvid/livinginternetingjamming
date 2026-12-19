using TMPro;
using UnityEngine;

[CreateAssetMenu(fileName = "CharacterDialogueSpecifics", menuName = "Scriptable Objects/CharacterDialogueSpecifics")]
public class CharacterDialogueSpecifics : ScriptableObject
{
    public Speaker characterIdentifier = Speaker.DEFAULT; 
    public float characterTime = 0.08f;
    public float dialogueEndHangTime = 1.2f;
    public TextMeshProUGUI textBox;
}
