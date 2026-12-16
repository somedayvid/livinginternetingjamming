using UnityEngine;
using TMPro;
using System;
using System.Collections;

public class PlayerDialogueController : MonoBehaviour
{
    [SerializeField] private TextMeshPro dialogue;
    [SerializeField] private float characterTime = 0.08f;
    void Start()
    {
        // EventBus.on_UpdatePlayerDialogue += UpdateDialogue;
    }

    public void UpdateDialogue(string text)
    {
        dialogue.text = text;
        dialogue.maxVisibleCharacters = 0;
        StartCoroutine("PrintLetter");
    }

    private IEnumerator PrintLetter()
    {
        yield return new WaitForSeconds(characterTime);
        dialogue.maxVisibleCharacters++;
        if(dialogue.maxVisibleCharacters < dialogue.text.Length)
        {
            StartCoroutine("PrintLetter");
        }
    }
}
