using UnityEngine;

public class InteractionObject : MonoBehaviour
{
    [SerializeField] private string interactDialogue = "I can't do that.";
    [SerializeField] private string lookDialogue = "I am looking at this thing. I am placeholder text.";

    public void Look()
    {
        EventBus.do_UpdatePlayerDialogue(lookDialogue);
    }
    public void Interact()
    {
        EventBus.do_UpdatePlayerDialogue(interactDialogue);
    }
}
