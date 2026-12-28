#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

/// <summary>
/// Creative Core — builds the still-life / guided-project starter scene:
/// pedestals with assorted primitive "objects" (your material studies),
/// a key light with the LightRigController day/dusk cycle, and a camera.
/// Menu: Unity Learn ▸ Build Still Life Scene
/// Then follow the unit tutorials to assign your URP/Lit materials, textures
/// and Shader Graph experiments to these objects.
/// </summary>
public static class SceneBuilder
{
    [MenuItem("Unity Learn/Build Still Life Scene")]
    public static void Build()
    {
        EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        var lightGo = new GameObject("Key Light");
        var light = lightGo.AddComponent<Light>();
        light.type = LightType.Directional;
        lightGo.transform.rotation = Quaternion.Euler(45f, -35f, 0f);
        lightGo.AddComponent<LightRigController>().keyLight = light;

        var camGo = new GameObject("Main Camera") { tag = "MainCamera" };
        var cam = camGo.AddComponent<Camera>();
        cam.transform.position = new Vector3(0f, 3.5f, -8f);
        camGo.transform.LookAt(Vector3.zero);
        var rig = camGo.AddComponent<CameraRig>();

        var floor = GameObject.CreatePrimitive(PrimitiveType.Cube);
        floor.name = "Backdrop"; floor.transform.localScale = new Vector3(16f, 0.2f, 16f);

        string[] names = { "Sphere Study", "Cube Study", "Cylinder Study", "Capsule Study" };
        PrimitiveType[] shapes = { PrimitiveType.Sphere, PrimitiveType.Cube, PrimitiveType.Cylinder, PrimitiveType.Capsule };
        for (int i = 0; i < names.Length; i++)
        {
            var pedestal = GameObject.CreatePrimitive(PrimitiveType.Cube);
            pedestal.name = $"Pedestal {i + 1}";
            pedestal.transform.position = new Vector3(-4.5f + i * 3f, 0.5f, 0f);
            pedestal.transform.localScale = new Vector3(1.2f, 1f, 1.2f);

            var obj = GameObject.CreatePrimitive(shapes[i]);
            obj.name = names[i];
            obj.transform.position = pedestal.transform.position + Vector3.up * 1.3f;
            obj.AddComponent<MaterialSwitcher>();
            if (i == 0) rig.target = obj.transform;
        }

        System.IO.Directory.CreateDirectory("Assets/Scenes");
        EditorSceneManager.SaveScene(UnityEngine.SceneManagement.SceneManager.GetActiveScene(), "Assets/Scenes/StillLife.unity");
        Debug.Log("[Creative Core] Still-life scene saved to Assets/Scenes/StillLife.unity");
    }
}
#endif
