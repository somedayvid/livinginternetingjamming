using UnityEngine;

[RequireComponent(typeof(PolygonCollider2D))]

public class InteractionObject : MonoBehaviour
{
    [SerializeField] private string lookDialogue = "I am looking at this thing. I am placeholder text.";

    [SerializeField] private string interactDialogue = "I can't do that.";

    public void Look()
    {
        EventBus.do_UpdatePlayerDialogue(lookDialogue);
    }
    public void Interact()
    {
        EventBus.do_UpdatePlayerDialogue(interactDialogue);
    }
}
