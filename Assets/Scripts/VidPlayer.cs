using UnityEngine;
using UnityEngine.Video;
using System.Collections.Generic;

public class VidPlayer : MonoBehaviour
{
    public GameObject videoCanvas;
    private VideoPlayer vid;
    void OnEnable()
    {
        vid = transform.GetComponent<VideoPlayer>();

        EventBus.on_PlayCurtainVideo += PlayVideo;
        vid.loopPointReached += EndVideo;
    }

    private void PlayVideo()
    {
        videoCanvas.SetActive(true);
        AudioManager.Get().StopMusic();
        vid.Play();        
    }

    private void EndVideo(VideoPlayer vp)
    {
        AudioManager.Get().PlayMusic();
        videoCanvas.SetActive(false);
        DialogueChain dc = ScriptableObject.CreateInstance<DialogueChain>();
        dc.speakerList = new List<Speaker>();
        dc.speakerDialogue = new List<string>();

        dc.speakerList.Add(Speaker.PLAYER);
        dc.speakerDialogue.Add("....maybe I'll just go back to my computer.");

        EventBus.do_DialogueChainTriggered(dc);
        EventBus.do_PlayerReachedDestination();
    }

    void OnDisable()
    {
        EventBus.on_PlayCurtainVideo -= PlayVideo;
        vid.loopPointReached -= EndVideo;
    }
}
