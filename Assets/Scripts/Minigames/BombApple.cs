using UnityEngine;
using UnityEngine.InputSystem;

public class BombApple : MonoBehaviour
{
    public RectTransform progressBar;
    public RectTransform peeler;

    public GameObject peeledPart;

    private RectTransform currentPeeledPart = null;

    public float timeToPeel = 10.0f;
    public float maxWidth = 290.0f;
    private float amtPerSecond;

    public int direction = 1;

    public int applesPeeled = 0;

    private float skullPosition;

    private bool started = false;

    private void Start()
    {
        amtPerSecond = maxWidth/timeToPeel;
    }

    void Update()
    {
        if (!started) 
        {
            if (Mouse.current.leftButton.wasPressedThisFrame) { started = true;  }
            return; 
        }

        peeler.anchoredPosition += new Vector2(Time.deltaTime * amtPerSecond * direction, 0);

        if (Mouse.current.leftButton.isPressed)
        {
            if (currentPeeledPart == null)
            {
                currentPeeledPart = Instantiate(peeledPart).GetComponent<RectTransform>();
            }

            currentPeeledPart.sizeDelta += new Vector2(Time.deltaTime * amtPerSecond, 0);
        }

        if (Mouse.current.leftButton.wasReleasedThisFrame)
        {
            currentPeeledPart = null;
        }

        if(peeler.anchoredPosition.x > 140.0f || peeler.anchoredPosition.x < -140.0f)
        {
            direction *= -1;
            if (currentPeeledPart == null)
            {
                currentPeeledPart = Instantiate(peeledPart).GetComponent<RectTransform>();
                if(direction == -1)
                {
                    currentPeeledPart.pivot = new Vector2(0, 0.5f);
                }
            }
        }

        //if(progressBar.sizeDelta.x >= maxWidth)
        //{
        //    applesPeeled++;
        //    progressBar.sizeDelta = new Vector2(0, progressBar.sizeDelta.y);
        //}
    }
}
