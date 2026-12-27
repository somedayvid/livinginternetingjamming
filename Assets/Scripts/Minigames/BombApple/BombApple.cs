using NUnit.Framework;
using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections.Generic;
using System.Collections;
using TMPro;
using System.Linq.Expressions;

public class BombApple : MonoBehaviour
{
    public SpriteRenderer sr;
    public BoxCollider2D bc;
    public GameObject environment;
    public GameObject canvas;

    private float secondsSurvived = 0.0f;

    private float acceleration = 0.5f;
    private float deceleration = 0.2f;
    private float velocity = 0.0f;
    private float maxVelocity = 4.0f;

    private bool heldDown = false;
    private bool started = false;

    public TextMeshProUGUI text;

    public GameObject skull;
    List<GameObject> skulls = new List<GameObject>();

    private int countDown = 3;

    public Animator catAnim;
    public Animator playerAnim;
    public Animator peelerAnim;

    public RobotApplesScene robap;

    private void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        bc = GetComponent<BoxCollider2D>();
    }

    private void Update()
    {
        if (!started) return;

        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            heldDown = true;
            peelerAnim.SetBool("down", true);
        }
        else if(Mouse.current.leftButton.wasReleasedThisFrame)
        {
            heldDown = false;
            peelerAnim.SetBool("down", false);
        }

        if (heldDown)
        {
            bc.enabled = true;
            velocity = Mathf.Clamp(velocity + acceleration * Time.deltaTime, 0.0f, maxVelocity);
        }
        else
        {
            bc.enabled = false;
            velocity = Mathf.Clamp(velocity - deceleration * Time.deltaTime, 0.0f, maxVelocity);
        }

        if (secondsSurvived >= 30.0f)
        {
            started = false;
            Win();
        }
        else if(secondsSurvived <= 30.0f && heldDown)
        {
            secondsSurvived += Time.deltaTime;
            text.text = ((int)secondsSurvived).ToString();
        }

        MoveSkulls();
    }

    private IEnumerator SpawnSkull()
    {
        yield return new WaitForSeconds(2.0f);
        GameObject thing = Instantiate(skull);
        thing.transform.position = new Vector3(Random.Range(15.0f, 30f), -0.5f);
        skulls.Add(thing);
        StartCoroutine("SpawnSkull");
    }

    List<GameObject> deleteList = new List<GameObject>();

    private void MoveSkulls()
    {
        foreach(GameObject s in skulls)
        {
            s.transform.position = new Vector3(s.transform.position.x - Time.deltaTime * velocity, 0);
            if(s.transform.position.x <= -13)
            {
                deleteList.Add(s);
            }
        }

        foreach(GameObject s in deleteList)
        {
            skulls.RemoveAt(skulls.IndexOf(s));
        }

        foreach(GameObject s in deleteList)
        {
            Destroy(s);
        }
        deleteList = new List<GameObject>();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.tag == "Skull")
        {
            StartCoroutine("Lose");
        }
    }

    public void StartGame()
    {
        StartCoroutine("CountDown");
    }

    private IEnumerator CountDown()
    {
        for(int i = 0; i < countDown; i++)
        {
            text.text = countDown.ToString();
            yield return new WaitForSeconds(1);
        }

        text.text = "GO!!!!";
        StartPlaying();
    }

    private void StartPlaying()
    {
        started = true;
        StartCoroutine("SpawnSkull");
        catAnim.SetTrigger("Started");
    }

    private IEnumerator Win()
    {
        catAnim.SetTrigger("Explosion");
        text.text = "WINNER WINNER CHICKEN DINNER!";
        yield return new WaitForSeconds(2.5f);
        EventFlagManager.Get().SetFlag(RealFlags.BEAT_APPLE);
        robap.Reactivated();
    }

    private IEnumerator Lose()
    {
        playerAnim.SetTrigger("Explosion");
        text.text = "YOU BLEW UP. DISQUALIFIED. AHAHAHA YOU ONLY SURVIVED FOR: "  + secondsSurvived + " seconds!";
        yield return new WaitForSeconds(2.0f);
        EventBus.do_ReadySceneTransition(7, EventFlag.NONE);
        EventBus.do_TriggerSceneTransition();
    }
}
