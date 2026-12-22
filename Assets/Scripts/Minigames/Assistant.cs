using NUnit.Framework;
using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections.Generic;

public class Assistant : MonoBehaviour
{ 
    private enum GameStates
    {
        AnimIn,
        Play,
        AnimOut,
    }

    public List<ArticleObject> possibleArticles;

    private int total;

    void Update()
    {

    }

    private void SelectArticles()
    {
        ArticleObject hold = possibleArticles[Random.Range(0, possibleArticles.Count)];
        total += hold.value;

    }
}
