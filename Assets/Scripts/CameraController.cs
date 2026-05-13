using UnityEngine;

public class CameraController : MonoBehaviour
{
    private Transform player;
    private Vector3 offset;
    private bool isInitialized = false;

    void LateUpdate() 
    {
        if (isInitialized && player != null)
        {
            FollowPlayer();
        }
    }

    void FollowPlayer()
    {
        transform.position = player.position + offset;
    }

    public void GetCameraCharacter(GameObject gameObject)
    {
        player = gameObject.transform;
        if (!isInitialized)
        {
            offset = transform.position - player.position;
            isInitialized = true;
        }
    }
}