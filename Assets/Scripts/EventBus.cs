using UnityEngine;
using UnityEngine.Events;

public static class EventBus
{
    public static event UnityAction<string> on_UpdatePlayerDialogue;
    public static event UnityAction on_PlayerReachedDestination;
    public static event UnityAction<bool> on_GameWorldPortal;
    public static event UnityAction<EventFlag> on_EventTriggered;
    public static event UnityAction<int> on_ReadySceneTransition;
    public static event UnityAction on_TriggerSceneTransition;
    public static event UnityAction<DialogueChain> on_DialogueChainTriggered;

    public static void do_UpdatePlayerDialogue(string text)
    {
        on_UpdatePlayerDialogue.Invoke(text);
    }

    public static void do_DialogueChainTriggered(DialogueChain dc)
    {
        on_DialogueChainTriggered.Invoke(dc);
    }

    public static void do_PlayerReachedDestination()
    {
       // on_PlayerReachedDestination.Invoke();
    }

    public static void do_GameWorldPortal(bool enterExit)
    {
        on_GameWorldPortal.Invoke(enterExit);
    }

    public static void do_EventTriggered(EventFlag flag)
    {
        on_EventTriggered.Invoke(flag);
    }

    public static void do_ReadySceneTransition(int index)
    {
        on_ReadySceneTransition.Invoke(index);
    }

    public static void do_TriggerSceneTransition()
    {
        on_TriggerSceneTransition.Invoke();
    }


}
