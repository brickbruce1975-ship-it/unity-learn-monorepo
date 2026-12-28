using UnityEngine;

/// <summary>
/// VR Development — Mission 4 (Custom VR Development): "Set up the scanner" +
/// "Code the scanning functionality". A raycast scanner: point at a scannable
/// object (tag "Scannable"), pull the trigger/button to scan it; on success it
/// turns green, plays a beep and logs its name. Works with XR ray interactors
/// or a plain mouse click in the Editor for testing.
/// </summary>
public class Scanner : MonoBehaviour
{
    public Transform scannerOrigin; // assign the controller/ray origin; defaults to this transform
    public float maxDistance = 10f;
    public string scanButton = "Fire1";
    public AudioClip beepClip;

    private AudioSource audioSource;

    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();
        if (scannerOrigin == null) scannerOrigin = transform;
    }

    private void Update()
    {
        if (Input.GetButtonDown(scanButton)) TryScan();
    }

    public void TryScan()
    {
        if (Physics.Raycast(scannerOrigin.position, scannerOrigin.forward, out var hit, maxDistance))
        {
            if (!hit.collider.CompareTag("Scannable")) return;
            var rend = hit.collider.GetComponent<Renderer>();
            if (rend != null) rend.material.color = Color.green;
            if (beepClip != null)
            {
                if (audioSource == null) audioSource = gameObject.AddComponent<AudioSource>();
                audioSource.PlayOneShot(beepClip);
            }
            Debug.Log($"[Scanner] Scanned: {hit.collider.gameObject.name}");
        }
    }
}
