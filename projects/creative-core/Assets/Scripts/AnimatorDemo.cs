using UnityEngine;

/// <summary>
/// Creative Core — Animation unit.
/// Drives an Animator from code (SetFloat/SetTrigger) — the same parameters
/// you configure in the Animator window in the tutorials (Speed float,
/// Jump/Emote triggers). Attach to an animated character.
/// </summary>
[RequireComponent(typeof(Animator))]
public class AnimatorDemo : MonoBehaviour
{
    public string speedParam = "Speed";
    public string jumpTrigger = "Jump";
    public float moveSpeed = 3f;

    private Animator animator;

    private void Awake() => animator = GetComponent<Animator>();

    private void Update()
    {
        float speed = Input.GetAxis("Vertical") * moveSpeed;
        animator.SetFloat(speedParam, Mathf.Abs(speed));
        if (Input.GetKeyDown(KeyCode.Space)) animator.SetTrigger(jumpTrigger);
    }
}
