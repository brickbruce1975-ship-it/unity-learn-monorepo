using UnityEngine;

/// <summary>
/// Creative Core — Cameras unit.
/// Simple orbit + dolly rig: drag to orbit around the target, scroll to zoom.
/// Use it to frame your still-life / guided-project shots like the
/// cinematography tutorials (rule of thirds, focal length feel via FOV).
/// </summary>
public class CameraRig : MonoBehaviour
{
    public Transform target;
    public float distance = 8f;
    public float orbitSpeed = 120f;
    public float zoomSpeed = 4f;

    private float yaw;
    private float pitch = 20f;

    private void Update()
    {
        if (target == null) return;
        if (Input.GetMouseButton(0))
        {
            yaw += Input.GetAxis("Mouse X") * orbitSpeed * Time.deltaTime;
            pitch = Mathf.Clamp(pitch - Input.GetAxis("Mouse Y") * orbitSpeed * Time.deltaTime, -10f, 80f);
        }
        distance = Mathf.Clamp(distance - Input.GetAxis("Mouse ScrollWheel") * zoomSpeed, 2f, 30f);
        var offset = Quaternion.Euler(pitch, yaw, 0f) * Vector3.back * distance;
        transform.position = target.position + offset;
        transform.LookAt(target.position);
    }
}
