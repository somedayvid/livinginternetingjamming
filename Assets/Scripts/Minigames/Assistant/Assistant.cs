using NUnit.Framework;
using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Collections;
using TMPro;
using UnityEngine.UI;

public class Assistant : MonoBehaviour
{ 
    public List<Sprite> weirdArticles;
    public List<Sprite> normalArticles;

    public Image[] articles;

    public Animator anim;

    private int[] correctChoiceIndex;

    public TextMeshProUGUI text;

    private bool makeChoice = false;

    public GameObject check;
    public GameObject x;

    private void Start()
    {        
        correctChoiceIndex = new int[2];
    }

    private IEnumerator PlayAnimIn()
    {
        anim.Play("AnimIn");
        SelectArticles();
        //float time = anim.GetCurrentAnimatorClipInfo(0)[0].clip.length;
        yield return new WaitForSeconds(1);
        makeChoice = true;
        //currentState = GameStates.Play;
    }

    private IEnumerator PlayAnimOut(string result)
    {
        //anim.Play(result);
        text.text = result;

        yield return new WaitForSeconds(1);

        text.text = string.Empty;

        anim.Play("AnimOut");

        yield return new WaitForSeconds(1);
        StartCoroutine("PlayAnimIn");
    }

    void Update()
    {
        if(!makeChoice) { return; }

        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            MakeChoice(0);
        }
        else if (Mouse.current.rightButton.wasPressedThisFrame)
        {
            MakeChoice(1);
        }
    }

    private void SelectArticles()
    {
        int index = Random.Range(0,2);
        correctChoiceIndex[index] = 1;

        SetImage(index, weirdArticles[Random.Range(0, weirdArticles.Count)]);
        SetImage(Mathf.Abs(index - 1), normalArticles[Random.Range(0, normalArticles.Count)]);
    }

    private void SetImage(int index, Sprite article)
    {
        articles[index].rectTransform.sizeDelta = new Vector2(600, article.rect.height * 1.5f);
        articles[index].rectTransform.anchoredPosition = new Vector2(0, (-article.rect.height * 1.5f)/2);
        articles[index].sprite = article;
    }

    private void MakeChoice(int choiceIndex)
    {
        makeChoice = false;
        string result = string.Empty;
        if(correctChoiceIndex[choiceIndex] == 1)
        {
            result = "Won";
            StartCoroutine("ShowCheck");
        }
        else
        {
            result = "Lost";
            x.SetActive(true);
            StartCoroutine("LeaveGame");
        }
        correctChoiceIndex = new int[2];
        StartCoroutine("PlayAnimOut", result);
    }

    private IEnumerator ShowCheck()
    {
        check.SetActive(true);
        yield return new WaitForSeconds(1.2f);
        check.SetActive(false);
    }

    private IEnumerator LeaveGame()
    {
        yield return new WaitForSeconds(1.5f);
        EventBus.do_EventTriggered(EventFlag.LOST_AT_GAME);
    }
    
    public GameObject instructionScreen;

    public void CancelGame()
    {
        EventBus.do_EventTriggered(EventFlag.LOST_AT_GAME);
    }

    public void StartGame()
    {
        instructionScreen.SetActive(false);
        StartCoroutine("PlayAnimIn");
    }
}