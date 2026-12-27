using UnityEngine;

public class RoboReceptSceneSCript : MonoBehaviour
{
    public GameObject articleGame;
    public GameObject robotRecepScene;

    private void OnEnable()
    {
        EventBus.on_StartArticleGame += MakeGameActive;
    }

    private void MakeGameActive()
    {
        articleGame.SetActive(true);
        robotRecepScene.SetActive(false);
    }

    public void Reactivated()
    {
        robotRecepScene.SetActive(true);
        EventFlagManager.Get().SetFlag(RealFlags.BEAT_ARTICLE);
        articleGame.SetActive(false);
    }

    private void OnDisable()
    {
        EventBus.on_StartArticleGame -= MakeGameActive;
    }
}
