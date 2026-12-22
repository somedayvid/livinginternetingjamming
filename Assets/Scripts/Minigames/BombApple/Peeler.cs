using UnityEngine;
using UnityEngine.Events;

public class Peeler : MonoBehaviour
{
    [HideInInspector] public UnityEvent skullCollided;
    [HideInInspector] public UnityEvent peeledPartCollided;
    [HideInInspector] public UnityEvent leftPeeledPart;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Skull")
        {   
            skullCollided.Invoke();
        }

        if (collision.gameObject.tag == "Peeled")
        {
            print("HIT A PEEL");
            peeledPartCollided.Invoke();
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if(collision.gameObject.tag == "Peeled")
        {
            leftPeeledPart.Invoke();
        }
    }
}
