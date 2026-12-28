#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

/// <summary>
/// Game Development — one-click builders for the pathway's two prototype games.
/// Menu: Unity Learn ▸ Build Roll-a-Ball Scene / Build 2D Flyer Scene
/// Roll-a-Ball: ball + follow camera + walled arena + 12 pickups + score UI.
/// 2D Flyer: player + spawning random obstacles + score.
</summary>
public static class SceneBuilder
{
    [MenuItem("Unity Learn/Build Roll-a-Ball Scene")]
    public static void BuildRollABall()
    {
        EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        AddLight(out _);
        var camGo = new GameObject("Main Camera") { tag = "MainCamera" };
        var cam = camGo.AddComponent<Camera>();

        var ground = GameObject.CreatePrimitive(PrimitiveType.Cube);
        ground.name = "Ground"; ground.transform.localScale = new Vector3(20f, 0.2f, 20f);
        MakeWall(new Vector3(0f, 1f, 10f), new Vector3(20f, 2f, 0.4f));
        MakeWall(new Vector3(0f, 1f, -10f), new Vector3(20f, 2f, 0.4f));
        MakeWall(new Vector3(-10f, 1f, 0f), new Vector3(0.4f, 2f, 20f));
        MakeWall(new Vector3(10f, 1f, 0f), new Vector3(0.4f, 2f, 20f));

        var ball = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        ball.name = "Player"; ball.tag = "Player";
        ball.transform.position = new Vector3(0f, 0.6f, -8f);
        ball.AddComponent<RollBallPlayer>();

        var follow = camGo.AddComponent<CameraFollow>();
        follow.target = ball.transform;

        var manager = new GameObject("Score Manager");
        var counter = manager.AddComponent<ScoreCounter>();
        counter.totalPickups = 12;

        for (int i = 0; i < 12; i++)
        {
            var pickup = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            pickup.name = $"Pickup {i + 1}";
            pickup.transform.position = new Vector3(-8f + (i % 4) * 5f, 0.8f, -4f + (i / 4) * 6f);
            pickup.transform.localScale = Vector3.one * 0.5f;
            var p = pickup.AddComponent<Pickup>();
            p.scoreCounter = counter;
        }
        Save("Assets/Scenes/RollABall.unity");
    }

    [MenuItem("Unity Learn/Build 2D Flyer Scene")]
    public static void BuildFlyer()
    {
        EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        var camGo = new GameObject("Main Camera") { tag = "MainCamera" };
        var cam = camGo.AddComponent<Camera>();
        cam.orthographic = true; cam.orthographicSize = 6f;
        var player = GameObject.CreatePrimitive(PrimitiveType.Quad);
        player.name = "Player"; player.tag = "Player";
        player.AddComponent<Player2D>();
        player.AddComponent<Rigidbody2D>().gravityScale = 0f;
        var manager = new GameObject("Game Manager");
        manager.AddComponent<GameManager2D>();
        Save("Assets/Scenes/Flyer2D.unity");
    }

    private static void AddLight(out Light light)
    {
        var go = new GameObject("Directional Light");
        light = go.AddComponent<Light>();
        light.type = LightType.Directional;
        go.transform.rotation = Quaternion.Euler(50f, -30f, 0f);
    }

    private static void MakeWall(Vector3 pos, Vector3 scale)
    {
        var wall = GameObject.CreatePrimitive(PrimitiveType.Cube);
        wall.transform.position = pos; wall.transform.localScale = scale;
    }

    private static void Save(string path)
    {
        System.IO.Directory.CreateDirectory("Assets/Scenes");
        EditorSceneManager.SaveScene(UnityEngine.SceneManagement.SceneManager.GetActiveScene(), path);
        Debug.Log($"[Game Development] Saved {path}");
    }
}
#endif
