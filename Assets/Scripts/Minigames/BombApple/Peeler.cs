using UnityEngine;
using UnityEngine.Events;

public class Peeler : MonoBehaviour
{
    public UnityEvent skullCollided;

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if(collision.gameObject.name == "Skull")
        {
            skullCollided.Invoke();
        }
    }
}
