using UnityEngine;

/// <summary>
/// Creative Core — Lighting unit.
/// Animates a key light's intensity/colour so you can study how directional
/// light, skybox and shadows change a scene live, and compare against your
/// baked lightmap + light probes setup from the tutorials.
/// </summary>
public class LightRigController : MonoBehaviour
{
    public Light keyLight;
    public float dayIntensity = 3f;
    public float duskIntensity = 1.2f;
    public float cycleSpeed = 0.05f;

    private float t;

    private void Start()
    {
        if (keyLight == null) keyLight = GetComponent<Light>();
    }

    private void Update()
    {
        if (keyLight == null) return;
        t += Time.deltaTime * cycleSpeed;
        float k = (Mathf.Sin(t) + 1f) / 2f; // 0..1 ping-pong
        keyLight.intensity = Mathf.Lerp(duskIntensity, dayIntensity, k);
        keyLight.color = Color.Lerp(new Color(1f, 0.6f, 0.35f), Color.white, k);
    }
}
