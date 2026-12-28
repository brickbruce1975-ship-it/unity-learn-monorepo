using UnityEngine;

/// <summary>
/// VR Development — Mission 3 (Ergonomics and Optimization): comfort defaults.
/// Applies a vignette-friendly FOV clamp and warns if the frame rate drops —
/// the "comfort and accessibility" + "optimization" checks from the mission.
/// (Teleport locomotion and snap turning come from the XR Interaction Toolkit
/// locomotion system provider — see README setup steps.)
/// </summary>
public class ComfortSettings : MonoBehaviour
{
    public float comfortFov = 80f;
    public float targetFrameRate = 72; // Quest-class target
    public float checkInterval = 2f;

    private float timer;

    private void Start()
    {
        Application.targetFrameRate = Mathf.RoundToInt(targetFrameRate);
        var cam = Camera.main;
        if (cam != null) cam.fieldOfView = comfortFov;
    }

    private void Update()
    {
        timer += Time.deltaTime;
        if (timer >= checkInterval)
        {
            timer = 0f;
            float fps = 1f / Mathf.Max(Time.unscaledDeltaTime, 0.0001f);
            if (fps < targetFrameRate * 0.9f)
                Debug.LogWarning($"[VR Comfort] FPS {fps:F0} below target {targetFrameRate} — check draw calls / polycounts (Mission 3.2).");
        }
    }
}
