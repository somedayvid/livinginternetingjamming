using NUnit.Framework;
using UnityEngine;
using System.Collections.Generic;

public class AnimationController : MonoBehaviour
{
    private void OnEnable()
    {
        EventBus.on_SpeakerAction += PlayAction;
        EventBus.on_StopSpeakerAction += StopAction;
    }

    private void PlayAction(string animName, Animator anim)
    {
        anim.Play(animName);
    }

    private void StopAction(string animName, Animator anim)
    {
        anim.StopPlayback();
    }

    private void OnDisable()
    {
        EventBus.on_SpeakerAction -= PlayAction;
    }

    //        EventBus.do_SpeakerAction("Talk", SpeakerDictionary.GetSpeaker(sp.SpeakerChar).anim);

}
