using UnityEngine;
using TMPro;
using System;
using System.Collections;
using UnityEngine.Events;

public class DialogueController : MonoBehaviour
{
    private TextMeshProUGUI dialogueBox;
    private float characterTime;
    private float hangTime;
    private TextMeshProUGUI textBox;

    private string currentLine;
    private int charIndex;

    public event UnityAction LineComplete;

    public DialogueController(TextMeshProUGUI dialogueBox, float characterTime = 0.08f, float hangTime = 1.2f)
    {
        this.dialogueBox = dialogueBox;
        this.characterTime = characterTime;
        this.hangTime = hangTime;
        Reset();
    }

    public DialogueController(CharacterDialogueSpecifics cds)
    {
        dialogueBox = cds.textBox;
        characterTime = cds.characterTime;
        hangTime = cds.dialogueEndHangTime;
        Reset();
    }

    private void Reset()
    {
        charIndex = -1;
        currentLine = string.Empty;
        textBox.text = string.Empty;
    }

    public void UpdateLine(string text)
    {
        Reset();
        currentLine = text;
        StartCoroutine("PrintLetter");
    }

    private IEnumerator PrintLetter()
    {
        yield return new WaitForSeconds(characterTime);
        charIndex++;
        textBox.text += currentLine[charIndex];
        if(textBox.text != currentLine)
        {
            StartCoroutine("PrintLetter");
        }
        else
        {
            yield return new WaitForSeconds(hangTime);
            LineComplete.Invoke();
        }
    }
}
