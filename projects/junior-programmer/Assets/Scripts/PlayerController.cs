using UnityEngine;

/// <summary>
/// Junior Programmer — Unit 1 (Player Control), Lessons 1.2–1.4.
/// Drives the car on the floating road: forward/back with W/S (or ↑/↓),
/// steering with A/D (or ←/→). Variables are exposed for Inspector tweaking,
/// exactly as the lessons teach (speed, turnSpeed).
/// </summary>
public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    public float speed = 20f;
    public float turnSpeed = 45f; // degrees per second

    private void Update()
    {
        // Move the vehicle forward (Lesson 1.4: user input)
        float forwardInput = Input.GetAxis("Vertical");
        transform.Translate(Vector3.forward * forwardInput * speed * Time.deltaTime);

        // Turn the vehicle
        float turnInput = Input.GetAxis("Horizontal");
        transform.Rotate(Vector3.up, turnInput * turnSpeed * Time.deltaTime);
    }
}
