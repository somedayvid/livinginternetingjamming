using UnityEngine;
using System.Collections.Generic;
using System.Collections;

public class AudioManager : MonoBehaviour
{
    public static AudioManager instance;
    
    public static AudioManager Get()
    {
        return instance;
    }

    private void Awake()
    {
        instance = this;    
    }

    public List<AudioClip> audioClips;
    private Dictionary<string, AudioClip> nameClipPairs;

    public AudioSource musicPlayer;
    public AudioSource sfxPlayer;
    public AudioSource walkPlayer;
    public AudioSource talkPlayer;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        nameClipPairs = new Dictionary<string, AudioClip>();

        foreach(AudioClip ac in audioClips)
        {
            nameClipPairs.Add(ac.name, ac);
        }

        StopMusic();
    }

    public void PlayAudioBit(string audioName)
    {
        sfxPlayer.PlayOneShot(nameClipPairs[audioName]);
    }

    public void StopMusic(float startAgain = 0.0f)
    {
        musicPlayer.Pause();
        if(startAgain > 0.0f)
        {
            StartCoroutine("RestartMusic", startAgain);
        }
    }

    private IEnumerator RestartMusic(float time)
    {
        yield return new WaitForSeconds(time);
        PlayMusic();
    }

    public void PlayMusic()
    {
        musicPlayer.UnPause();
    }

    public void PlayWalk()
    {
        walkPlayer.Play();
    }

    public void StopWalk()
    {
        walkPlayer.Stop();
        print(walkPlayer.isPlaying);
    }

    public void PlayTalk()
    {
        talkPlayer.Play();
    }

    public void StopTalk()
    {
        talkPlayer.Stop();
    }
}
