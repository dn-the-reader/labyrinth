using UnityEngine;

public class CameraMovement : MonoBehaviour
{
    public Transform player;
    public Transform rotation;

    void Update()
    {
        transform.position = player.position;
        transform.rotation = rotation.rotation;
    }
}
