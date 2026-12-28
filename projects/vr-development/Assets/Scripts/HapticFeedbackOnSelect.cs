#if UNITY_XR_INTERACTION_TOOLKIT
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR;

/// <summary>
/// VR Development — Mission 2 (Events and Interactions), "Audio and Haptics".
/// When an XR Interactable is selected, buzz the selecting controller and play
/// a click. Attach to any grabbable; requires the XR Interaction Toolkit.
/// </summary>
public class HapticFeedbackOnSelect : MonoBehaviour
{
    public float amplitude = 0.5f;
    public float duration = 0.1f;
    public AudioClip clickClip;

    private XRBaseInteractable interactable;
    private AudioSource audioSource;

    private void Awake()
    {
        interactable = GetComponent<XRBaseInteractable>();
        audioSource = GetComponent<AudioSource>();
        if (interactable != null)
        {
            interactable.selectEntered.AddListener(OnSelected);
            interactable.hoverEntered.AddListener(OnHover);
        }
    }

    private void OnDestroy()
    {
        if (interactable == null) return;
        interactable.selectEntered.RemoveListener(OnSelected);
        interactable.hoverEntered.RemoveListener(OnHover);
    }

    private void OnSelected(SelectEnterEventArgs args) => Buzz(args.interactorObject, 1f);
    private void OnHover(HoverEnterEventArgs args) => Buzz(args.interactorObject, 0.3f);

    private void Buzz(IXRInteractor interactor, float scale)
    {
        if (interactor is XRDirectInteractor direct && direct.xrController != null)
        {
            var device = direct.xrController.inputDevice;
            if (device.isValid)
                device.SendHapticImpulse(0u, amplitude * scale, duration);
        }
        if (clickClip != null)
        {
            if (audioSource == null) audioSource = gameObject.AddComponent<AudioSource>();
            audioSource.PlayOneShot(clickClip);
        }
    }
}
#endif
