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

        Debug.Log($"Boss scene active: {bossScene.activeInHierarchy}");

        PolygonCollider2D[] colliders =
            bossScene.GetComponentsInChildren<PolygonCollider2D>(true);

        foreach (var col in colliders)
        {
            Debug.Log(
                $"Collider: {col.name}, " +
                $"Enabled: {col.enabled}, " +
                $"Active: {col.gameObject.activeInHierarchy}, " +
                $"Bounds: {col.bounds}"
            );
        }
    }

    private void OnDisable()
    {
        EventBus.on_StartSortingGame -= MakeGameActive;
    }
}
