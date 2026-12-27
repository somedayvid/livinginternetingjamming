using UnityEngine;

public class StartMenuManager : MonoBehaviour
{
    public void StartGame()
    {
        EventBus.do_PlayVideo("intro.mp4");
    }
}
