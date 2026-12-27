using UnityEngine;

public class RobotApplesScene : MonoBehaviour
{
    public GameObject applesGame;
    public GameObject robotApplesScene;

    private void OnEnable()
    {
        EventBus.on_StartApplesGame += MakeGameActive;
    }

    private void MakeGameActive()
    {
        applesGame.SetActive(true);
        robotApplesScene.SetActive(false);
    }

    public void Reactivated()
    {
        robotApplesScene.SetActive(true);
        EventFlagManager.Get().SetFlag(RealFlags.BEAT_APPLE);
        applesGame.SetActive(false);
    }

    private void OnDisable()
    {
        EventBus.on_StartApplesGame -= MakeGameActive;
    }
}
