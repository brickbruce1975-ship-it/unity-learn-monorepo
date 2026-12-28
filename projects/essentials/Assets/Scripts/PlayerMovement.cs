using UnityEngine;

/// <summary>
/// Unity Essentials — Programming Essentials: "Add a movement script".
/// WASD / arrow-key movement for a Rigidbody character (robot vacuum in the tutorial).
/// Attach to the player; it needs a Rigidbody (the scene builder adds one).
/// </summary>
[RequireComponent(typeof(Rigidbody))]
public class PlayerMovement : MonoBehaviour
{
    [Header("Movement")]
    public float speed = 6f;
    public float rotationSpeed = 180f;

    private Rigidbody rb;

    private void Awake() => rb = GetComponent<Rigidbody>();

    private void Update()
    {
        // Read input every frame, apply physics in FixedUpdate.
        float forward = Input.GetAxis("Vertical");
        float turn = Input.GetAxis("Horizontal");
        transform.Rotate(0f, turn * rotationSpeed * Time.deltaTime, 0f);
        rb.AddForce(transform.forward * forward * speed, ForceMode.Force);
    }
}
