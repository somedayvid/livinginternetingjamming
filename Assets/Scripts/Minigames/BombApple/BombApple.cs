using NUnit.Framework;
using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections.Generic;

public class BombApple : MonoBehaviour
{
    private SpriteRenderer currentPeeledPart;
    public GameObject progressBar;
    public GameObject loseScreen;
    public GameObject peeledPart;
    public Transform peeledParent;
    public Transform canvas;
    public Peeler peeler;

    private float direction = 1.0f;
    private float amtPerSecond;
    public float timeToPeel = 10.0f;

    public float maxWidth = 8.0f;

    private float totalPeeledLength = 0;
    public int applesPeeled = 0;
    private bool canPeel = true;

    private void Start()
    {
        amtPerSecond = maxWidth/timeToPeel;
        peeler.skullCollided.AddListener(CheckLose);
        peeler.peeledPartCollided.AddListener(EnteredPeeledPart);
        peeler.leftPeeledPart.AddListener(LeftPeeledpart);

        SideToSideSweeper peelerSweeper = peeler.GetComponent<SideToSideSweeper>();
        peelerSweeper.changedSides.AddListener(PeelerChangedSides);
        peelerSweeper.ManualSetSpeed(amtPerSecond);
    }

    void Update()
    {
        if (Mouse.current.leftButton.wasPressedThisFrame && canPeel)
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
                CheckWin();
            }
        }
    }

    private void CheckLose()
    {
        if(currentPeeledPart != null)
        {
            loseScreen.SetActive(true);
        }
    }

    private void EnteredPeeledPart()
    {
        canPeel = false;
        CheckWin();
    }

    private void LeftPeeledpart()
    {
        canPeel = true;
    }

    private void PeelerChangedSides()
    {
        direction *= -1;
        CheckWin();
    }

    private void CheckWin()
    {
        if(currentPeeledPart != null)
        { 
            totalPeeledLength += Mathf.Abs(currentPeeledPart.size.x);

            if (totalPeeledLength > maxWidth - maxWidth/20)
            {
                print("win!!!");
            }
            else print("Not quite yet...");
            currentPeeledPart = null;
        }
    }
}
