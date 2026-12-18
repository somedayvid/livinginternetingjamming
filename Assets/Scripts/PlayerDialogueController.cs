using UnityEngine;
using TMPro;
using System;
using System.Collections;
using Unity.Mathematics;

public enum Speaker
{
    PLAYER,
    RECEPTIONIST,
}

public class PlayerDialogueController : MonoBehaviour
{
    [SerializeField] private TextMeshPro dialogue;
    [SerializeField] private float characterTime = 0.08f;
    public RectTransform textboxRect;
    private RectTransform base_textboxRect;
    private TextMeshProUGUI textBox;
    public Transform textBoxAnchor;

    private string currentLine = string.Empty;
    private int charIndex = -1;
    void Start()
    {
        // EventBus.on_UpdatePlayerDialogue += UpdateDialogue;
        textBox = textboxRect.GetComponent<TextMeshProUGUI>();
        base_textboxRect = textboxRect;
    }

    private void Update()
    {
        textboxRect.position = Camera.main.WorldToScreenPoint(textBoxAnchor.position);

        //TODO MAN IDK HOW TO FUCKING MAKE THIS NOT GO TO THE SIDE BRUH 
        textboxRect.anchoredPosition = new Vector2(
            Mathf.Clamp(textboxRect.anchoredPosition.x, textboxRect.sizeDelta.x/2, Camera.main.scaledPixelWidth - (textboxRect.sizeDelta.x  * (1 + 1/Camera.main.orthographicSize))),
            Mathf.Clamp(textboxRect.anchoredPosition.y, textboxRect.anchoredPosition.y, Camera.main.scaledPixelHeight - textboxRect.sizeDelta.y)
        );
    }

    public void UpdateDialogue(string text)
    {
        currentLine = text;
        textBox.text = string.Empty;
        charIndex = -1;
        // textBox.text = text;
        // textBox.maxVisibleCharacters = 0;
        //dialogue.text = text;
        //dialogue.maxVisibleCharacters = 0;
        StartCoroutine("PrintLetter");
    }

    private IEnumerator PrintLetter()
    {
        yield return new WaitForSeconds(characterTime);
        charIndex++;
        // textBox.maxVisibleCharacters++;
        //dialogue.maxVisibleCharacters++;
        textBox.text += currentLine[charIndex];
        if(textBox.text != currentLine)
        {
            StartCoroutine("PrintLetter");
        }
        else
        {
            //yield return new WaitForSeconds(timeamt);
            //EventBus.LineFinished.Invoke();
        }
        // if(textBox.maxVisibleCharacters < textBox.text.Length)
        // {
        //     StartCoroutine("PrintLetter");
        // }
    }
}
