#if ARFOUNDATION_PRESENT
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

/// <summary>
/// Mobile AR — "Create a plane detection AR app".
/// Tap the screen to place the prefab on a detected plane (raycast against
/// the AR plane manager). Requires AR Foundation + a running AR session —
/// see README for device setup. Compiles only when AR Foundation is present.
/// </summary>
[RequireComponent(typeof(ARRaycastManager))]
public class PlanePlacer : MonoBehaviour
{
    public GameObject placementPrefab;

    private ARRaycastManager raycastManager;
    private static readonly List<ARRaycastHit> hits = new List<ARRaycastHit>();

    private void Awake() => raycastManager = GetComponent<ARRaycastManager>();

    private void Update()
    {
        if (Input.touchCount == 0) return;
        if (Input.GetTouch(0).phase != TouchPhase.Began) return;
        var touchPos = Input.GetTouch(0).position;
        if (raycastManager.Raycast(touchPos, hits, TrackableType.PlaneWithinPolygon))
        {
            var pose = hits[0].pose;
            Instantiate(placementPrefab, pose.position, pose.rotation);
        }
    }
}
#endif
