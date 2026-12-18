using UnityEngine;

[RequireComponent(typeof(PolygonCollider2D))]

public class InteractionObject : MonoBehaviour
{
    [SerializeField] private string lookDialogue = "I am looking at this thing. I am placeholder text.";
    [SerializeField] private string interactDialogue = "I can't do that.";
    [SerializeField] private EventFlag interactEvent = EventFlag.NONE;

    public void Look()
    {
        EventBus.do_UpdatePlayerDialogue(lookDialogue);
    }

    public void Interact()
    {
        EventBus.do_UpdatePlayerDialogue(interactDialogue);
        if(interactEvent != EventFlag.NONE)
        {
            EventBus.do_EventTriggered(interactEvent);
        }
    }
}
