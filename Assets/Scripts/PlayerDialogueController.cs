using UnityEngine;
using TMPro;
using System;
using System.Collections;

public class PlayerDialogueController : MonoBehaviour
{
    [SerializeField] private TextMeshPro dialogue;
    [SerializeField] private float characterTime = 0.08f;
    public RectTransform textboxRect;
    private TextMeshProUGUI textBox;
    public Transform textBoxAnchor;
    void Start()
    {
        // EventBus.on_UpdatePlayerDialogue += UpdateDialogue;
        textBox = textboxRect.GetComponent<TextMeshProUGUI>();
    }

    private void FixedUpdate()
    {
        textboxRect.anchoredPosition = textBoxAnchor.position;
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
