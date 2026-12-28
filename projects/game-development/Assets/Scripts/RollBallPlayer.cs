using UnityEngine;

/// <summary>
/// Game Development — Unit 2 "Create a basic 3D game" (Roll-a-Ball).
/// Tutorial "Moving the Player": applies WASD/arrows force to a Rigidbody ball.
/// </summary>
[RequireComponent(typeof(Rigidbody))]
public class RollBallPlayer : MonoBehaviour
{
    public float moveForce = 10f;

    private void FixedUpdate()
    {
        float moveX = Input.GetAxis("Horizontal");
        float moveZ = Input.GetAxis("Vertical");
        var force = new Vector3(moveX, 0f, moveZ) * moveForce;
        GetComponent<Rigidbody>().AddForce(force);
    }
}
