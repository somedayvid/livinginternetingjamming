using NUnit.Framework;
using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Collections;
using TMPro;

public class Assistant : MonoBehaviour
{ 
    private enum GameStates
    {
        AnimIn,
        Play,
        AnimOut,
    }

    private GameStates currentState;

    public List<ArticleObject> possibleArticles;
    private ArticleObject addBackArticle;

    public SpriteRenderer article1;
    public SpriteRenderer article2;

    public Animator anim;

    private int[] choices;

    private int total;

    public TextMeshProUGUI text;

    private bool makeChoice = false;

    private void Start()
    {
        choices = new int[2];
        
        currentState = GameStates.AnimIn;
        currentState = GameStates.Play;

        StartCoroutine("PlayAnimIn");
        PlayAnimIn();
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
        total = 0;
        choices = new int[2];

        ArticleObject hold = possibleArticles[Random.Range(0, possibleArticles.Count)];
        article1.sprite = hold.sprite;

        choices[0] = hold.value;

        total += choices[0];

        possibleArticles.Remove(hold);
        addBackArticle = hold;

        ArticleObject hold2 = possibleArticles[Random.Range(0, possibleArticles.Count)];
        article2.sprite = hold2.sprite;

        choices[1] = hold2.value;
        
        total += choices[1];

        possibleArticles.Add(addBackArticle);
        addBackArticle = null;
    }

    private void MakeChoice(int choiceIndex)
    {
        makeChoice = false;
        string result = string.Empty;
        print(total + " " + choices[choiceIndex]);
        if(choices[choiceIndex] > total - choices[choiceIndex])
        {
            result = "Won";
        }
        else result = "Lost";
        print(result);
        StartCoroutine("PlayAnimOut", result);
    }
}
