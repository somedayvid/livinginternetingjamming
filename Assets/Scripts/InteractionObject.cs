using Unity.VisualScripting;
using UnityEngine;
using System.Collections.Generic;

[RequireComponent(typeof(PolygonCollider2D))]

public class InteractionObject : MonoBehaviour
{
    //[SerializeField] private string lookDialogue = "I am looking at this thing. I am placeholder text.";
    //[SerializeField] private string interactDialogue = "I can't do that.";
    [SerializeField] private EventFlag interactEvent = EventFlag.NONE;
    [SerializeField] private DialogueChain lookChain;
    [SerializeField] private DialogueChain interactChain;
    [SerializeField] private DialogueChain progressionChain;
    [SerializeField] private List<DialogueChain> interactionsChain;
    [SerializeField] private List<RealFlags> flagsChain;
    [SerializeField] private List<EventFlag> interactionEventChains;
    [SerializeField] private RealFlags flag;
    [System.NonSerialized] private int progressionIndex = 0;

    public void Look()
    {
        EventBus.do_DialogueChainTriggered(lookChain);
    }

    public void Interact()
    {
        if(interactionsChain.Count == 0)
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
        else { Interaction(); }
    }

    private void Interaction()
    {
        //final piece of dialogue is repeated
        if(progressionIndex == interactionsChain.Count)
        {
            progressionIndex--;
        }

        if(progressionIndex >= interactionsChain.Count)
        {
            progressionIndex = interactionsChain.Count;
        }
        if(interactionEventChains[progressionIndex] != EventFlag.NONE && EventFlagManager.Get().FlagCheck(flagsChain[progressionIndex]))
        {
            EventBus.do_EventTriggered(interactionEventChains[progressionIndex]);
        }
        EventBus.do_DialogueChainTriggered(interactionsChain[progressionIndex]);
        progressionIndex++;
    }

    public void Progression()
    {
        interactChain = progressionChain;
    }
}
