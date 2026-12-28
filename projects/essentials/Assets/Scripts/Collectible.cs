using UnityEngine;

/// <summary>
/// Unity Essentials — Programming Essentials: "Collect the collectible".
/// On trigger with the player: play the pickup particles, then destroy this object.
/// </summary>
[RequireComponent(typeof(Collider))]
public class Collectible : MonoBehaviour
{
    [Tooltip("Optional particle burst played at the collectible's position on pickup.")]
    public ParticleSystem pickupParticles;
    public string playerTag = "Player";

    private void Awake()
    {
        var col = GetComponent<Collider>();
        col.isTrigger = true;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag(playerTag)) return;
        if (pickupParticles != null)
        {
            var burst = Instantiate(pickupParticles, transform.position, Quaternion.identity);
            burst.Play();
            Destroy(burst.gameObject, burst.main.duration + burst.main.startLifetime.constantMax);
        }
        Destroy(gameObject);
    }
}
