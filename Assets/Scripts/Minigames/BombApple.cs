using UnityEngine;
using UnityEngine.InputSystem;

public class BombApple : MonoBehaviour
{
    public RectTransform progressBar;
    public float timeToPeel = 10.0f;
    public float maxWidth = 290.0f;
    private float amtPerSecond;

    public int applesPeeled = 0;

    private void Start()
    {
        amtPerSecond = maxWidth/timeToPeel;
    }

    // Update is called once per frame
    void Update()
    {
        if (Mouse.current.leftButton.isPressed)
        {
            progressBar.sizeDelta += new Vector2(Time.deltaTime * amtPerSecond, 0);
        }
        if(progressBar.sizeDelta.x >= maxWidth)
        {
            applesPeeled++;
            progressBar.sizeDelta = new Vector2(0, progressBar.sizeDelta.y);
        }
    }
}
