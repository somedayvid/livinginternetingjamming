using UnityEngine;

public class PlayerActionQueue : MonoBehaviour
{
    public PlayerDialogueController pdc;

    string newString;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        EventBus.on_PlayerReachedDestination += PerformAction;
        EventBus.on_UpdatePlayerDialogue += SetToDialogueAction;
    }

    private void SetToDialogueAction(string text)
    {
        newString = text;
    }

    private void PerformAction()
    {
        pdc.UpdateDialogue(newString);
    }
}
