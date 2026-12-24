using UnityEngine;
using UnityEngine.Video;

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
        vid.Play();        
    }

    private void EndVideo(VideoPlayer vp)
    {
        videoCanvas.SetActive(false);
    }

    void OnDisable()
    {
        EventBus.on_PlayCurtainVideo -= PlayVideo;
        vid.loopPointReached -= EndVideo;
    }
}
