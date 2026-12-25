using UnityEngine;

public class ComputerController : MonoBehaviour
{
    public void LoadScene(int index)
    {
        switch (index)
        {
            case 0:
                EventBus.do_EventTriggered(EventFlag.TO_RECEPTION_FROM_BATHROOM);
                break;
            case 1:
                EventBus.do_EventTriggered(EventFlag.PLAY_PEEL);
                break;
            case 2:
                EventBus.do_EventTriggered(EventFlag.PLAY_SORT);
                break;
            case 3:
                EventBus.do_EventTriggered(EventFlag.PLAY_ARTICLE);
                break;
        }
    }
}
