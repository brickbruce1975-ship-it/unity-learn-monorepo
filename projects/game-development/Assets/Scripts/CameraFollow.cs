using UnityEngine;

/// <summary>
/// Game Development — Unit 2, "Moving the Camera": keeps a constant offset
/// from the ball so it stays framed while rolling.
/// </summary>
public class CameraFollow : MonoBehaviour
{
    public Transform target;
    public Vector3 offset = new Vector3(0f, 8f, -10f);

    private void LateUpdate()
    {
        if (target == null) return;
        transform.position = target.position + offset;
    }
}
