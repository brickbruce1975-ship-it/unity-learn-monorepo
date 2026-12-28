using UnityEngine;

/// <summary>
/// VR Development — Mission 4: "Balloon Inflator". Hold the grab/select button
/// (or mouse button) to inflate the balloon; release and it slowly deflates.
/// A starter custom interaction you can trigger from an XR Simple Interactable's
/// onSelectStart/onSelectEnd UnityEvents — exactly as the mission sets it up.
/// </summary>
public class BalloonInflator : MonoBehaviour
{
    public float inflateRate = 0.4f;   // scale units per second
    public float deflateRate = 0.15f;
    public float maxScale = 2.5f;
    public float minScale = 0.3f;

    private bool inflating;

    public void StartInflating() => inflating = true;
    public void StopInflating() => inflating = false;

    private void Update()
    {
        float s = transform.localScale.x;
        s += inflating ? inflateRate * Time.deltaTime : -deflateRate * Time.deltaTime;
        s = Mathf.Clamp(s, minScale, maxScale);
        transform.localScale = Vector3.one * s;
    }
}
