#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

/// <summary>
/// Mobile AR — builds a starter AR scene skeleton: AR Session + AR Session
/// Origin (from AR Foundation's built-in rig is added by the package; here we
/// create the session objects and a placement cube so the project structure
/// is ready). Then follow the README to add AR Foundation components for
/// your device (Android ARCore / iOS ARKit) and deploy.
/// Menu: Unity Learn ▸ Build AR Starter Scene
/// </summary>
public static class SceneBuilder
{
    [MenuItem("Unity Learn/Build AR Starter Scene")]
    public static void Build()
    {
        EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        var session = new GameObject("AR Session");
        session.AddComponent<UnityEngine.XR.ARFoundation.ARSession>();

        var origin = new GameObject("AR Session Origin");
        origin.AddComponent<UnityEngine.XR.ARFoundation.ARSessionOrigin>();
        origin.AddComponent<UnityEngine.XR.ARFoundation.ARRaycastManager>();
        var planeManager = origin.AddComponent<UnityEngine.XR.ARFoundation.ARPlaneManager>();
        planeManager.detectionMode = UnityEngine.XR.ARSubsystems.PlaneDetectionMode.Horizontal;

        var cube = GameObject.CreatePrimitive(PrimitiveType.Cube);
        cube.name = "Placement Prefab (assign in PlanePlacer)";
        cube.transform.position = Vector3.zero;

        System.IO.Directory.CreateDirectory("Assets/Scenes");
        EditorSceneManager.SaveScene(UnityEngine.SceneManagement.SceneManager.GetActiveScene(), "Assets/Scenes/ARStarter.unity");
        Debug.Log("[Mobile AR] Saved Assets/Scenes/ARStarter.unity — add an AR Camera (from AR Foundation prefab) and deploy to device per the pathway tutorials.");
    }
}
#endif
