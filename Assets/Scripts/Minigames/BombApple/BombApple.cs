using System.Threading.Tasks.Dataflow;
using UnityEngine;
using UnityEngine.InputSystem;

public class BombApple : MonoBehaviour
{
    public GameObject progressBar;
    public Peeler peeler;
    public GameObject peeledPart;
    public Transform peeledParent;
    public Transform canvas;
    private SpriteRenderer currentPeeledPart = null;
    
    private float totalPeeledLength = 0;

    public float timeToPeel = 10.0f;
    public float maxWidth = 8.0f;

    public GameObject loseScreen;

    [SerializeField] private float boundaryLimit;

    private float amtPerSecond;

    private int direction = 1;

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

        Vector3 peelerPos = currentPeeledPart.transform.position;
        peelerPos.transform.position = new Vector2(peelerPos.x + Time.deltaTime * amtPerSecond * direction, 0);

        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            GameObject newpp = Instantiate(peeledPart, peeledParent, false);
            newpp.transform.position = peeler.transform.position;
            currentPeeledPart = newpp.GetComponent<SpriteRenderer>();
        }

        if(currentPeeledPart != null)
        {
            currentPeeledPart.size += new Vector2(Time.deltaTime * amtPerSecond * direction, 0);

            if (Mouse.current.leftButton.wasReleasedThisFrame)
            {
                CheckWin(currentPeeledPart.size.x);
                currentPeeledPart = null;
            }
        }

        //turns the peeler around
        if (peeler.transform.position.x > boundaryLimit || peeler.transform.position.x < -boundaryLimit)
        {
            direction *= -1;
            CheckWin(currentPeeledPart.size.x);
            currentPeeledPart = null;
        }
    }

    private void Lose()
    {
        loseScreen.SetActive(true);   
    }

    private void CheckWin(float addedLength)
    {
        if(totalPeeledLength += addedLength > maxWidth - 0.25f)
        {
            print("win!!!");
        }
        else print("Not quite yet...");
    }
}
