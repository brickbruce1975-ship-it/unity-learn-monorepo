using UnityEngine;

/// <summary>
/// Game Development — Unit 3 "Create a basic 2D game".
/// "Steer the player": mouse/arrow steering for the flying player.
/// </summary>
public class Player2D : MonoBehaviour
{
    public float speed = 8f;

    private void Update()
    {
        float x = Input.GetAxis("Horizontal");
        float y = Input.GetAxis("Vertical");
        transform.Translate(new Vector3(x, y, 0f) * speed * Time.deltaTime);
    }
}
