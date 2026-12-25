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
    private bool canActivate = true;

    void OnEnable()
    {
        EventBus.on_CreepyAhhThing += DoDaCreepyAhhThing;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        index = -1;
    }

    private void DoDaCreepyAhhThing()
    {
        if(canActivate)
        {
            image.SetActive(true);
            text.transform.parent.gameObject.SetActive(true);

            StartCoroutine("PrintLetter");
            canActivate = false;
        }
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
            text.transform.parent.gameObject.SetActive(false);
        }
        else
        {
            StartCoroutine("PrintLetter");
        }
    }

    void OnDisable()
    {
        EventBus.on_CreepyAhhThing -= DoDaCreepyAhhThing;
    }
}
