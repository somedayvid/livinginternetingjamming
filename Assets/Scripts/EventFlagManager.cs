using System;
using UnityEngine;

public enum EventFlag
{
    NONE,
    OPEN_CURTAINS,
    TO_COMPUTER,
    TO_HUB,
    TO_ROOM_FROM_RECEPTION,
    TO_BATHROOM_FROM_RECEPTION,
    TO_RECEPTION_FROM_BATHROOM,
    TO_RECEPTION_FROM_CAT,
    TO_CAT_FROM_RECEPTION,
    TO_BOSS_FROM_HORSE,
    TO_HORSE_FROM_BOSS,
    TO_HORSE_FROM_CAT,
    TO_CAT_FROM_HORSE,
    KNOCK_KNOCK,

}
public class EventFlagManager : MonoBehaviour
{
    private EventFlag current = EventFlag.NONE;

    private bool computerCanTeleport = false;

    private void OnEnable()
    {
        EventBus.on_EventTriggered += AssignCurrentFlag;
        EventBus.on_PlayerReachedDestination += ProcessEvent;
    }

    private void AssignCurrentFlag(EventFlag flag)
    {
        current = flag;
    }

    private void ProcessEvent()
    {
        switch (current)
        {
            case EventFlag.KNOCK_KNOCK:
                //i guess play audio omg i need to get the audio manager up fuckkkk
                break;
            case EventFlag.NONE:
                break;
            case EventFlag.TO_COMPUTER:
                if (computerCanTeleport)
                {

                    EventBus.do_ReadySceneTransition(1, current);
                }
                break;
            case EventFlag.TO_HUB:
                EventBus.do_ReadySceneTransition(1, current);
                break;
            case EventFlag.OPEN_CURTAINS:
                EventBus.do_PlayCurtainVideo();
                computerCanTeleport = true;
                break;
            case EventFlag.TO_ROOM_FROM_RECEPTION:
                EventBus.do_ReadySceneTransition(0, current);
                break;
            case EventFlag.TO_CAT_FROM_RECEPTION:
                EventBus.do_ReadySceneTransition(2, current);
                break;
            case EventFlag.TO_BATHROOM_FROM_RECEPTION:
                EventBus.do_ReadySceneTransition(3, current);
                break;
            case EventFlag.TO_RECEPTION_FROM_BATHROOM:
                EventBus.do_ReadySceneTransition(1, current);
                break;
            case EventFlag.TO_BOSS_FROM_HORSE:
                EventBus.do_ReadySceneTransition(5, current);
                break;
            case EventFlag.TO_HORSE_FROM_BOSS:
                EventBus.do_ReadySceneTransition(4, current);
                break;
            case EventFlag.TO_HORSE_FROM_CAT:
                EventBus.do_ReadySceneTransition(4, current);
                break;
            case EventFlag.TO_CAT_FROM_HORSE:
                EventBus.do_ReadySceneTransition(2, current);
                break;
            case EventFlag.TO_RECEPTION_FROM_CAT:
                EventBus.do_ReadySceneTransition(1, current);
                break;
        }

        current = EventFlag.NONE;
    }

    private void OnDisable()
    {
        EventBus.on_EventTriggered -= AssignCurrentFlag;
        EventBus.on_PlayerReachedDestination -= ProcessEvent;
    }
}
