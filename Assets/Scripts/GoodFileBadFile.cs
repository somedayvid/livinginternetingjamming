using TMPro;
using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.InputSystem;

public class GoodFileBadFile : MonoBehaviour
{
    private float time = 30.0f;
    public Animator anim;
    public TextMeshProUGUI text;
    public TextMeshProUGUI pointsText;
    private bool waitingForPlayer;
    private int correctChoiceIndex;
    private int points;
    private bool ended;
    public Transform fileObj;

    public GameObject correct;
    public GameObject incorrect;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        ended = false;
        SendMail();
    }

    // Update is called once per frame
    void Update()
    {
        if(!ended && time <= 0)
        {
            StartCoroutine("EndGame");   
        }

        if(time <= 0)
        {
            return;
        }

        time -= Time.deltaTime;
        if(time < 10.0f)
        {
            text.color = Color.red;
        }

        text.text = "Time Left: " + ((int)time).ToString();

        if (waitingForPlayer)
        {
            if (Mouse.current.leftButton.wasPressedThisFrame)
            {
                StartCoroutine("EvaluateSort", 0);
            }
            else if (Mouse.current.rightButton.wasPressedThisFrame)
            {
                StartCoroutine("EvaluateSort", 1);
            }
        }
    }

    private void SendMail()
    {
        correctChoiceIndex = Random.Range(0, 2);

        fileObj.GetChild(correctChoiceIndex).gameObject.SetActive(true);

        anim.Play("MailIn");
        waitingForPlayer = true;
    }

    private IEnumerator EvaluateSort(int choiceIndex)
    {
        if (choiceIndex == 0)
        {
            anim.Play("ToGood");
        }
        else{ anim.Play("ToBad"); }

        if(correctChoiceIndex == choiceIndex)
        {
            points++;
            correct.SetActive(true);
        }
        else
        {
            points--;
            incorrect.SetActive(true);
        }
        
        pointsText.text = "Files Sorted: " + points.ToString();

        yield return new WaitForSeconds(0.2f);

        correct.SetActive(false);
        incorrect.SetActive(false);

        fileObj.GetChild(correctChoiceIndex).gameObject.SetActive(false);

        if(!ended)
        {
            SendMail();
        }
    }

    private IEnumerator EndGame()
    {
        text.text = "You correctly sorted " + points.ToString() + " files!";
        yield return new WaitForSeconds(2.0f);
        EventBus.do_EventTriggered(EventFlag.LOST_AT_GAME);
    }

    public void StartGame()
    {
        SendMail();
    }


}
