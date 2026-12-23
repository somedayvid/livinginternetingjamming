using NUnit.Framework;
using UnityEngine;
using System.Collections.Generic;

public class AnimationController : MonoBehaviour
{
    public Animator anim;

    private void OnEnable()
    {
        EventBus.on_SpeakerAction += PlayAction;
    }

    private void PlayAction(string animName, Animator anim)
    {
        anim.Play(animName);
    }

    private void OnDisable()
    {
        EventBus.on_SpeakerAction -= PlayAction;
    }
}
