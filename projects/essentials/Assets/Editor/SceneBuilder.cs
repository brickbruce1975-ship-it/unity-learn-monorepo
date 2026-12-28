#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Unity Essentials — one-click scene builder.
/// Menu: Unity Learn ▸ Build Living Room Scene
/// Creates the Programming Essentials living-room: floor, walls, a player
/// (PlayerMovement), spinning collectibles (RotatingCollectible + Collectible),
/// a bouncy ball, camera and light — then saves it as Assets/Scenes/EssentialsRoom.unity.
/// </summary>
public static class SceneBuilder
{
    [MenuItem("Unity Learn/Build Living Room Scene")]
    public static void Build()
    {
        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        // Lighting + camera
        var lightGo = new GameObject("Directional Light");
        lightGo.AddComponent<Light>().type = LightType.Directional;
        lightGo.transform.rotation = Quaternion.Euler(50f, -30f, 0f);

        var camGo = new GameObject("Main Camera") { tag = "MainCamera" };
        var cam = camGo.AddComponent<Camera>();
        cam.transform.position = new Vector3(0f, 9f, -9f);
        camGo.transform.LookAt(Vector3.zero);

        // Floor and walls (the room)
        var floor = GameObject.CreatePrimitive(PrimitiveType.Cube);
        floor.name = "Floor"; floor.transform.localScale = new Vector3(12f, 0.2f, 12f);
        floor.transform.position = Vector3.zero;

        MakeWall("Wall Back", new Vector3(0f, 1.5f, 6f), new Vector3(12f, 3f, 0.2f));
        MakeWall("Wall Left", new Vector3(-6f, 1.5f, 0f), new Vector3(0.2f, 3f, 12f));

        // Player: capsule with Rigidbody + movement script
        var player = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        player.name = "Player"; player.tag = "Player";
        player.transform.position = new Vector3(0f, 1f, -4f);
        player.AddComponent<Rigidbody>().freezeRotation = true;
        player.AddComponent<PlayerMovement>();

        // Collectibles: spinning pickup gems with a particle burst
        for (int i = 0; i < 5; i++)
        {
            var gem = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            gem.name = $"Collectible {i + 1}";
            gem.transform.position = new Vector3(-4f + i * 2f, 1f, 2f);
            gem.transform.localScale = Vector3.one * 0.4f;
            gem.AddComponent<RotatingCollectible>();
            var collectible = gem.AddComponent<Collectible>();
            collectible.pickupParticles = MakeBurstPrefab();
        }

        // Bouncy ball from 3D Essentials
        var ball = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        ball.name = "Bouncy Ball"; ball.transform.position = new Vector3(-3f, 3f, -3f);
        ball.AddComponent<BouncyBall>();

        System.IO.Directory.CreateDirectory("Assets/Scenes");
        EditorSceneManager.SaveScene(scene, "Assets/Scenes/EssentialsRoom.unity");
        Debug.Log("[Unity Essentials] Scene built and saved to Assets/Scenes/EssentialsRoom.unity — press Play and drive with WASD.");
    }

    private static void MakeWall(string name, Vector3 pos, Vector3 scale)
    {
        var wall = GameObject.CreatePrimitive(PrimitiveType.Cube);
        wall.name = name; wall.transform.position = pos; wall.transform.localScale = scale;
    }

    private static ParticleSystem MakeBurstPrefab()
    {
        var go = new GameObject("Pickup Burst");
        var ps = go.AddComponent<ParticleSystem>();
        var main = ps.main; main.duration = 0.5f; main.startLifetime = 0.6f; main.startSpeed = 4f;
        DestroyImmediate(go);
        return ps;
    }
}
#endif
