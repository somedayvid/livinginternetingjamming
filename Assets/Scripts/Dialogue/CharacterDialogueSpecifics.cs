using TMPro;
using UnityEngine;

public class CharacterDialogueSpecifics : MonoBehaviour
{
    public Speaker characterIdentifier = Speaker.DEFAULT; 
    public float characterTime = 0.08f;
    public float hangTime = 1.2f;
    public TextMeshProUGUI textBox;
    public Animator anim;

    private void OnEnable()
    {
        SpeakerDictionary.RegisterCharacter(this);
        anim.Play("Idle");
    }

    private void OnDisable()
    {
        SpeakerDictionary.DeregisterCharacter(this);
    }
}
