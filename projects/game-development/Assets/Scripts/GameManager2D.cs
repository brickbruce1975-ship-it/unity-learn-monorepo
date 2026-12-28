using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Game Development — Unit 3, "Add a scoring system" + "Restart the game with
/// a bang": score ticks up while alive; Restart reloads the scene.
/// </summary>
public class GameManager2D : MonoBehaviour
{
    public int score;
    private float elapsed;

    private void Update()
    {
        elapsed += Time.deltaTime;
        int newScore = Mathf.FloorToInt(elapsed);
        if (newScore != score) score = newScore;
    }

    public void Restart() => SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
}
