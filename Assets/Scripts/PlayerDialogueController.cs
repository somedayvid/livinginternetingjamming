using UnityEngine;
using TMPro;
using System;
using System.Collections;
using Unity.Mathematics;

public class PlayerDialogueController : MonoBehaviour
{
    [SerializeField] private TextMeshPro dialogue;
    [SerializeField] private float characterTime = 0.08f;
    public RectTransform textboxRect;
    private RectTransform base_textboxRect;
    private TextMeshProUGUI textBox;
    public Transform textBoxAnchor;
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
        textBox.text = text;
        textBox.maxVisibleCharacters = 0;
        //dialogue.text = text;
        //dialogue.maxVisibleCharacters = 0;
        StartCoroutine("PrintLetter");
    }

    private IEnumerator PrintLetter()
    {
        yield return new WaitForSeconds(characterTime);
        textBox.maxVisibleCharacters++;
        //dialogue.maxVisibleCharacters++;
        if(textBox.maxVisibleCharacters < textBox.text.Length)
        {
            StartCoroutine("PrintLetter");
        }
    }
}
