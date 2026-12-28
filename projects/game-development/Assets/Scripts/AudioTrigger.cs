using UnityEngine;

/// <summary>
/// Game Development — Unit 5 (Audio): "Create dynamic sound effects" and
/// "Create 3D sound effects" pattern — plays a clip with randomised pitch on
/// trigger (and optionally spatialises it via the AudioSource's 3D settings).
/// </summary>
[RequireComponent(typeof(AudioSource))]
public class AudioTrigger : MonoBehaviour
{
    public AudioClip[] clips;
    public float pitchVariance = 0.15f;

    private void OnTriggerEnter(Collider other)
    {
        if (clips == null || clips.Length == 0) return;
        var source = GetComponent<AudioSource>();
        source.pitch = 1f + Random.Range(-pitchVariance, pitchVariance);
        source.clip = clips[Random.Range(0, clips.Length)];
        source.Play();
    }
}
