using UnityEngine;

public class InteractionObject : MonoBehaviour
{
    [SerializeField] private string dialogue = "I can't do that.";

    public void Look()
    {
        EventBus.do_UpdatePlayerDialogue("I am looking at this thing. I am placeholder text.");
    }
    public void Interact()
    {
        EventBus.do_UpdatePlayerDialogue(dialogue);
    }
}
