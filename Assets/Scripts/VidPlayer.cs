using UnityEngine;
using UnityEngine.Video;
using System.Collections.Generic;
using System.IO;
using UnityEngine.Diagnostics;

public class VidPlayer : MonoBehaviour
{
    public GameObject videoCanvas;
    private VideoPlayer vid;

    private string horrorPath;
    private string introPath;
    private string endingPath;

    public GameObject startMenu;
    public bool playvid = true;

    private string current;

    public GameObject mahScene;

    void OnEnable()
    {
        EventBus.on_PlayVideo += PlayVideo;

        vid.loopPointReached += EndVideo;
    }

    void Awake()
    {
        vid = transform.GetComponent<VideoPlayer>();

        horrorPath = Path.Combine(
            Application.streamingAssetsPath,
            "horror.mp4"
        );
        introPath = Path.Combine(
            Application.streamingAssetsPath,
            "intro.mp4"
        );
        endingPath = Path.Combine(
            Application.streamingAssetsPath,
            "ending.mp4"
        );
    }

    private void PlayVideo(string videoName)
    {
        current = videoName;

        vid.url = Path.Combine(
            Application.streamingAssetsPath,
            videoName);
        videoCanvas.SetActive(true);
        vid.Play();        

        if(current == "ending.mp4")
        {
            startMenu.SetActive(false);
        }
    }

    private void EndVideo(VideoPlayer vp)
    {
        switch (current)
        {
            case "horror.mp4":
                videoCanvas.SetActive(false);
                DialogueChain dc = ScriptableObject.CreateInstance<DialogueChain>();
                dc.speakerList = new List<Speaker>();
                dc.speakerDialogue = new List<string>();

                dc.speakerList.Add(Speaker.PLAYER);
                dc.speakerDialogue.Add("....maybe I'll just go back to my computer.");

                EventBus.do_DialogueChainTriggered(dc);
                EventBus.do_PlayerReachedDestination();
                break;
            case "intro.mp4":
                videoCanvas.SetActive(false);
                mahScene.SetActive(true);
                break;
            case "ending.mp4":
                Utils.ForceCrash(ForcedCrashCategory.FatalError);
                break;
        }
  
    }

    void OnDisable()
    {
        EventBus.on_PlayVideo -= PlayVideo;
        vid.loopPointReached -= EndVideo;
    }

    public void StartGame()
    {
        if (playvid)
        {
            startMenu.SetActive(false);
            PlayVideo("intro.mp4");
        }
        else
        {
            startMenu.SetActive(false);

            videoCanvas.SetActive(false);
            mahScene.SetActive(true);
        }
    }
}
