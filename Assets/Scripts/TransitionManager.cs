using System.Collections;
using UnityEngine;

public class TransitionManager : MonoBehaviour
{
    private Animator transitionsAnimator;
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    private void OnEnable()
    {
        EventBus.on_TriggerSceneTransition += LoadNextSceneTransition;
        EventBus.on_NewSceneLoaded += LoadOpeningSceneTransition;
    }

    void Start()
    {
        transitionsAnimator = transform.GetChild(0).GetComponent<Animator>();
        transitionsAnimator.gameObject.SetActive(false);
    }

    private void LoadNextSceneTransition()
    {
        StartCoroutine("PlayTransition");
    }

    private void LoadOpeningSceneTransition()
    {
        StartCoroutine("PlayOpenScene");
    }
    private IEnumerator PlayTransition()
    {
        transitionsAnimator.gameObject.SetActive(true);
        transitionsAnimator.Play("BlackWipeRight");
        yield return new WaitForSeconds(0.5f);
        EventBus.do_SwitchScenes();
    }

    private IEnumerator PlayOpenScene()
    {
        transitionsAnimator.gameObject.SetActive(true);
        transitionsAnimator.Play("WhiteWipeLeft");
        yield return new WaitForSeconds(0.5f);
        transitionsAnimator.gameObject.SetActive(false);
    }

    private void OnDisable()
    {
        EventBus.on_TriggerSceneTransition -= LoadNextSceneTransition;
        EventBus.on_NewSceneLoaded -= LoadOpeningSceneTransition;
    }
}
