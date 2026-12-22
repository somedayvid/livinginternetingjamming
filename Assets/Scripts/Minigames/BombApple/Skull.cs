using UnityEngine;
using UnityEngine.Events;

public class Skull : MonoBehaviour
{
    private SpriteRenderer sr;
    private BoxCollider2D bc;
    private float maxLifeTime;
    private float countDown;

    private float spawnInTime = 0.5f;
    private float spawnCountUp;

    //if i want to pool it
    [HideInInspector] public UnityEvent TimedOut;

    private void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        bc = GetComponent<BoxCollider2D>();

        maxLifeTime = Random.Range(2.5f, 3.5f);
        countDown = maxLifeTime;

        spawnCountUp = 0.0f;
    }

    private void Update()
    {
        if(spawnCountUp <= spawnInTime)
        {
            spawnCountUp += Time.deltaTime;
            float scaleValue = spawnCountUp/spawnInTime;
            transform.localScale = new Vector3(scaleValue, scaleValue, scaleValue);
        }
        else
        {
            bc.enabled = true;
            countDown -= Time.deltaTime;
            sr.color  = new Color(255, 255, 255, countDown/(maxLifeTime/2));
            if (countDown <= 0)
            {
                Destroy(gameObject);
            } 
        }
    }
}
