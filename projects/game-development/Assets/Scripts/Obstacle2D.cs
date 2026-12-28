using UnityEngine;

/// <summary>
/// Game Development — Unit 3, "Make a flying obstacle prefab" + "Random
/// obstacle size, direction, and speed": randomised drift, destroyed at the
/// bounds; a hit restarts the game ("Restart the game with a bang").
/// </summary>
public class Obstacle2D : MonoBehaviour
{
    public float speed = 3f;
    public Vector2 driftDirection = Vector2.left;
    public float boundX = 12f;

    private void Start()
    {
        // Randomise like the tutorial: size, direction and speed
        float scale = Random.Range(0.6f, 1.6f);
        transform.localScale = Vector3.one * scale;
        speed = Random.Range(2f, 5f);
        float angle = Random.Range(-25f, 25f);
        driftDirection = Quaternion.Euler(0f, 0f, angle) * Vector2.left;
    }

    private void Update()
    {
        transform.Translate(driftDirection * speed * Time.deltaTime);
        if (Mathf.Abs(transform.position.x) > boundX) Destroy(gameObject);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            FindObjectOfType<GameManager2D>()?.Restart();
            Destroy(gameObject);
        }
    }
}
