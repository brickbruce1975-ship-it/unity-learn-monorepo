#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

/// <summary>
/// Junior Programmer — Unit 8 OOP practice scene builder.
/// Menu: Unity Learn ▸ Build OOP Practice Arena
/// Creates: a PlayerCharacter (WASD + Space combo attacks), three
/// EnemyCharacters that aggro/chase/bite, a PolymorphismDemo (T = battle
/// round, L = roster), a ProfilerGuard overlay, and a Training Sword asset.
/// </summary>
public static class OOPSceneBuilder
{
    [MenuItem("Unity Learn/Build OOP Practice Arena")]
    public static void Build()
    {
        EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        var lightGo = new GameObject("Directional Light");
        lightGo.AddComponent<Light>().type = LightType.Directional;
        lightGo.transform.rotation = Quaternion.Euler(50f, -30f, 0f);

        var camGo = new GameObject("Main Camera") { tag = "MainCamera" };
        var cam = camGo.AddComponent<Camera>();
        cam.transform.position = new Vector3(0f, 14f, -14f);
        camGo.transform.LookAt(Vector3.zero);

        var ground = GameObject.CreatePrimitive(PrimitiveType.Cube);
        ground.name = "Arena Floor";
        ground.transform.localScale = new Vector3(30f, 0.2f, 30f);

        // Weapon asset (create once, reuse everywhere)
        var weapon = ScriptableObject.CreateInstance<Weapon>();
        System.IO.Directory.CreateDirectory("Assets/OOP");
        AssetDatabase.CreateAsset(weapon, "Assets/OOP/Training Sword.asset");

        // Player
        var player = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        player.name = "PlayerCharacter"; player.tag = "Player";
        player.transform.position = new Vector3(0f, 1f, -4f);
        var pc = player.AddComponent<PlayerCharacter>();
        pc.equippedWeapon = weapon;

        // Enemies
        string[] names = { "Goblin", "Orc", "Slime" };
        for (int i = 0; i < names.Length; i++)
        {
            var enemy = GameObject.CreatePrimitive(PrimitiveType.Cube);
            enemy.name = names[i];
            enemy.transform.position = new Vector3(-6f + i * 6f, 0.6f, 4f);
            enemy.AddComponent<EnemyCharacter>();
        }

        var demo = new GameObject("Polymorphism Demo");
        demo.AddComponent<PolymorphismDemo>();

        var guard = new GameObject("Profiler Guard");
        guard.AddComponent<ProfilerGuard>();

        System.IO.Directory.CreateDirectory("Assets/Scenes");
        EditorSceneManager.SaveScene(UnityEngine.SceneManagement.SceneManager.GetActiveScene(), "Assets/Scenes/OOPArena.unity");
        Debug.Log("[OOP] Arena saved to Assets/Scenes/OOPArena.unity — WASD move, Space attack, T battle round, L roster.");
    }
}
#endif
