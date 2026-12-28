using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Junior Programmer — Unit 5 (User Interface) + Unit 2 game over.
/// Tracks score, shows it on a UI Text, and freezes the game on game over.
/// Attach to an empty "Game Manager" object; assign the score Text in the Inspector.
/// </summary>
public class GameManagerScore : MonoBehaviour
{
    public Text scoreText;
    public int score;
    public bool isGameActive = true;

    private void OnEnable() => DetectCollisions.OnGameOver += GameOver;
    private void OnDisable() => DetectCollisions.OnGameOver -= GameOver;

    public void AddScore(int points)
    {
        score += points;
        if (scoreText != null) scoreText.text = $"Score: {score}";
    }

    public void GameOver()
    {
        isGameActive = false;
        Debug.Log("Game Over!");
    }
}
