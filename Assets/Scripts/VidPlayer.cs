using UnityEngine;
using UnityEngine.Video;
using System.Collections.Generic;
using System.IO;

public class VidPlayer : MonoBehaviour
{
    public GameObject videoCanvas;
    private VideoPlayer vid;
    void OnEnable()
    {

        EventBus.on_PlayCurtainVideo += PlayVideo;
        vid.loopPointReached += EndVideo;
    }

    void Awake()
    {
        vid = transform.GetComponent<VideoPlayer>();

        string videoPath = Path.Combine(
            Application.streamingAssetsPath,
            "horror.mp4"
        );

        vid.url = videoPath;
    }

    private void PlayVideo()
    {
        videoCanvas.SetActive(true);
        vid.Play();        
    }

    private void EndVideo(VideoPlayer vp)
    {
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
