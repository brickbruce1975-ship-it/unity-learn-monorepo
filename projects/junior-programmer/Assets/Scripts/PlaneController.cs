using UnityEngine;

/// <summary>
/// Junior Programmer — Challenge 1 (Plane Programming).
/// Fly forward constantly; ↑/↓ pitch, ←/→ bank/turn. Reuses the Unit 1
/// input + follow-camera skills on a plane instead of a car.
/// </summary>
public class PlaneController : MonoBehaviour
{
    public float speed = 30f;
    public float pitchSpeed = 60f;
    public float turnSpeed = 45f;

    private void Update()
    {
        transform.Translate(Vector3.forward * speed * Time.deltaTime);
        float pitch = Input.GetAxis("Vertical");
        float turn = Input.GetAxis("Horizontal");
        transform.Rotate(Vector3.right, -pitch * pitchSpeed * Time.deltaTime);
        transform.Rotate(Vector3.up, turn * turnSpeed * Time.deltaTime, Space.Self);
    }
}
