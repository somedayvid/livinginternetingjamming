using UnityEngine;

public class Boss : MonoBehaviour
{
    public GameObject sortingGame;
    public GameObject bossScene;

    private void OnEnable()
    {
        EventBus.on_StartSortingGame += MakeGameActive;
    }

    private void MakeGameActive()
    {
        sortingGame.SetActive(true);
        bossScene.SetActive(false);
    }

    public void Reactivated()
    {
        bossScene.SetActive(true);
        EventFlagManager.Get().SetFlag(RealFlags.BEAT_SORTING);
        sortingGame.SetActive(false);
    }

    private void OnDisable()
    {
        EventBus.on_StartSortingGame -= MakeGameActive;
    }
}
