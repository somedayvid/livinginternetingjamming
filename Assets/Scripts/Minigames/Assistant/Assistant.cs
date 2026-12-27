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
    public int correctCount = 0;

    private bool makeChoice = false;

    public GameObject check;
    public GameObject x;

    public RoboReceptSceneSCript rob;

    private void Start()
    {        
        correctChoiceIndex = new int[2];
    }

    private IEnumerator PlayAnimIn()
    {
        anim.Play("AnimIn");
        SelectArticles();
        yield return new WaitForSeconds(1);
        makeChoice = true;
    }

    private IEnumerator PlayAnimOut()
    {
        yield return new WaitForSeconds(1);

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
            StartCoroutine("ShowCheck");
            correctCount++;
            text.text = correctCount.ToString();
            if(correctCount == 10)
            {
                StartCoroutine("Win");
            }
        }
        else
        {
            x.SetActive(true);
            StartCoroutine("Lose");
        }
        correctChoiceIndex = new int[2];
        StartCoroutine("PlayAnimOut");
    }

    private IEnumerator ShowCheck()
    {
        check.SetActive(true);
        yield return new WaitForSeconds(1.2f);
        check.SetActive(false);
    }

    private IEnumerator Lose()
    {
        text.text = "LOOKS LIKE IT WASN'T SO EASY AFTER ALL";
        yield return new WaitForSeconds(1.5f);
        Reset();
    }

    private IEnumerator Win()
    {
        text.text = "BZZT BZZT, WH-WHAT?";
        yield return new WaitForSeconds(1.5f);
        rob.Reactivated();
        EventFlagManager.Get().SetFlag(RealFlags.BEAT_ARTICLE);
    }

    private void Reset()
    {
        correctCount = 0;
        makeChoice = false;
        instructionScreen.SetActive(true);
    }

    public GameObject instructionScreen;

    public void StartGame()
    {
        instructionScreen.SetActive(false);
        StartCoroutine("PlayAnimIn");
    }
}