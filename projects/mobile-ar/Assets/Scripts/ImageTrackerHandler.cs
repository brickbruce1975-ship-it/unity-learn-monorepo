#if ARFOUNDATION_PRESENT
using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

/// <summary>
/// Mobile AR — "Create a marker-based AR app".
/// Reacts to tracked reference images: shows the matching content while its
/// marker is tracked, hides it otherwise. Requires AR Foundation with an
/// XR Image Tracking Subsystem and a reference image library (see README).
/// </summary>
public class ImageTrackerHandler : MonoBehaviour
{
    [System.Serializable]
    public class TrackedContent
    {
        public string imageName;      // name in the reference image library
        public GameObject content;    // 3D content to show for this marker
    }

    public ARTrackedImageManager imageManager;
    public TrackedContent[] contents;

    private void OnEnable()
    {
        if (imageManager != null)
            imageManager.trackedImagesChanged += OnTrackedImagesChanged;
    }

    private void OnDisable()
    {
        if (imageManager != null)
            imageManager.trackedImagesChanged -= OnTrackedImagesChanged;
    }

    private void OnTrackedImagesChanged(ARTrackedImagesChangedEventArgs args)
    {
        foreach (var tracked in args.added) Apply(tracked);
        foreach (var tracked in args.updated) Apply(tracked);
        foreach (var tracked in args.removed) SetVisible(tracked.referenceImage.name, false);
    }

    private void Apply(ARTrackedImage tracked)
    {
        bool visible = tracked.trackingState == TrackingState.Tracking;
        SetVisible(tracked.referenceImage.name, visible);
    }

    private void SetVisible(string imageName, bool visible)
    {
        if (contents == null) return;
        foreach (var entry in contents)
            if (entry.imageName == imageName && entry.content != null)
                entry.content.SetActive(visible);
    }
}
#endif
