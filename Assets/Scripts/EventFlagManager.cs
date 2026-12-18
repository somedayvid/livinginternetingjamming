using UnityEngine;

public enum EventFlag
{
    NONE,
    TO_HUB,
}
public class EventFlagManager : MonoBehaviour
{
    private void Awake()
    {
        EventBus.on_EventTriggered += ProcessEvent;
    }

    private void ProcessEvent(EventFlag flag)
    {
        switch (flag)
        {
            case EventFlag.NONE:
                break;
            case EventFlag.TO_HUB:
                EventBus.do_ReadySceneTransition(1);
                break;
        }
    }
}
