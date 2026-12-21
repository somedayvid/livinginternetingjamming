using UnityEngine;
using UnityEngine.InputSystem;

public class BombApple : MonoBehaviour
{
    public GameObject progressBar;
    public Peeler peeler;

    public GameObject peeledPart;
    public Transform canvas;

    private GameObject currentPeeledPart = null;

    public float timeToPeel = 10.0f;
    public float maxWidth = 8.0f;

    public GameObject loseScreen;

    [SerializeField] private float boundaryLimit;

    private float amtPerSecond;

    public int direction = 1;

    public int applesPeeled = 0;

    private float skullPosition;

    private bool started = false;

    private void Start()
    {
        amtPerSecond = maxWidth/timeToPeel;
        peeler.skullCollided.AddListener(Lose);
    }

    void Update()
    {
        if (!started)
        {
            if (Mouse.current.leftButton.wasPressedThisFrame) { started = true; }
            return;
        }

        Vector3 peelerPos = peeler.transform.position;
        peeler.transform.position = new Vector2(peelerPos.x + Time.deltaTime * amtPerSecond * direction, peelerPos.y);

        //turns the peeler around
        if (peeler.transform.position.x > boundaryLimit || peeler.transform.position.x < -boundaryLimit)
        {
            direction *= -1;
        }

        //if (Mouse.current.leftButton.isPressed)
        //{
        //    if (currentPeeledPart == null)
        //    {
        //        currentPeeledPart = Instantiate(peeledPart, canvas, false);
        //        currentPeeledPart.anchoredPosition = peeler.anchoredPosition;
        //        if (direction == -1)
        //        {
        //            currentPeeledPart.pivot = new Vector2(1.0f, 0.5f);
        //        }
        //        else { currentPeeledPart.pivot = new Vector2(0.0f, 0.5f); }
        //    }

        //    currentPeeledPart.sizeDelta += new Vector2(Time.deltaTime * amtPerSecond, 0);
        //}

        ////cancels if released   
        //if (Mouse.current.leftButton.wasReleasedThisFrame)
        //{
        //    currentPeeledPart = null;
        //}
    }

    private void Lose()
    {
        loseScreen.SetActive(true);   
    }
}
