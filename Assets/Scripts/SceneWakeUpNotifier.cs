using System.Collections.Generic;
using UnityEngine;

public class SceneWakeUpNotifier : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public bool doTransition = true;
    public RealFlags flag = RealFlags.NONE; 
    public DialogueChain onFirstDialogue;
    public List<EventFlag> flagToSpot;
    public List<Transform> spotToSpawn;
    public List<bool> facingLeft;
    public GameObject player;
    void Start()
    {
        if(doTransition){ EventBus.do_NewSceneLoaded(); }
        if(flag != RealFlags.NONE){
            if (!EventFlagManager.Get().FlagCheck(flag))
            {
                EventBus.do_DialogueChainTriggered(onFirstDialogue);
                EventBus.do_PlayerReachedDestination();
                EventFlagManager.Get().SetFlag(flag);
            }
        }

        EventFlag doorDirection = EventFlagManager.Get().doorDirectionEntered;
        for(int i = 0; i < flagToSpot.Count; i++)
        {
            if(flagToSpot[i] == doorDirection)
            {
                player.transform.position = spotToSpawn[i].position;
                if (!facingLeft[i])
                {
                    player.transform.GetChild(0).GetComponent<SpriteRenderer>().flipX = true;
                }
            }
        }
    }
}
