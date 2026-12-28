#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

/// <summary>
/// Junior Programmer — builds a combined prototype scene you can play with:
/// Unit 1 car + follow camera AND Unit 2 feed-the-animals setup are separate
/// menu items so each mission's scene stays clean.
/// Menu: Unity Learn ▸ Build Unit 1 Car Scene / Build Unit 2 Animals Scene
/// </summary>
public static class SceneBuilder
{
    [MenuItem("Unity Learn/Build Unit 1 Car Scene")]
    public static void BuildCarScene()
    {
        EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        AddLightAndCamera(out var cam);
        var road = GameObject.CreatePrimitive(PrimitiveType.Cube);
        road.name = "Road"; road.transform.localScale = new Vector3(10f, 0.2f, 200f);
        var car = GameObject.CreatePrimitive(PrimitiveType.Cube);
        car.name = "Player"; car.tag = "Player";
        car.transform.position = new Vector3(0f, 0.6f, 0f);
        car.AddComponent<PlayerController>();
        var follow = cam.gameObject.AddComponent<FollowPlayerCamera>();
        follow.player = car.transform;
        var obstacle = GameObject.CreatePrimitive(PrimitiveType.Cube);
        obstacle.name = "Obstacle"; obstacle.transform.position = new Vector3(2f, 0.6f, 25f);
        Save("Assets/Scenes/Unit1_Car.unity");
    }

    [MenuItem("Unity Learn/Build Unit 2 Animals Scene")]
    public static void BuildAnimalsScene()
    {
        EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        AddLightAndCamera(out var cam);
        cam.transform.position = new Vector3(0f, 10f, -12f);
        cam.transform.rotation = Quaternion.Euler(40f, 0f, 0f);
        var ground = GameObject.CreatePrimitive(PrimitiveType.Cube);
        ground.name = "Ground"; ground.tag = "Ground";
        ground.transform.localScale = new Vector3(40f, 0.2f, 60f);

        var player = GameObject.CreatePrimitive(PrimitiveType.Cube);
        player.name = "Player"; player.tag = "Player";
        player.transform.position = new Vector3(0f, 0.6f, -8f);
        var topDown = player.AddComponent<TopDownPlayer>();
        topDown.projectilePrefab = MakeProjectilePrefab();

        var spawner = new GameObject("Spawn Manager");
        var spawn = spawner.AddComponent<SpawnManager>();
        spawn.animalPrefabs = new[] { MakeAnimalPrefab("Animal A", Color.red), MakeAnimalPrefab("Animal B", Color.blue) };
        spawn.spawnZ = 22f;
        Save("Assets/Scenes/Unit2_Animals.unity");
    }

    private static void AddLightAndCamera(out Camera cam)
    {
        var lightGo = new GameObject("Directional Light");
        lightGo.AddComponent<Light>().type = LightType.Directional;
        lightGo.transform.rotation = Quaternion.Euler(50f, -30f, 0f);
        var camGo = new GameObject("Main Camera") { tag = "MainCamera" };
        cam = camGo.AddComponent<Camera>();
    }

    private static GameObject MakeProjectilePrefab()
    {
        var go = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        go.name = "Food"; go.tag = "Food";
        go.transform.localScale = Vector3.one * 0.3f;
        go.AddComponent<MoveForward>().speed = 30f;
        go.AddComponent<DetectCollisions>();
        var col = go.GetComponent<Collider>(); col.isTrigger = true;
        return go;
    }

    private static GameObject MakeAnimalPrefab(string name, Color color)
    {
        var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
        go.name = name; go.tag = "Animal";
        var mover = go.AddComponent<MoveForward>(); mover.speed = -8f;
        var rend = go.GetComponent<Renderer>();
        if (rend != null) rend.material.color = color;
        return go;
    }

    private static void Save(string path)
    {
        System.IO.Directory.CreateDirectory("Assets/Scenes");
        EditorSceneManager.SaveScene(UnityEngine.SceneManagement.SceneManager.GetActiveScene(), path);
        Debug.Log($"[Junior Programmer] Saved {path}");
    }
}
#endif
