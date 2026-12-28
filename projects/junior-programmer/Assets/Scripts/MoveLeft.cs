using UnityEngine;

/// <summary>
/// Junior Programmer — Unit 3 (Sound and Effects). Scrolls obstacles left
/// toward the player in the endless runner and destroys them out of bounds.
/// The RepeatBackground script keeps the ground scrolling forever.
/// </summary>
public class MoveLeft : MonoBehaviour
{
    public float speed = 30f;
    public float leftBound = -15f;

    private void Update()
    {
        transform.Translate(Vector3.left * speed * Time.deltaTime);
        if (transform.position.x < leftBound) Destroy(gameObject);
    }
}
