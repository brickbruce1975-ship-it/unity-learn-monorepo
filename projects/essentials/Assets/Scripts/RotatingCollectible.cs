using UnityEngine;

/// <summary>
/// Unity Essentials — Programming Essentials: "Create a rotating collectible".
/// Spins the object around its Y axis — your first line of C# written from scratch.
/// </summary>
public class RotatingCollectible : MonoBehaviour
{
    public float rotationSpeed = 90f; // degrees per second

    private void Update()
    {
        transform.Rotate(0f, rotationSpeed * Time.deltaTime, 0f);
    }
}
