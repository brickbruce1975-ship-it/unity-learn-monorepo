#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

/// <summary>
/// VR Development — builds the Mission 4 escape-room test scene (scanner target,
/// balloon, keypad door) plus a room to stand in. For the headset rig, add the
/// XR Origin (Camera Rig) prefab from the XR Interaction Toolkit samples —
/// see README. Menu: Unity Learn ▸ Build Escape Room Test Scene
/// </summary>
public static class SceneBuilder
{
    [MenuItem("Unity Learn/Build Escape Room Test Scene")]
    public static void Build()
    {
        EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        var room = GameObject.CreatePrimitive(PrimitiveType.Cube);
        room.name = "Room Floor"; room.transform.localScale = new Vector3(8f, 0.2f, 8f);

        var target = GameObject.CreatePrimitive(PrimitiveType.Cube);
        target.name = "Scannable Object"; target.tag = "Scannable";
        target.transform.position = new Vector3(-2f, 1f, 3f);

        var balloon = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        balloon.name = "Balloon"; balloon.transform.position = new Vector3(2f, 1f, 3f);
        balloon.transform.localScale = Vector3.one * 0.3f;
        balloon.AddComponent<BalloonInflator>();

        var door = new GameObject("Keypad Door");
        door.transform.position = new Vector3(0f, 1.5f, 4f);
        door.AddComponent<KeypadDoor>().doorPanel = door.transform;
        var panel = GameObject.CreatePrimitive(PrimitiveType.Cube);
        panel.name = "Door Panel"; panel.transform.position = door.transform.position;
        panel.transform.localScale = new Vector3(2f, 3f, 0.2f);
        door.GetComponent<KeypadDoor>().doorPanel = panel.transform;

        var scanner = new GameObject("Scanner (test with mouse)");
        scanner.AddComponent<Scanner>();

        System.IO.Directory.CreateDirectory("Assets/Scenes");
        EditorSceneManager.SaveScene(UnityEngine.SceneManagement.SceneManager.GetActiveScene(), "Assets/Scenes/EscapeRoomTest.unity");
        Debug.Log("[VR Development] Saved Assets/Scenes/EscapeRoomTest.unity — add the XR Origin prefab from the XRI samples for headset play.");
    }
}
#endif
