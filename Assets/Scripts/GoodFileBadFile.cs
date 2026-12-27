using TMPro;
using UnityEngine;
using System.Collections;

public class GoodFileBadFile : MonoBehaviour
{
    private float time = 30.0f;
    public Animator anim;
    public TextMeshProUGUI text;
    private bool waitingForPlayer;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        time -= Time.deltaTime;
        if(time < 10.0f)
        {
            text.color = Color.red;
        }
    }

    private IEnumerator SendMail()
    {
        anim.Play("MailIn");
        yield return new WaitForSeconds(1.0f);

    } 
}
