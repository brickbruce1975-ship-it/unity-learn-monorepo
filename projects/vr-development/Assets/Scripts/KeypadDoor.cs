using UnityEngine;

/// <summary>
/// VR Development — Mission 4 (Escape Room project): "Number pad", "Keycard
/// reader" and "Sliding Door" in one script. Enter the 4-digit code (press keys
/// 0–9, or call PressDigit from XR UI buttons), then the door slides open.
/// Present the keycard by calling PresentKeycard() from a socket event.
/// </summary>
public class KeypadDoor : MonoBehaviour
{
    public string correctCode = "2580";
    public Transform doorPanel;
    public float slideDistance = 3f;
    public float slideSpeed = 2f;
    public AudioClip successBeep;
    public AudioClip errorBuzz;

    private string entered = "";
    private bool open;
    private Vector3 closedPos;
    private AudioSource audioSource;

    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();
        if (doorPanel != null) closedPos = doorPanel.position;
    }

    private void Update()
    {
        for (int d = 0; d <= 9; d++)
            if (Input.GetKeyDown(d.ToString())) PressDigit(d.ToString()[0]);
        if (Input.GetKeyDown(KeyCode.Backspace)) entered = "";
        if (open && doorPanel != null)
        {
            var target = closedPos + Vector3.up * slideDistance;
            doorPanel.position = Vector3.MoveTowards(doorPanel.position, target, slideSpeed * Time.deltaTime);
        }
    }

    public void PressDigit(char digit)
    {
        entered += digit;
        Debug.Log($"[Keypad] Entered: {entered}");
        if (entered.Length == correctCode.Length)
        {
            if (entered == correctCode) Unlock();
            else { Play(errorBuzz); entered = ""; }
        }
    }

    /// <summary>Call from a keycard socket's onSelectEntered event.</summary>
    public void PresentKeycard() => Unlock();

    public void Unlock()
    {
        open = true;
        Play(successBeep);
        Debug.Log("[KeypadDoor] Unlocked — door sliding open.");
    }

    private void Play(AudioClip clip)
    {
        if (clip == null) return;
        if (audioSource == null) audioSource = gameObject.AddComponent<AudioSource>();
        audioSource.PlayOneShot(clip);
    }
}
