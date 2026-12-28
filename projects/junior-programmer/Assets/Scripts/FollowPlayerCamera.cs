using UnityEngine;

/// <summary>
/// Junior Programmer — Unit 1, Lesson 1.3 (High Speed Chase).
/// Camera follows the player from a fixed offset using LateUpdate so it
/// doesn't jitter. Assign the player in the Inspector (or it finds "Player").
/// </summary>
public class FollowPlayerCamera : MonoBehaviour
{
    public Transform player;
    public Vector3 cameraOffset = new Vector3(0f, 5f, -8f);

    private void Start()
    {
        if (player == null)
        {
            var found = GameObject.FindWithTag("Player");
            if (found != null) player = found.transform;
        }
    }

    private void LateUpdate()
    {
        if (player == null) return;
        transform.position = player.position + cameraOffset;
    }
}
