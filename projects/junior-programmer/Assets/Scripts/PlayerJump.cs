using UnityEngine;

/// <summary>
/// Junior Programmer — Unit 3. The runner's jump: Space while grounded applies
/// an upward impulse with gravity. Add a ParticleSystem for the dirt burst on
/// landing (Sound and Effects mission) and an AudioSource for the jump sound.
/// </summary>
[RequireComponent(typeof(Rigidbody))]
public class PlayerJump : MonoBehaviour
{
    public float jumpForce = 10f;
    public bool isOnGround = true;
    public float gravityModifier = 2f;

    private Rigidbody playerRb;
    private AudioSource jumpSound;

    private void Start()
    {
        playerRb = GetComponent<Rigidbody>();
        jumpSound = GetComponent<AudioSource>();
        Physics.gravity *= gravityModifier; // snappier falls (Unit 3 tuning)
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space) && isOnGround)
        {
            playerRb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
            isOnGround = false;
            if (jumpSound != null) jumpSound.Play();
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Ground")) isOnGround = true;
    }
}
