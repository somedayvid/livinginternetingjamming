using UnityEngine;

[RequireComponent(typeof(PolygonCollider2D))]

public class InteractionObject : MonoBehaviour
{
    //[SerializeField] private string lookDialogue = "I am looking at this thing. I am placeholder text.";
    //[SerializeField] private string interactDialogue = "I can't do that.";
    [SerializeField] private EventFlag interactEvent = EventFlag.NONE;
    [SerializeField] private DialogueChain lookChain;
    [SerializeField] private DialogueChain interactChain;
    [SerializeField] private DialogueChain default_interactChain;
    [SerializeField] private DialogueChain default_lookChain;

    public void Look()
    {
        if(lookChain == null)
        {
            lookChain = default_lookChain;
        }
        EventBus.do_DialogueChainTriggered(lookChain);
    }

    public void Interact()
    {
        if(interactChain == null)
        {
            interactChain = default_interactChain;
        }

        EventBus.do_DialogueChainTriggered(interactChain);
        if(interactEvent != EventFlag.NONE)
        {
            EventBus.do_EventTriggered(interactEvent);
        }
    }
}
