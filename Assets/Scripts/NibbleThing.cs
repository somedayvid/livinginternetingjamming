using UnityEngine;

public class NibbleThing : MonoBehaviour
{
    public GameObject nibble;

    void OnEnable()
    {
        EventBus.on_Activate_Nibble += NibbleOn;
    }

    private void NibbleOn()
    {
        nibble.SetActive(true);
    }

    void OnDisable()
    {
        EventBus.on_Activate_Nibble -= NibbleOn;
    }
}