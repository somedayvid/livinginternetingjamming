using System;
using UnityEngine;

public class CameraFollowPlayer : MonoBehaviour
{
    public Transform playerFollow;
    public float bounds = 3.33f;

    // Update is called once per frame
    void Update()
    {
        Camera.main.transform.position = new Vector3(Mathf.Clamp(playerFollow.transform.position.x, -bounds, bounds), 0, -10);
    }
}
