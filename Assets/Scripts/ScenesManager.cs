using UnityEngine;
using UnityEngine.SceneManagement;

public class ScenesManager : MonoBehaviour
{
    private AsyncOperation op;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        EventBus.on_ReadySceneTransition += ReadySceneTransition;
        EventBus.on_TriggerSceneTransition += TriggerSceneTransition;
    }

    private void ReadySceneTransition(int index)
    {
        op = SceneManager.LoadSceneAsync(index); 
        op.allowSceneActivation = false;
    }
    
    private void TriggerSceneTransition()
    {
        op.allowSceneActivation = true;
    }
}
