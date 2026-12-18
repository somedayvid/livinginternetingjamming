using System.Collections.Generic;
using UnityEngine;
using System.Collections;

[RequireComponent(typeof(SpriteRenderer))]
public class SingularStateAnimator : MonoBehaviour
{
    [SerializeField] private List<Sprite> frames;
    [SerializeField] private float frameRate = 0.4f;
    private int currentFrame = 0;
    private SpriteRenderer sr;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        StartCoroutine("NextFrame");
    }

    private IEnumerator NextFrame()
    {
        yield return new WaitForSeconds(frameRate);
        currentFrame++;
        if(currentFrame == frames.Count){ currentFrame = 0; }
        sr.sprite = frames[currentFrame];
        StartCoroutine("NextFrame");
    }
}
