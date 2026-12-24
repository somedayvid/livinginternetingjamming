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
    [SerializeField] private EventFlag flag;

    public void Look()
    {
        EventBus.do_DialogueChainTriggered(lookChain);
    }

    public void Interact()
    {
        EventBus.do_DialogueChainTriggered(interactChain);
        if(interactEvent != EventFlag.NONE)
        {
            EventBus.do_EventTriggered(interactEvent);
        }
        // if(progressionChain != null && check){
        //     Progression();
        // }
    }

    public void Progression()
    {
        interactChain = progressionChain;
    }
}
