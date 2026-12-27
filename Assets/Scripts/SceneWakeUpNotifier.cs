using UnityEngine;

public class SceneWakeUpNotifier : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public bool doTransition = true;
    public RealFlags flag = RealFlags.NONE; 
    public DialogueChain onFirstDialogue;
    void Awake()
    {
        EventBus.do_NewSceneLoaded();
        if (EventFlagManager.Get().FlagCheck(flag))
        {
            EventBus.do_DialogueChainTriggered(onFirstDialogue);
            EventBus.do_PlayerReachedDestination();
        }
    }
}
