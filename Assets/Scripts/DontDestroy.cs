using UnityEngine;

public class DontDestroy : MonoBehaviour
{
    public static GameObject Instance;
    void Awake()
    {
        if(Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = gameObject;
        DontDestroyOnLoad(gameObject);
    }
}
