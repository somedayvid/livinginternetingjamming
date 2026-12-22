using UnityEngine;

public class SkullSpawner : MonoBehaviour
{
    private float countDown;
    private bool waitingToSpawn = false;
    private bool canSpawn = true;

    public GameObject skull;
    public Transform skullParent;

    // Update is called once per frame
    void Update()
    {
        countDown -= Time.deltaTime;
        if (countDown <= 0)
        {
            waitingToSpawn = true;
        }

        if(waitingToSpawn && canSpawn)
        {
            Instantiate(skull, transform.position, Quaternion.identity, skullParent);
            waitingToSpawn = false;
            countDown = 2.0f;
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.tag == "Peeled")
        {
            canSpawn = false;
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if(collision.tag == "Peeled")
        {
            canSpawn = true;
        }
    }
}
