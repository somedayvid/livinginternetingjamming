using TMPro;
using UnityEngine;
using System.Collections;

public class CreepyAhhThing : MonoBehaviour
{
    public GameObject image;
    public GameObject creepyCat;
    public TextMeshProUGUI text;
    private int index;
    public string toWrite = "The damage has been done.";
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        index = -1;
    }

    private IEnumerator PrintLetter()
    {
        yield return new WaitForSeconds(0.6f);
        index++;
        text.text += toWrite[index];
        if(text.text.Length == toWrite.Length)
        {
            yield return new WaitForSeconds(2.0f);
            creepyCat.SetActive(false);
            image.SetActive(false);
        }
        else
        {
            StartCoroutine("PrintLetter");
        }
    }
}
