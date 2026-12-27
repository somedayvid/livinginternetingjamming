using NUnit.Framework;
using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections.Generic;
using System.Collections;
using TMPro;

public class BombApple : MonoBehaviour
{
    public SpriteRenderer sr;
    public BoxCollider2D bc;
    public GameObject environment;
    public GameObject canvas;

    public Sprite uppeeler;
    public Sprite downpeeler;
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

    private void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        bc = GetComponent<BoxCollider2D>();
    }

    private void Update()
    {
        if (!started)
        {
            if (Mouse.current.leftButton.wasPressedThisFrame)
            {
                started = true;
                heldDown = true;
            }
            return;
        }

        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            heldDown = true;
        }
        else if(Mouse.current.leftButton.wasReleasedThisFrame)
        {
            heldDown = false;
        }

        if (heldDown)
        {
            bc.enabled = true;
            sr.sprite = downpeeler;
            velocity = Mathf.Clamp(velocity + acceleration * Time.deltaTime, 0.0f, maxVelocity);
        }
        else
        {
            bc.enabled = false;
            sr.sprite = uppeeler;
            velocity = Mathf.Clamp(velocity - deceleration * Time.deltaTime, 0.0f, maxVelocity);
        }

        secondsSurvived += Time.deltaTime;
        if (secondsSurvived >= 30.0f)
        {
            started = false;
            Win();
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

    private void StartGame()
    {
        StartCoroutine("SpawnSkull");
    }

    private IEnumerator Win()
    {
        text.text = "NOOOOO, WE BLEW UP.";
        yield return new WaitForSeconds(2.5f);
        //EventBus
    }

    private IEnumerator Lose()
    {
        text.text = "YOU BLEW UP. DISQUALIFIED. AHAHAHA YOU ONLY SURVIVED FOR: "  + secondsSurvived + " seconds!";
        yield return new WaitForSeconds(2.0f);
        EventBus.do_ReadySceneTransition(7, EventFlag.NONE);
        EventBus.do_TriggerSceneTransition();
    }
}
