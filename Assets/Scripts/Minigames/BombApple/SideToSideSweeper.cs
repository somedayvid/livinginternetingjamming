using UnityEngine;
using UnityEngine.Events;

public class SideToSideSweeper : MonoBehaviour
{
    [SerializeField] private float boundaryLimit = 4.0f;
    [SerializeField] private float amtPerSecond = 10.0f;
    private float direction = 1.0f;

    [HideInInspector] public UnityEvent changedSides;

    public void ManualSetSpeed(float speed)
    {
        amtPerSecond = speed;
    }

    // Update is called once per frame
    void Update()
    {
        transform.position = new Vector2(transform.position.x + Time.deltaTime * amtPerSecond * direction, transform.position.y);

        if (transform.position.x > boundaryLimit || transform.position.x < -boundaryLimit)
        {
            direction *= -1;
            transform.position = new Vector3((boundaryLimit * -direction) - direction * 0.001f, transform.position.y);
            transform.rotation = Quaternion.Euler(0, 180 * (-direction + 1)/2, 0);
            changedSides?.Invoke();
        }
    }
}
