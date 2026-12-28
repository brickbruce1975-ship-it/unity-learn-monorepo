using UnityEngine;

/// <summary>
/// Creative Core — Audio unit.
/// Crossfades between ambient layers (e.g. wind → rain) with a slider value —
/// the code equivalent of the Audio Mixer groups in the tutorials. Attach
/// with two AudioSources playing looped clips.
/// </summary>
public class AudioAmbience : MonoBehaviour
{
    public AudioSource layerA;
    public AudioSource layerB;
    [Range(0f, 1f)] public float blend = 0.5f;

    private void Update()
    {
        if (layerA != null) layerA.volume = 1f - blend;
        if (layerB != null) layerB.volume = blend;
    }
}
