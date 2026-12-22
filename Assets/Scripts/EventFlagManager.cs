using System;
using UnityEngine;

public enum EventFlag
{
    NONE,
    TO_HUB,
    TO_BATHROOM_FROM_RECEPTION,
    TO_RECEPTION_FROM_BATHROOM,
    TO_CAT_FROM_RECEPTION,
}
public class EventFlagManager : MonoBehaviour
{
    private EventFlag current = EventFlag.NONE;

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
            case EventFlag.NONE:
                break;
            case EventFlag.TO_HUB:
                EventBus.do_ReadySceneTransition(1, current);
                break;
            case EventFlag.TO_CAT_FROM_RECEPTION:
                EventBus.do_ReadySceneTransition(2, current);
                break;
            case EventFlag.TO_BATHROOM_FROM_RECEPTION:
                EventBus.do_ReadySceneTransition(3, current);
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
