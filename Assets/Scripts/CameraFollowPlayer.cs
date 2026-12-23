using System;
using UnityEngine;

public class CameraFollowPlayer : MonoBehaviour
{
    public Transform playerFollow;

    // Update is called once per frame
    void Update()
    {
        Camera.main.transform.position = new Vector3(Mathf.Clamp(playerFollow.transform.position.x, -3.33f, 3.33f), 0, -10);
    }
}
