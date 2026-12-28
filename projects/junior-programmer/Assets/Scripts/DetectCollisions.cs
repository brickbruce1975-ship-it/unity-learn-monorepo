using UnityEngine;
using System;

/// <summary>
/// Junior Programmer — Unit 2, Lesson 2.4. Collision decisions: when food hits
/// an animal, destroy both. If an animal gets past the player, raise GameOver.
/// Wire <see cref="OnGameOver"/> from GameManagerScore, or just watch the console.
/// </summary>
public class DetectCollisions : MonoBehaviour
{
    public static event Action OnGameOver;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Animal"))
        {
            Destroy(gameObject);      // the food
            Destroy(other.gameObject); // the animal
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Animal"))
            OnGameOver?.Invoke();
    }
}
