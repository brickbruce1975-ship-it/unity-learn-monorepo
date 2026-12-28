using UnityEngine;

/// <summary>
/// Junior Programmer — Unit 2, Lesson 2.2. Moves a projectile (or animal,
/// with a negative speed) and destroys it outside the bounds — the
/// "boundaries remove projectiles and animals" pattern from Food Flight.
/// </summary>
public class MoveForward : MonoBehaviour
{
    public float speed = 30f;
    public float zDestroyBound = 30f;

    private void Update()
    {
        transform.Translate(Vector3.forward * speed * Time.deltaTime);
        if (Mathf.Abs(transform.position.z) > zDestroyBound)
            Destroy(gameObject);
    }
}
