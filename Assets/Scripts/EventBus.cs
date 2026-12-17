using UnityEngine;
using UnityEngine.Events;

public static class EventBus
{
    public static event UnityAction<string> on_UpdatePlayerDialogue;
    public static event UnityAction on_PlayerReachedDestination;
    public static event UnityAction<bool> on_GameWorldPortal;

    public static void do_UpdatePlayerDialogue(string text)
    {
        on_UpdatePlayerDialogue.Invoke(text);
    }

    public static void do_PlayerReachedDestination()
    {
        on_PlayerReachedDestination.Invoke();
    }

    public static void do_GameWorldPortal(bool enterExit)
    {
        on_GameWorldPortal.Invoke(enterExit);
    }
}
