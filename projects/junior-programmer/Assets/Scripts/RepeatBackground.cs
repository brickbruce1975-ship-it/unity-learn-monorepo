using UnityEngine;

/// <summary>
/// Junior Programmer — Unit 3. Endless repeating background: when the
/// background passes the player, wrap it back by twice its width so the
/// seam never shows. Two copies of the ground tile, side by side.
/// </summary>
public class RepeatBackground : MonoBehaviour
{
    private Vector3 startPos;
    private float repeatWidth;

    private void Start()
    {
        startPos = transform.position;
        var col = GetComponent<Collider>();
        repeatWidth = col != null ? col.bounds.size.x : 30f;
    }

    private void Update()
    {
        if (transform.position.x < startPos.x - repeatWidth / 2f)
            transform.position = startPos;
    }
}
