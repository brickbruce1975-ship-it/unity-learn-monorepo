using UnityEngine;

/// <summary>
/// Junior Programmer — Unit 2 (Basic Gameplay), Lesson 2.1 Player Positioning
/// and 2.2 Food Flight. Slides side-to-side inside if-then bounds and launches
/// the food prefab with Space.
/// </summary>
public class TopDownPlayer : MonoBehaviour
{
    [Header("Movement")]
    public float speed = 10f;
    public float xRange = 10f;

    [Header("Projectile")]
    public GameObject projectilePrefab;
    public float projectileSpeed = 30f;

    private void Update()
    {
        float horizontalInput = Input.GetAxis("Horizontal");
        transform.Translate(Vector3.right * horizontalInput * speed * Time.deltaTime);

        // if-then bounds: keep the player inside the play area (Lesson 2.1)
        if (transform.position.x < -xRange)
            transform.position = new Vector3(-xRange, transform.position.y, transform.position.z);
        if (transform.position.x > xRange)
            transform.position = new Vector3(xRange, transform.position.y, transform.position.z);

        // Launch food with Space (Lesson 2.2)
        if (Input.GetKeyDown(KeyCode.Space) && projectilePrefab != null)
        {
            var projectile = Instantiate(projectilePrefab, transform.position + Vector3.up * 1.5f, Quaternion.identity);
            var mover = projectile.GetComponent<MoveForward>();
            if (mover != null) mover.speed = projectileSpeed;
        }
    }
}
