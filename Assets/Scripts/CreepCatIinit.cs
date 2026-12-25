using UnityEngine;

public class CreepCatIinit : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (EventFlagManager.Get().FlagCheck(RealFlags.DONT_SPAWN_CREEPY_CAT))
        {
            gameObject.SetActive(false);
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
