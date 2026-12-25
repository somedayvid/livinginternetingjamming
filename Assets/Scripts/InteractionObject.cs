using Unity.VisualScripting;
using UnityEngine;

[RequireComponent(typeof(PolygonCollider2D))]

public class InteractionObject : MonoBehaviour
{
    //[SerializeField] private string lookDialogue = "I am looking at this thing. I am placeholder text.";
    //[SerializeField] private string interactDialogue = "I can't do that.";
    [SerializeField] private EventFlag interactEvent = EventFlag.NONE;
    [SerializeField] private DialogueChain lookChain;
    [SerializeField] private DialogueChain interactChain;
    [SerializeField] private DialogueChain progressionChain;
    [SerializeField] private RealFlags flag;

    public void Look()
    {
        EventBus.do_DialogueChainTriggered(lookChain);
    }

    public void Interact()
    {
        if (progressionChain != null && EventFlagManager.Get().FlagCheck(flag))
        {
            Progression();
        }
        if (interactEvent != EventFlag.NONE)
        {
            EventBus.do_EventTriggered(interactEvent);
        }

        EventBus.do_DialogueChainTriggered(interactChain);
    }

    public void Progression()
    {
        interactChain = progressionChain;
    }
}
