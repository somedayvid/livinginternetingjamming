using UnityEngine;
using UnityEngine.Events;

public static class EventBus
{
    public static event UnityAction<string> on_UpdatePlayerDialogue;
    public static event UnityAction on_PlayerReachedDestination;
    public static event UnityAction<bool> on_GameWorldPortal;
    public static event UnityAction<EventFlag> on_EventTriggered;
    public static event UnityAction<int, EventFlag> on_ReadySceneTransition;
    public static event UnityAction on_TriggerSceneTransition;
    public static event UnityAction<DialogueChain> on_DialogueChainTriggered;
    public static event UnityAction<Vector3, InteractionObject, bool, bool> on_MoveToPosition;
    public static event UnityAction on_SwitchScenes;
    public static event UnityAction on_NewSceneLoaded;
    //public static event UnityAction<bool> on_

    /// <summary>
    /// Triggers a dialogue sequence 
    /// </summary>
    /// <param name="dc">The chain of dialogue to playthrough</param>
    public static void do_DialogueChainTriggered(DialogueChain dc)
    {
        on_DialogueChainTriggered?.Invoke(dc);
    }

    /// <summary>
    /// Moves the player to the clicked position. Also triggers interaction if
    /// an interaction is being clicked on
    /// </summary>
    public static void do_MoveToPosition(Vector3 seekPosition, InteractionObject interactionObj, bool isLook, bool doLock)
    {
        on_MoveToPosition?.Invoke(seekPosition, interactionObj, isLook, doLock);
    }

    /// <summary>
    /// When the player has clicked on an object or NPC with an interaction
    /// this is allowed to be invoked to activate the dialogue chain
    /// </summary>
    public static void do_PlayerReachedDestination()
    {
        on_PlayerReachedDestination?.Invoke();
    }

    public static void do_PlayerAnimation()
    {

    }

    public static void do_GameWorldPortal(bool enterExit)
    {
        on_GameWorldPortal?.Invoke(enterExit);
    }

    public static void do_EventTriggered(EventFlag flag)
    {
        on_EventTriggered?.Invoke(flag);
    }

    public static void do_ReadySceneTransition(int index, EventFlag ef)
    {
        on_ReadySceneTransition?.Invoke(index, ef);
    }

    public static void do_TriggerSceneTransition()
    {
        on_TriggerSceneTransition?.Invoke();
    }

    public static void do_SwitchScenes()
    {
        Debug.Log("DSD");
        on_SwitchScenes?.Invoke();
    }

    public static void do_NewSceneLoaded()
    {
        on_NewSceneLoaded?.Invoke();
    }

    public static event UnityAction<string, Animator> on_SpeakerAction;

    public static void do_SpeakerAction(string animName, Animator anim)
    {
        on_SpeakerAction?.Invoke(animName, anim);
    }

    public static event UnityAction<string, Animator> on_StopSpeakerAction;
    public static void do_StopSpeakerAction(string animName, Animator anim)
    {
        on_StopSpeakerAction?.Invoke(animName, anim);

    }

    public static event UnityAction on_InProgressActionCancelled;

    public static void do_InProgressActionCancelled()
    {
        on_InProgressActionCancelled.Invoke();
    }

    public static event UnityAction<string> on_PlayVideo;
    public static void do_PlayVideo(string video)
    {
        on_PlayVideo.Invoke(video);
    }

    public static event UnityAction on_CreepyAhhThing;
    public static void do_CreepyAhhThing()
    {
        on_CreepyAhhThing?.Invoke();
    }

    public static event UnityAction on_Activate_Nibble;
    public static void do_Activate_Nibble()
    {
        on_Activate_Nibble?.Invoke();
    }

    public static event UnityAction<bool> on_PlayerLock;
    public static void do_PlayerLock(bool ol)
    {
        on_PlayerLock?.Invoke(ol);
    }

    public static event UnityAction on_DialogueFinished;
    public static void do_DialogueFinished()
    {
        on_DialogueFinished?.Invoke();
    }

    public static event UnityAction on_StartSortingGame;
    public static void do_StartSortingGame()
    {
        on_StartSortingGame.Invoke();
    }

    public static event UnityAction on_StartArticleGame;
    public static void do_StartArticleGame()
    {
        on_StartArticleGame.Invoke();
    }

    public static event UnityAction on_StartApplesGame;
    public static void do_StartApplesGame()
    {
        on_StartApplesGame.Invoke();
    }
}
