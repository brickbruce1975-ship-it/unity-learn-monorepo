using UnityEngine;

/// <summary>
/// Game Development — Unit 2, "Creating Collectibles" + "Detecting Collisions
/// with Collectibles": hides the pickup, plays its particles and audio, then
/// deactivates it (reactivatable for replays) and notifies the score counter.
/// </summary>
[RequireComponent(typeof(Collider))]
public class Pickup : MonoBehaviour
{
    public ParticleSystem collectParticles;
    public AudioSource collectSound;
    public ScoreCounter scoreCounter;
    public int points = 1;

    private void Awake() => GetComponent<Collider>().isTrigger = true;

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;
        if (collectParticles != null) collectParticles.Play();
        if (collectSound != null) collectSound.Play();
        if (scoreCounter != null) scoreCounter.AddScore(points);
        gameObject.SetActive(false);
    }
}
