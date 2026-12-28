using UnityEngine;

/// <summary>
/// Junior Programmer — Unit 2, Lessons 2.3–2.4 (Random Animal Stampede +
/// Collision Decisions). Spawns a random prefab from an array on a timer at a
/// random x position, moving toward the player. Press S to spawn one manually.
/// </summary>
public class SpawnManager : MonoBehaviour
{
    public GameObject[] animalPrefabs;
    public float spawnInterval = 2f;
    public float xRange = 20f;
    public float spawnZ = 25f;
    public float animalSpeed = -8f; // toward the player

    private float timer;

    private void Update()
    {
        timer += Time.deltaTime;
        if (timer >= spawnInterval)
        {
            timer = 0f;
            SpawnRandomAnimal();
        }
        if (Input.GetKeyDown(KeyCode.S)) SpawnRandomAnimal();
    }

    public void SpawnRandomAnimal()
    {
        if (animalPrefabs == null || animalPrefabs.Length == 0) return;
        int index = Random.Range(0, animalPrefabs.Length);
        float x = Random.Range(-xRange, xRange);
        var animal = Instantiate(animalPrefabs[index], new Vector3(x, 0f, spawnZ), Quaternion.identity);
        var mover = animal.GetComponent<MoveForward>();
        if (mover != null) mover.speed = animalSpeed;
    }
}
