using UnityEngine;
using TMPro;
using System;
using System.Collections;
using UnityEngine.Events;

public class DialogueController : MonoBehaviour
{
    private float characterTime;
    private float hangTime;
    private TextMeshProUGUI textBox;

    private string currentLine;
    private int charIndex;
    private DialogueNotification dn;

    public event UnityAction LineComplete;

    public void Init(CharacterDialogueSpecifics cds)
    {
        textBox = cds.textBox;
        characterTime = cds.characterTime;
        hangTime = cds.hangTime;
        Reset();
    }

    public void Reset()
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
        if (currentLine[charIndex] == ' ')
        {
            AudioManager.Get().PlayAudioBit("Talk");
        }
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
